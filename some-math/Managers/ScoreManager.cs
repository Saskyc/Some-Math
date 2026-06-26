using Godot;

namespace SomeMath.Managers;

public partial class ScoreManager : Godot.Node, IManager
{
	[Export] public RichTextLabel RightLabel;
	[Export] public RichTextLabel WrongLabel;
	
	public int Right = 0;
	public int Wrong = 0;

	public override void _Ready()
	{
		SetLabels();
		base._Ready();
	}

	public void Clear()
	{
		Right = 0;
		Wrong = 0;
		SetLabels();
	}

	public void SetLabels()
	{
		RightLabel.Text = "Right: " + Right;
		WrongLabel.Text = "Wrong: " + Wrong;
	}
}
