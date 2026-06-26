using SomeMath.Bases;
using SomeMath.Enums;

namespace SomeMath.Managers;

public partial class ModeManager : Godot.Node, IManager
{
	public NumberGeneratorManager GeneratorManager;
	
	private ModeType _type = ModeType.Plus;
	public ModeType Type
	{
		get => _type;
		set
		{
			_type = value;
			GeneratorManager.Generate();
		} 
	}
	
}
