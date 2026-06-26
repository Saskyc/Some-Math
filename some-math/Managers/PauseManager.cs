using System.Linq;
using System.Reflection;
using Godot;
using SomeMath.Attributes;
using SomeMath.Bases;
using SomeMath.Extensions;

namespace SomeMath.Managers;

public partial class PauseManager : Node, IManager, IReflectionMethods
{
	public NumberGeneratorManager Generator;
	
	private bool _paused = true;
	public bool Paused
	{
		get => _paused;
		set
		{
			if (_paused == value) return;
			_paused = value;
			foreach (var i in GetChildren().OfType<CanvasItem>())
			{
				if (_paused)
				{
					i.Show();
					continue;
				}
				i.Hide();
			}

			if (IsFullyLoaded)
			{
				if(_paused)
				{
					TheProblem.Text = Generator.ProblemMessage;
					CorrectAnswer.Text = Generator.RightNumber.ToString();
				}
				else
				{
					Generator.Generate();
				}
			}
		}
	}

	[Child] public Sprite2D Background { get; set; }
	[Child] public RichTextLabel GeneralLabel { get; set; }
	[Child] public RichTextLabel TheProblem { get; set; }
	[Child] public RichTextLabel CorrectAnswer { get; set; }
	[Child] public DynamicButtonActions ConfirmButton { get; set; }

	public bool IsFullyLoaded => Generator?.IsFullyLoaded ?? false;
	public void FullyLoaded()
	{
		ConfirmButton.AddAction(() =>
		{
			Paused = false;
		});
		Paused = false;
	}
}
