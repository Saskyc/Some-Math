using SomeMath.Managers;

namespace SomeMath;

public partial class ClearScoreButton : Godot.Button
{
	public ScoreManager Score;
	public override void _Pressed()
	{
		Score.Clear();
		base._Pressed();
	}
}
