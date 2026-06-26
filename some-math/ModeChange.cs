using Godot;
using SomeMath.Managers;

namespace SomeMath;

public partial class ModeChange : Godot.Button
{
	public ModeManager ModeManager;

	[Export] public ModeType Mode;
	public override void _Pressed()
	{
		ModeManager.Type = Mode;
		base._Pressed();
	}
}
