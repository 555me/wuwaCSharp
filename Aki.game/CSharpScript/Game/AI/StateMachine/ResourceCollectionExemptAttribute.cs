using System;

namespace CSharpScript.Game.AI.StateMachine;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class ResourceCollectionExemptAttribute : Attribute
{
	public string Reason { get; }

	public ResourceCollectionExemptAttribute(string reason)
	{
		Reason = reason;
	}
}
