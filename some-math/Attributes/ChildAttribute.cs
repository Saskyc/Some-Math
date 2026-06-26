using System;
using System.ComponentModel.DataAnnotations;

namespace SomeMath.Attributes;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public class ChildAttribute : Attribute;