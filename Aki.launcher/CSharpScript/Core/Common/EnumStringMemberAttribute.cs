using System;

namespace CSharpScript.Core.Common;

[AttributeUsage(AttributeTargets.Field)]
public class EnumStringMemberAttribute : Attribute
{
	public EnumStringMemberAttribute(string Value)
	{
	}
}
