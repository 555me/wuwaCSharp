using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.NewWorld.Player.Component;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Google.Protobuf;

namespace Aki.Game.LevelGamePlay.SceneInteractExplore;

[Controller(0)]
public class CustomExploreInteractController : ControllerBase
{
	private static CustomExploreInteractController? _Instance;

	public static CustomExploreInteractController Instance => _Instance;

	protected override bool OnClear()
	{
		ClearInteraction();
		return true;
	}

	public bool Start(int entityId)
	{
		CustomExploreInteractModel instance = CustomExploreInteractModel.Instance;
		if (instance.IsInteracting)
		{
			return false;
		}
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(PlayerInfoModel.Instance.GetId().Value);
		PlayerSceneInteractComponent playerSceneInteractComponent = ((playerEntity != null) ? ((Entity)playerEntity).GetComponent<PlayerSceneInteractComponent>() : null);
		if (!(playerSceneInteractComponent?.GetBestInteractPoint() is CustomExploreInteractPoint point))
		{
			return false;
		}
		int? num = playerSceneInteractComponent.AddInteractingPoint(point);
		if (!num.HasValue)
		{
			return false;
		}
		instance.BeginInteraction(entityId, num.Value);
		return true;
	}

	public bool End(int entityId)
	{
		CustomExploreInteractModel instance = CustomExploreInteractModel.Instance;
		if (!instance.IsInteracting || instance.InteractingEntityId != entityId)
		{
			return false;
		}
		int value = instance.InteractingPointId.Value;
		CustomExploreInteractPoint customExploreInteractPoint = SceneInteractPointManager.Instance.GetPoint(value) as CustomExploreInteractPoint;
		ClearInteraction();
		if (customExploreInteractPoint != null)
		{
			RequestAction(customExploreInteractPoint);
		}
		return true;
	}

	private void ClearInteraction()
	{
		CustomExploreInteractModel instance = CustomExploreInteractModel.Instance;
		if (instance.InteractingPointId.HasValue && instance.InteractingEntityId.HasValue)
		{
			EntitySystem.Instance.GetComponent<PlayerSceneInteractComponent>(instance.InteractingEntityId.Value)?.RemoveInteractingPoint(instance.InteractingPointId.Value);
		}
		instance.ClearInteraction();
	}

	private static void RequestAction(CustomExploreInteractPoint customPoint)
	{
		long creatureDataId = customPoint.GetEntityHandle().CreatureDataId;
		List<ActionInfo> actions = customPoint.GetActions();
		if (creatureDataId <= 0 || actions == null || actions.Count == 0)
		{
			return;
		}
		ExploreSkillActionGroupRequest val = ExploreSkillActionGroupRequest.Create();
		val.EntityId = creatureDataId;
		val.Type = (ExploreSkillActionGroupType)0;
		Net.Instance.Call((ERequestMessageId)16848, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			ExploreSkillActionGroupResponse val2 = (ExploreSkillActionGroupResponse)msg;
			if (val2 != null && (int)val2.Code != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, (EResponseMessageId)18771);
			}
		}), 0);
	}

	public static CustomExploreInteractController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new CustomExploreInteractController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CustomExploreInteractController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
