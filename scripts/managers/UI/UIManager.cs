using Godot;
using System;
using System.Collections.Generic;

public partial class UIManager : Node{
    
    #region Singleton
    public static UIManager Instance {private set; get;}
    public override void _EnterTree() => Instance = this;
    #endregion

    
    private Stack<(UIBase ui, PackedScene scene)> _uiStack = new Stack<(UIBase, PackedScene)>();
    

    
    public void ClearUI(){
        foreach (var ui in _uiStack) {
            ui.ui.Delete();
        }
        _uiStack.Clear();
    }

    public void AddUI(PackedScene ui){
        if (_uiStack.Count > 0) {
            _uiStack.Peek().ui.SetVisibility(false);
        }
        
        var temp = ui.Instantiate<UIBase>();
        AddChild(temp);
        _uiStack.Push((temp, ui));
        
        // Logger.Info($"Loaded: {temp.GetName()}");

    }

    public void PopUI(){
        var top = _uiStack.Pop();
        top.ui.Delete();
        if (_uiStack.Count > 0) {
            _uiStack.Peek().ui.SetVisibility(true);
        }
    }
    

    
}
