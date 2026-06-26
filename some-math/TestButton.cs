using Godot;

namespace SomeMath;

public partial class TestButton : Button
{
	[Export] public InputTextMath TextInput;
	[Export] public ActionRepresentation Representation;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	public override void _Pressed()
	{
		TextInput.OnInput(Representation);
		GD.Print("Pressed: " + Representation);
		base._Pressed();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
