using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.LevelEvents.SimpleGameplay.Handlers;
using Aki.TDConfigMgr.Action;

namespace Aki.Game.LevelGamePlay.LevelEvents.SimpleGameplay;

public class SimpleGameplayHandlerRegistry : IStaticVariableResetter
{
	public static SimpleGameplayHandlerMap<ISimpleGameplayOpenHandler>? Open;

	public static Dictionary<ESimpleGameplayType, ESimpleGameplayOpenRequirement>? OpenRequirements;

	private static void RegisterAllGenerated()
	{
		RegisterOpenCore(new DartsOpenHandler(), ESimpleGameplayOpenRequirement.BindCreatureData | ESimpleGameplayOpenRequirement.BindSelfEvents);
		RegisterOpenCore(new DragActorOpenHandler(), ESimpleGameplayOpenRequirement.None);
		RegisterOpenCore(new FlowerSeaEscapeOpenHandler(), ESimpleGameplayOpenRequirement.None);
	}

	static SimpleGameplayHandlerRegistry()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Open = new SimpleGameplayHandlerMap<ISimpleGameplayOpenHandler>();
		OpenRequirements = new Dictionary<ESimpleGameplayType, ESimpleGameplayOpenRequirement>();
		RegisterAllGenerated();
	}

	public static void ResetStaticDefaultValue()
	{
		Open = null;
		OpenRequirements = null;
	}

	public static void RegisterOpen<TConfig>(ISimpleGameplayOpenHandler<TConfig> handler, ESimpleGameplayOpenRequirement requirements = ESimpleGameplayOpenRequirement.None) where TConfig : IUiGame
	{
		RegisterOpenCore(handler, requirements);
	}

	private static void RegisterOpenCore(ISimpleGameplayOpenHandler handler, ESimpleGameplayOpenRequirement requirements)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Open?.Register(handler);
		if (OpenRequirements != null)
		{
			OpenRequirements[handler.Type] = requirements;
		}
	}

	public static bool TryOpen(OpenSimpleGameplay parameters, ISimpleGameplayOpenHost host)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		IUiGame gameplayConfig = parameters.GameplayConfig;
		ISimpleGameplayOpenHandler simpleGameplayOpenHandler = Open?.Get(gameplayConfig.Type);
		if (simpleGameplayOpenHandler == null)
		{
			return false;
		}
		if (OpenRequirements == null || !OpenRequirements.TryGetValue(gameplayConfig.Type, out var value))
		{
			value = ESimpleGameplayOpenRequirement.None;
		}
		if (HasRequirement(value, ESimpleGameplayOpenRequirement.Entity))
		{
			Entity? contextEntity = host.ContextEntity;
			if (contextEntity == null || !((ObjectBase)contextEntity).Valid)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Type", gameplayConfig.Type);
				buffer[1] = ("ContextEntityId", host.ContextEntityId);
				instance.Error((ELogModule)103, (ELogAuthor)73, "[SimpleGameplayHandlerRegistry] 上下文不合法：玩法需要有效实体", (ReadOnlySpan<(string, object)>)buffer);
				return true;
			}
		}
		if (HasRequirement(value, ESimpleGameplayOpenRequirement.BindCreatureData))
		{
			CreatureDataComponent component = host.ContextEntity.GetComponent<CreatureDataComponent>();
			if (component == null)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Type", gameplayConfig.Type);
				buffer2[1] = ("ContextEntityId", host.ContextEntityId);
				instance2.Error((ELogModule)103, (ELogAuthor)73, "[SimpleGameplayHandlerRegistry] 上下文实体缺少 CreatureDataComponent", (ReadOnlySpan<(string, object)>)buffer2);
				return true;
			}
			host.SetCreatureDataId(component.GetCreatureDataId());
		}
		if (HasRequirement(value, ESimpleGameplayOpenRequirement.BindSelfEvents))
		{
			host.SetFinishSendSelfEvent(parameters.FinishSendSelfEvent);
			host.SetFailSendSelfEvent(parameters.FailSendSelfEvent);
		}
		simpleGameplayOpenHandler.Open(gameplayConfig, parameters, host);
		return true;
	}

	private static bool HasRequirement(ESimpleGameplayOpenRequirement requirements, ESimpleGameplayOpenRequirement flag)
	{
		return (requirements & flag) == flag;
	}
}
