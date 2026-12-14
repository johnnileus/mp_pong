using Godot;
using System;

public partial class UIBase : Control
{
    public void Delete(){
        QueueFree();
    }
    
    public void SetVisibility(bool visible){
        Visible = visible;
    }
}
