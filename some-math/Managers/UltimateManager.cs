using System;
using System.Collections.Generic;
using System.Reflection;
using Godot;
using SomeMath.Attributes;
using SomeMath.Bases;
using SomeMath.Extensions;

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
			try
			{
				if (typeof(IManager).IsAssignableFrom(node.GetType()))
				{
					HandleManager(node);
				}

				HandleUltimate(node);
				HandleSibling(node);
				HandleChildrenToProp(node);
				FullyLoaded(node);
			}
			catch (Exception e)
			{
				GD.PrintErr(e);
			}
			
		});
		base._Ready();
	}

	public static void FullyLoaded(Node node)
	{
		MethodInfo method = node.GetType().GetMethod("FullyLoaded");
		if (method != null && method.GetParameters().Length == 0) method.Invoke(node, []);
	}

	public static void HandleSibling(Node node)
	{
		var properties = node.GetType().GetProperties(Flags);
		var fields = node.GetType().GetFields(Flags);
		
		IReflectionMethods reflectionMethods = node as IReflectionMethods;
		
		foreach (var field in fields)
		{
			if (!typeof(Node).IsAssignableFrom(field.FieldType)) continue;
			if (field.GetCustomAttribute(typeof(SiblingAttribute)) is not SiblingAttribute) continue;
			var sibling = node.GetSiblingOrNull(field.Name);
			if (sibling == null) continue;
			if(!sibling.GetType().IsAssignableFrom(field.FieldType)) continue;
			field.SetValue(node, sibling);
			reflectionMethods?.OnSibling(sibling, field);
		}
		
		foreach (var property in properties)
		{
			if (property.SetMethod == null) continue;
			if (!typeof(Node).IsAssignableFrom(property.PropertyType)) continue;
			if (property.GetCustomAttribute(typeof(SiblingAttribute)) is not SiblingAttribute) continue;
			var sibling = node.GetSiblingOrNull(property.Name);
			if (sibling == null) continue;
			if(!sibling.GetType().IsAssignableFrom(property.PropertyType)) continue;
			property.SetValue(node, sibling);
			reflectionMethods?.OnSibling(sibling, property);
		}
		
		reflectionMethods?.OnAllSiblingsLoaded();
	}
	
	public static void HandleChildrenToProp(Node node)
	{
		var properties = node.GetType().GetProperties(Flags);
		var fields = node.GetType().GetFields(Flags);
		
		IReflectionMethods reflectionMethods = node as IReflectionMethods;
		
		foreach (var field in fields)
		{
			if (!typeof(Node).IsAssignableFrom(field.FieldType)) continue;
			if (field.GetCustomAttribute(typeof(ChildAttribute)) is not ChildAttribute) continue;
			var child = node.GetChildOrNull(field.Name);
			if (child == null) continue;
			if(!child.GetType().IsAssignableFrom(field.FieldType)) continue;
			field.SetValue(node, child);
			reflectionMethods?.OnChild(child, field);
		}
		
		foreach (var property in properties)
		{
			if (property.SetMethod == null) continue;
			if (!typeof(Node).IsAssignableFrom(property.PropertyType)) continue;
			if (property.GetCustomAttribute(typeof(ChildAttribute)) is not ChildAttribute) continue;
			var child = node.GetChildOrNull(property.Name);
			if (child == null) continue;
			if(!child.GetType().IsAssignableFrom(property.PropertyType)) continue;
			property.SetValue(node, child);
			reflectionMethods?.OnChild(child, property);
		}
		
		reflectionMethods?.OnAllChildrenLoaded();
	}

	public void HandleUltimate(Node node)
	{
		var properties = node.GetType().GetProperties(Flags);
		var fields = node.GetType().GetFields(Flags);
		var methods = node.GetType().GetMethods(Flags);
			
		foreach (var property in properties)
		{
			if (property.SetMethod == null) continue;
				
			if (typeof(UltimateManager).IsAssignableFrom(property.PropertyType))
			{
				property.SetValue(node, this);
				//GD.Print("A: - " + property.Name);
			}
		}
			
		foreach (var field in fields)
		{
			if (typeof(UltimateManager).IsAssignableFrom(field.FieldType))
			{
				field.SetValue(node, this);
				//GD.Print("A: - " + field.Name);
			}
		}

		foreach (var method in methods)
		{
			if (!method.Name.ToLower().Contains('_') && method.Name.ToLower().Contains("onultimate") && method.GetParameters().Length == 0)
			{
				method.Invoke(node, []);
			} 
		}
	}
	
	public static void AllChildren(Node node, Action<Node> action)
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
			//GD.Print("A: " + i.Name);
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
