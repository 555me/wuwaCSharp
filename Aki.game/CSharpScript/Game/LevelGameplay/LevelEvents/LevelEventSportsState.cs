using System;
using Aki.Game.NewWorld.Character.Common.Component.Move;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSportsState : LevelEventBase
{
	public LevelEventSportsState(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected I4, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected I4, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (inParams == null)
		{
			FinishExecute(value: false);
			return;
		}
		ISportConfig config = ((SetSportsState)((inParams is SetSportsState) ? inParams : null)).Config;
		ESportStateType type = config.Type;
		switch ((int)type)
		{
		case 3:
			SetMovementState(config.Type);
			break;
		case 0:
			CharacterSlideComponent.SetSlideConfig(((ISlideConfig)((config is ISlideConfig) ? config : null)).SlideId);
			break;
		case 1:
		{
			ISkiConfig val = (ISkiConfig)(object)((config is ISkiConfig) ? config : null);
			ESkiConfig type2 = val.Config.Type;
			switch ((int)type2)
			{
			case 0:
			{
				ISkiConfigType config4 = val.Config;
				EnterSkiMode((IOpenSkiConfig)(object)((config4 is IOpenSkiConfig) ? config4 : null), context);
				break;
			}
			case 1:
			{
				ISkiConfigType config3 = val.Config;
				ExitSkiMode((ICloseSkiConfig)(object)((config3 is ICloseSkiConfig) ? config3 : null), context);
				break;
			}
			case 2:
			{
				ISkiConfigType config2 = val.Config;
				SetSkiAccel((IAccelerateSkiConfig)(object)((config2 is IAccelerateSkiConfig) ? config2 : null), context);
				break;
			}
			}
			break;
		}
		case 2:
			EnterBudClimbing((IPetalGrabConfig)(object)((config is IPetalGrabConfig) ? config : null), context);
			break;
		}
	}

	private void EnterBudClimbing(IPetalGrabConfig config, GeneralContext context)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("FirstGrabEntityId", config.FirstGrabEntityId);
		buffer[1] = ("ContextSource", ParseSource(context));
		instance.Info((ELogModule)122, (ELogAuthor)58, "[LevelEventSportsState] 进入花苞抓握", (ReadOnlySpan<(string, object)>)buffer);
		Entity val = Global.BaseCharacter?.GetEntityNoBlueprint();
		if (val == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("ContextType", context.Type);
			buffer2[1] = ("ContextSource", ParseSource(context));
			instance2.Error((ELogModule)122, (ELogAuthor)58, "[LevelEventSportsState][花苞抓握] 花苞抓握目前仅支持主角触发", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		EntityHandle? entityHandle = CreatureModel.Instance?.GetEntityByPbDataId(config.FirstGrabEntityId);
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemRoleMotionInteractComponent>() : null);
		}
		SceneItemRoleMotionInteractComponent sceneItemRoleMotionInteractComponent = (SceneItemRoleMotionInteractComponent)obj;
		if (sceneItemRoleMotionInteractComponent == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("FirstGrabEntityId", config.FirstGrabEntityId);
			buffer3[1] = ("ContextSource", ParseSource(context));
			instance3.Error((ELogModule)122, (ELogAuthor)58, "[LevelEventSportsState][花苞抓握] 首个抓握点实体或运动交互组件不可用", (ReadOnlySpan<(string, object)>)buffer3);
		}
		else
		{
			CharacterBudClimbingComponent component = val.GetComponent<CharacterBudClimbingComponent>();
			if (component == null || !component.EnterBudClimbing(sceneItemRoleMotionInteractComponent))
			{
				Log.Instance.Error((ELogModule)122, (ELogAuthor)58, "[LevelEventSportsState] 进入花苞抓握失败", new ReadOnlySpan<(string, object)>(("FirstGrabEntityId", (object)config.FirstGrabEntityId)));
			}
		}
	}

	private void EnterSkiMode(IOpenSkiConfig config, GeneralContext context)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		switch (context.Type)
		{
		default:
			Log.Instance.Error((ELogModule)122, (ELogAuthor)6, "LevelEventSportsState Ski: 类型必须对应GeneralLogicTreeContext | Entity | Trigger", new ReadOnlySpan<(string, object)>(("ContextType", (object)context.Type)));
			break;
		case EGeneralContextType.Entity:
		case EGeneralContextType.Trigger:
		case EGeneralContextType.GeneralLogicTree:
		{
			Entity val = null;
			string text = ParseSource(context);
			if ((int)((ISkiConfigType)config).Target.Type == 3)
			{
				val = Global.BaseCharacter?.GetEntityNoBlueprint();
			}
			if (val == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ContextType", context.Type);
				buffer[1] = ("ContextSource", text);
				instance.Error((ELogModule)122, (ELogAuthor)51, "目前仅Role支持触发滑雪模式", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				bool flag = text == "180700235";
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("Type", context.Type);
				buffer2[1] = ("ContextSource", text);
				buffer2[2] = ("NeedSetBase", flag);
				instance2.Info((ELogModule)122, (ELogAuthor)51, "进入滑雪模式", (ReadOnlySpan<(string, object)>)buffer2);
				val.GetComponent<CharacterSlideComponent>()?.EnterSkiMode(config, flag);
			}
			break;
		}
		}
	}

	private void ExitSkiMode(ICloseSkiConfig config, GeneralContext context)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Invalid comparison between Unknown and I4
		switch (context.Type)
		{
		default:
			Log.Instance.Error((ELogModule)122, (ELogAuthor)6, "LevelEventSportsState Ski: 类型必须对应GeneralLogicTreeContext | Entity | LevelPlay | Trigger", new ReadOnlySpan<(string, object)>(("ContextType", (object)context.Type)));
			break;
		case EGeneralContextType.Entity:
		case EGeneralContextType.LevelPlay:
		case EGeneralContextType.Trigger:
		case EGeneralContextType.GeneralLogicTree:
		{
			Entity val = null;
			string item = ParseSource(context);
			if ((int)((ISkiConfigType)config).Target.Type == 3)
			{
				val = Global.BaseCharacter?.GetEntityNoBlueprint();
			}
			if (val == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ContextType", context.Type);
				buffer[1] = ("ContextSource", item);
				instance.Error((ELogModule)122, (ELogAuthor)51, "目前仅Role支持关闭滑雪模式", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Type", context.Type);
				buffer2[1] = ("ContextSource", item);
				instance2.Info((ELogModule)122, (ELogAuthor)51, "退出滑雪模式", (ReadOnlySpan<(string, object)>)buffer2);
				val.GetComponent<CharacterSlideComponent>()?.ExitSkiMode();
			}
			break;
		}
		}
	}

	private void SetMovementState(ESportStateType type)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		Entity val = Global.BaseCharacter?.GetEntityNoBlueprint();
		if (val == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)58, "[LevelEventSportsState][SetMovementState] 目前仅支持主角触发", default(ReadOnlySpan<(string, object)>));
			return;
		}
		CharacterActorComponent component = val.GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)58, "[LevelEventSportsState][SetMovementState] 角色运动组件不可用", default(ReadOnlySpan<(string, object)>));
		}
		else if ((int)type == 3)
		{
			component.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)6,
				CustomMode = 19,
				Context = "[CharacterFlowerFlyingComponent.LevelEventSportsState]"
			});
		}
	}

	private void SetSkiAccel(IAccelerateSkiConfig config, GeneralContext context)
	{
		if (!(context is TriggerContext))
		{
			Log.Instance.Error((ELogModule)122, (ELogAuthor)6, "LevelEventSportsState Ski: Triggered类型必须对应TriggerContext", new ReadOnlySpan<(string, object)>(("ContextType", (object)context.Type)));
			return;
		}
		TriggerContext triggerContext = context as TriggerContext;
		EntitySystem.Instance.GetComponent<CharacterSlideComponent>(triggerContext.OtherEntityId.Value)?.SetSkiAccel(config);
	}

	private string ParseSource(GeneralContext inContext)
	{
		string result = "";
		switch (inContext.Type)
		{
		case EGeneralContextType.Entity:
			result = EntitySystem.Instance.GetComponent<CreatureDataComponent>((inContext as EntityContext).EntityId.Value)?.GetPbDataId().ToString() ?? "";
			break;
		case EGeneralContextType.GeneralLogicTree:
		{
			GeneralLogicTreeContext generalLogicTreeContext = inContext as GeneralLogicTreeContext;
			result = $"{generalLogicTreeContext.TreeConfigId}/{generalLogicTreeContext.NodeId}";
			break;
		}
		case EGeneralContextType.LevelPlay:
			result = $"LevelPlay:{(inContext as LevelPlayContext).LevelPlayId}";
			break;
		case EGeneralContextType.Trigger:
			result = EntitySystem.Instance.GetComponent<CreatureDataComponent>((inContext as TriggerContext).TriggerEntityId.Value)?.GetPbDataId().ToString() ?? "";
			break;
		}
		return result;
	}
}
