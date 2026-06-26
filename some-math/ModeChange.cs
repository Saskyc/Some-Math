using Godot;
using SomeMath.Enums;
using SomeMath.Managers;

namespace SomeMath;

public partial class ModeChange : Godot.Button
{
	public PauseManager PauseManager;
	public ModeManager ModeManager;

	[Export] public ModeType Mode;
	public override void _Pressed()
	{
		if (PauseManager.Paused) return;
		ModeManager.Type = Mode;
		base._Pressed();
	}
}
