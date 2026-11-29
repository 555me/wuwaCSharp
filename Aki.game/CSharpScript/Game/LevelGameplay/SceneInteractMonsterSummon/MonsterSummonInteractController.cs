using System;
using System.Collections.Generic;
using Aki.Game.NewWorld.Player.Component;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay.SceneInteractMonsterSummon;

[Controller(0)]
public class MonsterSummonInteractController : ControllerBase
{
	private static MonsterSummonInteractController? _Instance;

	public static MonsterSummonInteractController Instance => _Instance;

	protected override bool OnClear()
	{
		ClearPendingPoint();
		return true;
	}

	public bool TryRequestMonsterSummonInteractAction()
	{
		MonsterSummonInteractModel instance = MonsterSummonInteractModel.Instance;
		if (instance.IsRequestPending)
		{
			return false;
		}
		PlayerSceneInteractComponent playerInteractComponent = GetPlayerInteractComponent();
		if (!(playerInteractComponent?.GetBestInteractPoint() is MonsterSummonInteractPoint monsterSummonInteractPoint))
		{
			return false;
		}
		long creatureDataId = monsterSummonInteractPoint.GetEntityHandle().CreatureDataId;
		List<ActionInfo> actions = monsterSummonInteractPoint.GetActions();
		if (creatureDataId <= 0 || actions == null || actions.Count <= 0)
		{
			return false;
		}
		int? num = playerInteractComponent.AddInteractingPoint(monsterSummonInteractPoint);
		if (!num.HasValue)
		{
			return false;
		}
		instance.BeginRequest(num.Value);
		ExploreSkillActionGroupRequest val = ExploreSkillActionGroupRequest.Create();
		val.EntityId = creatureDataId;
		val.Type = (ExploreSkillActionGroupType)1;
		Net.Instance.Call((ERequestMessageId)16848, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)OnRequestActionResponse, 0);
		return true;
	}

	private void OnRequestActionResponse(IMessage? msg, CallbackStatus? status)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ClearPendingPoint();
		ExploreSkillActionGroupResponse val = (ExploreSkillActionGroupResponse)msg;
		if (val != null && (int)val.Code != 0)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(val.Code, (EResponseMessageId)18771);
		}
	}

	private void ClearPendingPoint()
	{
		MonsterSummonInteractModel instance = MonsterSummonInteractModel.Instance;
		int? pendingPointId = instance.PendingPointId;
		if (pendingPointId.HasValue)
		{
			GetPlayerInteractComponent()?.RemoveInteractingPoint(pendingPointId.Value);
			instance.ClearRequest();
		}
	}

	private static PlayerSceneInteractComponent? GetPlayerInteractComponent()
	{
		int? id = PlayerInfoModel.Instance.GetId();
		if (!id.HasValue)
		{
			return null;
		}
		WorldEntity? playerEntity = FormationDataController.Instance.GetPlayerEntity(id.Value);
		if (playerEntity == null)
		{
			return null;
		}
		return ((Entity)playerEntity).GetComponent<PlayerSceneInteractComponent>();
	}

	public static MonsterSummonInteractController GetOrCreateInstance()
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
		_Instance = new MonsterSummonInteractController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MonsterSummonInteractController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
