using System;
using Godot;
using SomeMath.Managers;

namespace SomeMath;

public partial class NumberConfig : RichTextLabel
{
	public ConfigManager ConfigManager;
	public NumberGeneratorManager GeneratorManager;
	
	[Export] public DynamicButtonActions Less;
	[Export] public DynamicButtonActions More;
	[Export] public Label Label;

	public void OnManager(Type type)
	{
		if (type == typeof(ConfigManager))
		{
			Text = 0.ToString();
		
			Less.AddAction(() =>
			{
				if (this == ConfigManager.Max &&
					ConfigManager.MaxGenerator - 1 < ConfigManager.MinGenerator)
				{
					return;
				}
			
				Text = (int.Parse(Text) - 1).ToString();
				GeneratorManager.Generate();
			});
		
			More.AddAction(() =>
			{
				if (this == ConfigManager.Min &&
					ConfigManager.MinGenerator + 1 > ConfigManager.MaxGenerator)
				{
					return;
				}
			
				Text = (int.Parse(Text) + 1).ToString();
				GeneratorManager.Generate();
			});
		}
	}
}
