using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents.SimpleGameplay;

public class SimpleGameplayHandlerMap<THandler> where THandler : ISimpleGameplayHandlerBase
{
	private readonly Dictionary<ESimpleGameplayType, THandler> Handlers = new Dictionary<ESimpleGameplayType, THandler>();

	public void Register(THandler handler)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		ESimpleGameplayType type = handler.Type;
		if (Handlers.TryGetValue(type, out var value) && (object)value != (object)handler)
		{
			Log instance = Log.Instance;
			string text = $"[SimpleGameplayHandlerRegistry] 重复注册 Handler: {type}, 后者覆盖前者";
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("exist", value);
			buffer[1] = ("new", handler);
			instance.Warn((ELogModule)101, (ELogAuthor)73, text, (ReadOnlySpan<(string, object)>)buffer);
		}
		Handlers[type] = handler;
	}

	public THandler? Get(ESimpleGameplayType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Handlers.GetValueOrDefault(type);
	}

	public void Unregister(ESimpleGameplayType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Handlers.Remove(type);
	}

	public List<ESimpleGameplayType> GetAllRegisteredTypes()
	{
		return new List<ESimpleGameplayType>(Handlers.Keys);
	}
}
