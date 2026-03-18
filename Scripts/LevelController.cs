using Godot;
using Godot.Collections;
using System.IO;

public partial class LevelController : Node2D
{
    public static LevelController instance;

    Label levelLabel;
    Label scoreLabel;

    LevelState currentState = LevelState.Place;
    double timer;
    [Export] PackedScene cloudScene;
    double score = 1000;
    Cloud cloud;
    bool fearing; // 用于确保橙子恐惧状态只设置一次
    public bool lose; // 由Orange设置，失败时不执行下一关代码

    [Export] Array<PackedScene> placementScenes = [];
    Array<Texture2D> previewTextures = [];
    Array<Shape2D> previewShapes = [];
    Area2D preview;
    Sprite2D previewSprite;
    Sprite2D limitLine;
    CollisionShape2D collisionShape;
    Rect2 limitRect = new Rect2(0, 0, 1280, 358);
    int placeIndex;
    int previewOverlapCount;

    public override void _Ready()
    {
        instance = this;

        GetPreviewSceneState();

        levelLabel = GetNode<Label>("%LevelLabel");
        scoreLabel = GetNode<Label>("%ScoreLabel");

        preview = GetNode<Area2D>("Preview");
        preview.BodyEntered += OnBodyEntered;
        preview.BodyExited += OnBodyExited;

        previewSprite = GetNode<Sprite2D>("Preview/Sprite2D");
        previewSprite.Texture = previewTextures[0];

        collisionShape = GetNode<CollisionShape2D>("Preview/CollisionShape2D");
        collisionShape.Shape = previewShapes[0];

        limitLine = GetNode<Sprite2D>("LimitLine");

        levelLabel.Text = Path.GetFileNameWithoutExtension(GetTree().CurrentScene.SceneFilePath).Replace('_', ' ');
    }

    void GetPreviewSceneState()
    {
        foreach (var ps in placementScenes)
        {
            var state = ps.GetState();
            for (int i = 0; i < state.GetNodeCount(); i++)
            {
                for (int j = 0; j < state.GetNodePropertyCount(i); j++)
                {
                    var propName = state.GetNodePropertyName(i, j);
                    if (propName == "texture")
                    {
                        previewTextures.Add((Texture2D)state.GetNodePropertyValue(i, j));
                    }
                    if (propName == "shape")
                    {
                        previewShapes.Add((Shape2D)state.GetNodePropertyValue(i, j));
                    }
                }
            }
        }
    }

    public override void _Process(double delta)
    {
        if (currentState == LevelState.Place)
        {
            PlacementControl();

            score -= 10 * delta;
            score = Mathf.Max(score, 0);
            scoreLabel.Text = $"Score: {(int)score}";
        }
        else if (currentState == LevelState.AllPlaced)
        {
            if (timer >= 2)
            {
                SetState(LevelState.Cloud);
            }
        }
        else if (currentState == LevelState.Cloud)
        {
            if (timer >= 2 && !fearing)
            {
                foreach (var node in GetTree().GetNodesInGroup("orange"))
                {
                    if (node is Orange orange)
                    {
                        orange.SetState(OrangeState.Fear);
                    }
                }

                fearing = true;
            }

            if (cloud.GlobalPosition.X >= 1550)
            {
                cloud.QueueFree();
                cloud = null;
                SetState(LevelState.Win);
            }
        }
        else if (currentState == LevelState.Win)
        {
            if (timer >= 2 && !lose)
            {
                var currentLevel = int.Parse(Path.GetFileNameWithoutExtension(GetTree().CurrentScene.SceneFilePath).Split('_')[1]);
                var nextLevelScene = GD.Load<PackedScene>($"res://Scenes/Levels/Level_{currentLevel + 1}.tscn");
                GetTree().ChangeSceneToPacked(nextLevelScene);
            }
        }

        timer += delta;
    }

    void OnEnterState(LevelState state)
    {
        if (state == LevelState.Win)
        {
            if (!lose)
            {
                foreach (var node in GetTree().GetNodesInGroup("orange"))
                {
                    if (node is Orange orange)
                    {
                        orange.SetState(OrangeState.Win);
                    }
                }
            }
        }
        else if (state == LevelState.Cloud)
        {
            cloud = cloudScene.Instantiate<Cloud>();
            cloud.GlobalPosition = new Vector2(-200, 100);
            GetParent().AddChild(cloud);
        }
    }

    public void SetState(LevelState state)
    {
        if (currentState != state)
        {
            currentState = state;
            timer = 0;
            OnEnterState(state);
        }
    }

    void PlacementControl()
    {
        // 将预览图的位置限制在 limitRect 内
        var mousePos = GetGlobalMousePosition();
        var sizeHalf = previewSprite.GetRect().Size / 2f;
        var minX = limitRect.Position.X;
        var maxX = limitRect.End.X;
        var minY = limitRect.Position.Y;
        var maxY = limitRect.End.Y - sizeHalf.Y;

        // 当超出限制线时，降低限制线的透明度
        if (mousePos.Y >= maxY)
        {
            limitLine.Modulate = limitLine.Modulate with { A = 1f };
        }
        else
        {
            limitLine.Modulate = limitLine.Modulate with { A = 0.5f };
        }

        preview.GlobalPosition = new Vector2(
            Mathf.Clamp(mousePos.X, minX, maxX),
            Mathf.Clamp(mousePos.Y, minY, maxY)
        );

        // 摆放物品
        if (Input.IsActionJustPressed("place") && previewOverlapCount == 0)
        {
            if (placeIndex < placementScenes.Count)
            {
                var scene = placementScenes[placeIndex];
                var placement = scene.Instantiate<RigidBody2D>();
                GetParent().AddChild(placement);
                placement.AddToGroup("can_ignite");
                placement.GlobalPosition = preview.GlobalPosition;
                placeIndex++;
                GetNode<AudioStreamPlayer>("PlaceSound").Play();

                if (placeIndex != placementScenes.Count)
                {
                    // 切换到下一个物品
                    previewSprite.Texture = previewTextures[placeIndex];
                    collisionShape.Shape = previewShapes[placeIndex];
                }
                else
                {
                    // 所有物品都已摆放，隐藏预览图并发出信号
                    SetState(LevelState.AllPlaced);
                    previewSprite.Visible = false;
                }

                QueueRedraw();
            }
        }
    }

    void OnBodyEntered(Node2D body)
    {
        previewOverlapCount++;
        if (previewOverlapCount > 0)
        {
            previewSprite.Modulate = previewSprite.Modulate with { A = 0.5f };
        }
    }

    void OnBodyExited(Node2D body)
    {
        previewOverlapCount--;
        if (previewOverlapCount == 0)
        {
            previewSprite.Modulate = previewSprite.Modulate with { A = 1f };
        }
    }

    void Reset()
    {
        GetTree().ReloadCurrentScene();
    }

    public override void _Draw()
    {
        float xx = 50;
        for (int i = placeIndex; i < previewTextures.Count; i++)
        {
            var size = previewTextures[i].GetSize() * 0.5f;
            var rect = new Rect2(new Vector2(xx, 50), size);
            xx += size.X + 8;
            DrawTextureRect(previewTextures[i], rect, false, Colors.White with { A = 0.5f });
        }
    }
}

public enum LevelState
{
    None,
    Place,
    AllPlaced,
    Cloud,
    Win,
}