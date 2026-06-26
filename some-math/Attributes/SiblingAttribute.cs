using System;

namespace SomeMath.Attributes;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class SiblingAttribute : Attribute;