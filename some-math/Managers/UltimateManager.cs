using System;
using System.Collections.Generic;
using System.Reflection;
using Godot;

namespace SomeMath.Managers;

public partial class UltimateManager : Node2D
{
	public const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic | 
									  BindingFlags.Instance | BindingFlags.Static;

	public List<Node> GetAllChildren()
	{
		var list = new List<Node>();
		AllChildren(this, list.Add);
		return list;
	}
	
	public override void _Ready()
	{
		AllChildren(this, (node) =>
		{
			if (typeof(IManager).IsAssignableFrom(node.GetType()))
			{
				HandleManager(node);
			}
			
			var properties = node.GetType().GetProperties(Flags);
			var fields = node.GetType().GetFields(Flags);
			var methods = node.GetType().GetMethods(Flags);
			
			foreach (var property in properties)
			{
				if (property.SetMethod == null) continue;
				
				if (typeof(UltimateManager).IsAssignableFrom(property.PropertyType))
				{
					property.SetValue(node, this);
					GD.Print("A: - " + property.Name);
				}
			}
			
			foreach (var field in fields)
			{
				if (typeof(UltimateManager).IsAssignableFrom(field.FieldType))
				{
					field.SetValue(node, this);
					GD.Print("A: - " + field.Name);
				}
			}

			foreach (var method in methods)
			{
				if (!method.Name.ToLower().Contains('_') && method.Name.ToLower().Contains("onultimate") && method.GetParameters().Length == 0)
				{
					method.Invoke(node, []);
				} 
			}
		});
		base._Ready();
	}

	public void AllChildren(Node node, Action<Node> action)
	{
		foreach (var i in node.GetChildren())
		{
			try
			{
				action.Invoke(i);
			}
			catch (Exception e)
			{
				GD.PrintErr(e);
			}
			GD.Print("A: " + i.Name);
			AllChildren(i, action);
		}
	}

	public void HandleManager(Node managerNode)
	{
		foreach (var receiverNode in GetAllChildren())
		{
			if (receiverNode == managerNode) continue;
			Type receiverType = receiverNode.GetType();
			foreach (var j in receiverType.GetProperties(Flags))
			{
				if (j.SetMethod == null) continue;
				
				if (managerNode.GetType().IsAssignableFrom(j.PropertyType))
				{
					j.SetValue(receiverNode, managerNode);
				}
			}
			
			foreach (var j in receiverType.GetFields(Flags))
			{
				if (managerNode.GetType().IsAssignableFrom(j.FieldType))
				{
					j.SetValue(receiverNode, managerNode);
				}
			}
			
			foreach (var j in receiverType.GetMethods(Flags))
			{
				if (!j.Name.Contains('_') && j.Name.ToLower() == "onmanager" &&
					j.GetParameters().Length == 1 && j.GetParameters()[0].ParameterType == typeof(Type))
				{
					j.Invoke(receiverNode, [managerNode.GetType()]);
				}
			}
		}
	}
}
