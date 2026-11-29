using System.Collections.Generic;

namespace Aki.Game.NewWorld.Character.Custom.Components.Range;

internal class MessageRegisterCallBackInfo
{
	public List<MessageRegisterCallback> EnterCallbacks;

	public List<MessageRegisterCallback> LeaveCallback;

	public List<MessageRegisterCallback> InitCallback;

	public MessageRegisterCallBackInfo()
	{
		EnterCallbacks = new List<MessageRegisterCallback>();
		LeaveCallback = new List<MessageRegisterCallback>();
		InitCallback = new List<MessageRegisterCallback>();
	}
}
