using System;
using Aki.Protocol;
using CSharpScript.Core.Common;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class CombatListenAttribute : DecoratorDefineAttribute
{
	public CombatListenAttribute(ENotifyMessageId notifyKey, bool needSync, bool needCache = false)
	{
	}
}
