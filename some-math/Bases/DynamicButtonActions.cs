using System;
using System.Collections.Generic;
using Godot;

namespace SomeMath.Bases;

public partial class DynamicButtonActions : Button
{
	private List<Action> _onPressed = [];

	public void AddAction(Action action)
	{
		_onPressed.Add(action);
	}

	public override void _Pressed()
	{
		foreach (var i in _onPressed)
		{
			try
			{
				i.Invoke();
			}
			catch (Exception e)
			{
				GD.PrintErr(e);
			}
		}
		base._Pressed();
	}
}
