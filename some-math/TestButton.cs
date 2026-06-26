using System.Reflection;
using Godot;
using SomeMath.Attributes;
using SomeMath.Bases;
using SomeMath.Enums;

namespace SomeMath;

public partial class TestButton : Button, IReflectionMethods
{
	[Export] public InputTextMath TextInput;
	[Export] public ActionRepresentation Representation;

	public override void _Pressed()
	{
		TextInput.OnInput(Representation);
		GD.Print("Pressed: " + Representation);
		base._Pressed();
	}
}
