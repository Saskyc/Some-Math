using System.Reflection;
using Godot;
using SomeMath.Attributes;
using SomeMath.Bases;

namespace SomeMath.Managers;

public partial class ScoreManager : Godot.Node, IManager, IReflectionMethods
{
	[Child] public RichTextLabel Right;
	[Child] public RichTextLabel Wrong;
	
	public int RightCount = 0;
	public int WrongCount = 0;

	public void Clear()
	{
		RightCount = 0;
		WrongCount = 0;
		SetLabels();
	}

	public void SetLabels()
	{
		Right.Text = "Right: " + RightCount;
		Wrong.Text = "Wrong: " + WrongCount;
	}

	public void OnAllChildrenLoaded()
	{
		SetLabels();
	}
}
