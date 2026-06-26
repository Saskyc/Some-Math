using Godot;

namespace SomeMath.Extensions;

public static class NodeExtensions
{
    public static T GetChildOrNull<T>(this Node node, string name) where T : Node
    {
        foreach (var i in node.GetChildren())
        {
            if (i.Name == name && i.GetType() == typeof(T)) return i as T;
        }

        return null;
    }
    
    public static Node GetChildOrNull(this Node node, string name)
    {
        foreach (var i in node.GetChildren())
        {
            if (i.Name == name) return i;
        }

        return null;
    }

    public static Node GetSiblingOrNull(this Node node, string name)
    {
        var parent = node.GetParent();
        return parent?.GetChildOrNull(name);
    }
}