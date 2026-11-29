using System;
using Aki.Protocol;

namespace CSharpScript.Game.Module.QuickTimeAction.Condition;

public class AttributeListenerHandle
{
	public int Id;

	public Action<EAttributeType, float, float> Callback;

	public AttributeListenerHandle(int id, Action<EAttributeType, float, float> callback)
	{
		Id = id;
		Callback = callback;
	}
}
