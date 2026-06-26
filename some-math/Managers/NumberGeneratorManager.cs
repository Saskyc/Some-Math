using System;
using Godot;
using SomeMath.Attributes;
using SomeMath.Bases;
using SomeMath.Enums;

namespace SomeMath.Managers;

public partial class NumberGeneratorManager : Godot.Node, IManager, IReflectionMethods
{
	public ConfigManager ConfigManager;
	public PauseManager PauseManager;
	public ModeManager ModeManager;
	
	[Child] public Label MathProblem;
	[Child] public Bases.DynamicButtonActions GenerateButton;

	public int FirstNumber = 0;
	public int SecondNumber = 0;

	public bool IsFullyLoaded = false;
	
	public void FullyLoaded()
	{
		IsFullyLoaded = true;
		MathProblem.Text = "0 + 0";
		GenerateButton.AddAction(Generate);
		Generate();
	}

	public void Generate()
	{
		if (PauseManager.Paused || !IsFullyLoaded) return;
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

	public string ProblemMessage
	{
		get
		{
			string operation = "+";
			if (ModeManager.Type == ModeType.Minus) operation = "-";
			if (ModeManager.Type == ModeType.Mul) operation = "*";
			return $"{FirstNumber} {operation} {SecondNumber}";
		}
	}

	public void SetProblem()
	{
		MathProblem.Text = ProblemMessage;
	}

	public int RightNumber
	{
		get
		{
			switch (ModeManager.Type)
			{
				case ModeType.Plus:
					return FirstNumber + SecondNumber;
				case ModeType.Minus:
					return FirstNumber - SecondNumber;
				case ModeType.Mul:
					return FirstNumber * SecondNumber;
			}

			return 0;
		}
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
