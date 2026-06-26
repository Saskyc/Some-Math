using Godot;
using SomeMath.Bases;

namespace SomeMath.Managers;

public partial class ConfigManager : Node, IManager
{
	public UltimateManager UltimateManager { get; set; }
	[Export] public NumberConfig Min;
	[Export] public NumberConfig Max;

	public int MinGenerator
	{
		get => int.Parse(Min.Text);
		set => Min.Text = value.ToString();
	}

	public int MaxGenerator
	{
		get => int.Parse(Max.Text);
		set => Max.Text = value.ToString();
	}
}
