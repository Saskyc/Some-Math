using System;
using System.Reflection;
using Godot;

namespace SomeMath.Bases;

public interface IReflectionMethods
{
    public virtual void OnUltimate() {}
    public virtual void OnManager(Type type) { }
    
    public virtual void OnSibling(Node node, MemberInfo memberInfo) {}
    public virtual void OnAllSiblingsLoaded() {}
    
    public virtual void OnChild(Node node, MemberInfo memberInfo) {}
    public virtual void OnAllChildrenLoaded() {}
    
    public virtual void FullyLoaded() { }
}