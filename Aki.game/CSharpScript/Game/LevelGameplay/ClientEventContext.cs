using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay;

public class ClientEventContext : GeneralContext
{
	public EEventName? EventName;

	public object?[]? Params;

	public object? GetEventHandleParams(int index)
	{
		object?[]? array = Params;
		if (array == null)
		{
			return null;
		}
		return ListExtensions.GetValueOrDefault<object>((IReadOnlyList<object>)array, index);
	}

	public ClientEventContext()
	{
		Type = EGeneralContextType.ClientEvent;
	}

	public override void Reset()
	{
		EventName = null;
		Params = null;
	}

	public static ClientEventContext Create(EEventName eventName, params object?[] @params)
	{
		ClientEventContext obj = GeneralContext.GetObj(EGeneralContextType.ClientEvent, null, () => new ClientEventContext()) as ClientEventContext;
		obj.EventName = eventName;
		obj.Params = @params;
		return obj;
	}
}
