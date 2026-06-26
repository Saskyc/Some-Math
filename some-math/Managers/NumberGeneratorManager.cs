using System;
using Godot;

namespace SomeMath.Managers;

public partial class NumberGeneratorManager : Godot.Node, IManager
{
	public ConfigManager ConfigManager;
	public ModeManager ModeManager;
	
	[Export] public Label Problem;
	[Export] public DynamicButtonActions GenerateButton;

	public int FirstNumber = 0;
	public int SecondNumber = 0;

	public override void _Ready()
	{
		Problem.Text = "0 + 0";
		GenerateButton.AddAction(Generate);
		base._Ready();
	}

	public void Generate()
	{
		if (ConfigManager.MaxGenerator == ConfigManager.MinGenerator)
		{
			FirstNumber = ConfigManager.MinGenerator;
			SecondNumber = ConfigManager.MaxGenerator;
			SetProblem();
			return;
		}

		FirstNumber = Random.Shared.Next(ConfigManager.MinGenerator, ConfigManager.MaxGenerator);
		SecondNumber = Random.Shared.Next(ConfigManager.MinGenerator, ConfigManager.MaxGenerator);
		SetProblem();
	}

	public void SetProblem()
	{
		string operation = "+";
		if (ModeManager.Type == ModeType.Minus) operation = "-";
		if (ModeManager.Type == ModeType.Mul) operation = "*";
		Problem.Text = $"{FirstNumber} {operation} {SecondNumber}";
	}

	public bool IsRight(int number)
	{
		switch (ModeManager.Type)
		{
			case ModeType.Plus:
				return FirstNumber + SecondNumber == number;
			case ModeType.Minus:
				return FirstNumber - SecondNumber == number;
			case ModeType.Mul:
				return FirstNumber * SecondNumber == number;
		}

		return false;
	}
}
