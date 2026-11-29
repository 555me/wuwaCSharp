using System;
using Aki.Protocol;
using CSharpScript.Core.Common;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class CombatPreprocessAttribute : DecoratorDefineAttribute
{
	public CombatPreprocessAttribute(ENotifyMessageId notifyKey)
	{
	}
}
