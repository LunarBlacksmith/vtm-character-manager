using Godot;

public partial class Main : Control
{
    public override void _Ready()
    {
        GetNode<Label>("%Status").Text = "Character management is coming soon.";
    }
}
