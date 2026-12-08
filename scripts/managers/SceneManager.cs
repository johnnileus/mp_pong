using Godot;
using System;

public partial class SceneManager : Node
{
    #region Singleton

    public static SceneManager Instance {private set; get;}
    public override void _EnterTree() => Instance = this;

    #endregion


    public void ChangeScene(PackedScene scene){
        if (scene != null) {
            GetTree().ChangeSceneToPacked(scene);
        }
        else {
            Logger.Error("Input scene is null");
        }
    }
    
}
