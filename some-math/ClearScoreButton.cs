using SomeMath.Managers;

namespace SomeMath;

public partial class ClearScoreButton : Godot.Button
{
	public ScoreManager Score;
	public PauseManager PauseManager;
	
	public override void _Pressed()
	{
		if (PauseManager.Paused) return;
		Score.Clear();
		base._Pressed();
	}
}
