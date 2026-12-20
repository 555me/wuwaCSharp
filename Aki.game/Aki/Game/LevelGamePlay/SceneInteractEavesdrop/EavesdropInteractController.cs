using System;
using System.Collections.Generic;
using Aki.Game.Module.Eavesdrop;
using Aki.Game.NewWorld.Player.Component;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Google.Protobuf;

namespace Aki.Game.LevelGamePlay.SceneInteractEavesdrop;

[Controller(0)]
public class EavesdropInteractController : ControllerBase
{
	private static EavesdropInteractController? _Instance;

	public static EavesdropInteractController Instance => _Instance;

	protected override bool OnClear()
	{
		ClearEavesdropInteract();
		return true;
	}

	public bool IsEavesdropInteractPointSelected()
	{
		return GetPlayerInteractComponent()?.GetBestInteractPoint() is EavesdropInteractPoint;
	}

	public bool TryRequestEavesdropInteractAction()
	{
		EavesdropInteractModel model = EavesdropInteractModel.Instance;
		if (!EavesdropController.Instance.IsGameplayActive || model.IsEavesdropping)
		{
			return false;
		}
		PlayerSceneInteractComponent playerInteractComponent = GetPlayerInteractComponent();
		if (!(playerInteractComponent?.GetBestInteractPoint() is EavesdropInteractPoint eavesdropInteractPoint))
		{
			return false;
		}
		long creatureDataId = eavesdropInteractPoint.GetEntityHandle().CreatureDataId;
		List<ActionInfo> actions = eavesdropInteractPoint.GetActions();
		if (creatureDataId <= 0 || actions == null || actions.Count <= 0)
		{
			return false;
		}
		int? num = playerInteractComponent.AddInteractingPoint(eavesdropInteractPoint);
		if (!num.HasValue)
		{
			return false;
		}
		model.BeginRequest(num.Value);
		int requestId = model.RequestId;
		if (!model.SetEavesdropping(isEavesdropping: true))
		{
			ClearPendingPoint();
			return false;
		}
		ExploreSkillActionGroupRequest val = ExploreSkillActionGroupRequest.Create();
		val.EntityId = creatureDataId;
		val.Type = (ExploreSkillActionGroupType)2;
		bool isCalling = true;
		bool rejectedBeforeSend = false;
		Net.Instance.Call((ERequestMessageId)16848, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? status) =>
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected Obj, but got Unknown
			if (model.IsRequestPending && model.RequestId == requestId)
			{
				if (isCalling && msg == null && status == null)
				{
					rejectedBeforeSend = true;
				}
				OnRequestActionResponse((ExploreSkillActionGroupResponse)msg);
			}
		}), 0);
		isCalling = false;
		return !rejectedBeforeSend;
	}

	private void OnRequestActionResponse(ExploreSkillActionGroupResponse? response)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (response == null)
		{
			ClearEavesdropInteract();
			return;
		}
		if ((int)response.Code == 0)
		{
			ClearPendingPoint();
			return;
		}
		ClearEavesdropInteract();
		ErrorCodeController.Instance.OpenErrorCodeTipView(response.Code, (EResponseMessageId)18771);
	}

	public void ClearEavesdropInteract()
	{
		ClearPendingPoint();
		EavesdropInteractModel.Instance.SetEavesdropping(isEavesdropping: false);
	}

	private void ClearPendingPoint()
	{
		EavesdropInteractModel instance = EavesdropInteractModel.Instance;
		int? pendingPointId = instance.PendingPointId;
		if (pendingPointId.HasValue)
		{
			instance.ClearRequest();
			GetPlayerInteractComponent()?.RemoveInteractingPoint(pendingPointId.Value);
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

	public static EavesdropInteractController GetOrCreateInstance()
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
		_Instance = new EavesdropInteractController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EavesdropInteractController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
