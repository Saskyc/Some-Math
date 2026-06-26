using System.Linq;
using System.Reflection;
using Godot;
using Godot.Collections;
using SomeMath.Attributes;
using SomeMath.Bases;
using SomeMath.Enums;
using SomeMath.Managers;

namespace SomeMath;

public partial class InputTextMath : Godot.RichTextLabel, IReflectionMethods
{
	public ConfigManager Config;
	public ScoreManager Score;
	public NumberGeneratorManager Generator;
	
	public static Dictionary<ActionRepresentation, int> Num = new()
	{
		{ ActionRepresentation.Zero, 0},
		{ ActionRepresentation.One , 1 },
		{ ActionRepresentation.Two, 2 },
		{ ActionRepresentation.Three, 3 },
		{ ActionRepresentation.Four, 4 },
		{ ActionRepresentation.Five, 5 },
		{ ActionRepresentation.Six, 6 },
		{ ActionRepresentation.Seven, 7 },
		{ ActionRepresentation.Eight, 8 },
		{ ActionRepresentation.Nine, 9 },
	};
	
	private int _number = 0;
	public int Number
	{
		get => _number;
		set
		{
			_number = value;
			Text = _number.ToString();
		}
	}

	public override void _Ready()
	{
		Text = _number.ToString();
		base._Ready();
	}

	public PauseManager PauseManager;

	public void OnInput(ActionRepresentation? representation)
	{
		if (PauseManager.Paused) return;
		if (representation == null) return;

		if (Num.TryGetValue((ActionRepresentation)representation, out int value))
		{
			if (Number == 0)
			{
				Number = value;
				return;
			}

			Number = int.Parse(Number + value.ToString());
			return;
		}
		
		switch (representation)
		{
			case ActionRepresentation.ChangeSign:
				Number *= -1;
				break;
			case ActionRepresentation.Delete:
				if (Number == 0) break;
				string num = Number.ToString();
				if (num.Length == 1)
				{
					Number = 0;
					break;
				}
				
				Number = int.Parse(num.Remove(num.Length-1, 1));
				break;
			case ActionRepresentation.Clear:
				Number = 0;
				break;
			case ActionRepresentation.Enter:
				if (Generator.IsRight(Number))
				{
					Score.RightCount++;
				}
				else
				{
					Score.WrongCount++;
					PauseManager.Paused = true;
				}
				
				Score.SetLabels();
				Generator.Generate();
				Number = 0;
				break;
			
			case ActionRepresentation.SetMin:
				if (Number > Config.MaxGenerator) break;
				Config.MinGenerator = Number;
				Generator.Generate();
				break;
			case ActionRepresentation.SetMax:
				if (Number < Config.MinGenerator) break;
				Config.MaxGenerator = Number;
				Generator.Generate();
				break;
		}
	}
}
