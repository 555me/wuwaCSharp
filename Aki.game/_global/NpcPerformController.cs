using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using Google.Protobuf;

[Controller(0)]
public class NpcPerformController : ControllerBase
{
	public Dictionary<int, HashSet<EForceVisibleReason>> ForceNpcDitherVisibleMap = new Dictionary<int, HashSet<EForceVisibleReason>>();

	public Dictionary<int, HashSet<string>> EntityLookAtCacheForId = new Dictionary<int, HashSet<string>>();

	public Dictionary<string, INpcInterestLookAtParamGroup> EntityLookAtCacheForKey = new Dictionary<string, INpcInterestLookAtParamGroup>();

	private static NpcPerformController? _Instance;

	public static NpcPerformController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)16291, (Action<IMessage, CallbackStatus>)SetPerformStateNotify);
		EventSystem.Instance.Add<ITrackData>(EEventName.TrackMark, OnTrackMark);
		EventSystem.Instance.Add<ITrackData>(EEventName.UnTrackMark, OnUnTrackMark);
		Net.Instance.Register((ENotifyMessageId)16134, (Action<IMessage, CallbackStatus>)OnShopBuyNotify);
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)16291);
		EventSystem.Instance.Remove(EEventName.TrackMark, (Delegate)new Action<ITrackData>(OnTrackMark));
		EventSystem.Instance.Remove(EEventName.UnTrackMark, (Delegate)new Action<ITrackData>(OnUnTrackMark));
		Net.Instance.UnRegister((ENotifyMessageId)16134);
		return true;
	}

	protected void SetPerformStateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SetNpcPerformStateNotify val = (SetNpcPerformStateNotify)msg;
		EntityHandle entity = CreatureModel.Instance.GetEntity(val.EntityId);
		if (entity != null)
		{
			WorldEntity? entity2 = entity.Entity;
			if (((entity2 != null) ? new bool?(((Entity)entity2).IsInit) : ((bool?)null)) == true)
			{
				((Entity)entity.Entity).GetComponent<CommonNpcPerformComponent>().PerformGroupController.SwitchPerformState(val.State);
			}
		}
	}

	protected void OnTrackMark(ITrackData data)
	{
		if (data.TrackTarget is TTrackTarget_Int { Value: var value } && value != 0)
		{
			ForceSetNpcDitherVisible(enable: true, value, EForceVisibleReason.TrackMark);
		}
	}

	protected void OnUnTrackMark(ITrackData data)
	{
		if (data.TrackTarget is TTrackTarget_Int { Value: var value } && value != 0)
		{
			ForceSetNpcDitherVisible(enable: false, value, EForceVisibleReason.TrackMark);
		}
	}

	public void ForceSetNpcDitherVisible(bool enable, int pbDataId, EForceVisibleReason reason)
	{
		if (enable)
		{
			if (ForceNpcDitherVisibleMap.ContainsKey(pbDataId))
			{
				ForceNpcDitherVisibleMap[pbDataId].Add(reason);
				return;
			}
			ForceNpcDitherVisibleMap[pbDataId] = new HashSet<EForceVisibleReason> { reason };
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(pbDataId);
			if (entityByPbDataId != null && entityByPbDataId.IsInit)
			{
				((Entity)entityByPbDataId.Entity).GetComponent<NpcPerformComponent>()?.SetForceInShowRange(isShow: true);
			}
		}
		else
		{
			if (!ForceNpcDitherVisibleMap.ContainsKey(pbDataId))
			{
				return;
			}
			HashSet<EForceVisibleReason> hashSet = ForceNpcDitherVisibleMap[pbDataId];
			hashSet.Remove(reason);
			if (hashSet.Count <= 0)
			{
				ForceNpcDitherVisibleMap.Remove(pbDataId);
				EntityHandle entityByPbDataId2 = CreatureModel.Instance.GetEntityByPbDataId(pbDataId);
				if (entityByPbDataId2 != null && entityByPbDataId2.IsInit)
				{
					((Entity)entityByPbDataId2.Entity).GetComponent<NpcPerformComponent>()?.SetForceInShowRange(isShow: false);
				}
			}
		}
	}

	protected void OnShopBuyNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ShopBuyNotify val = (ShopBuyNotify)msg;
		ErrorCodeController.Instance.OpenErrorCodeScrollingTipsView(val.ErrorCode, Array.Empty<string>());
	}

	public void AddNpcLookAtParams(INpcInterestLookAtParamGroup param)
	{
		if (EntityLookAtCacheForKey.ContainsKey(param.Key))
		{
			return;
		}
		EntityLookAtCacheForKey[param.Key] = param;
		foreach (int pbDataId in param.PbDataIds)
		{
			if (!EntityLookAtCacheForId.TryGetValue(pbDataId, out HashSet<string> value))
			{
				value = new HashSet<string>();
				EntityLookAtCacheForId[pbDataId] = value;
			}
			value.Add(param.Key);
			WorldEntity? worldEntity = CreatureModel.Instance.GetEntityByPbDataId(pbDataId)?.Entity;
			CommonNpcPerformComponent commonNpcPerformComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CommonNpcPerformComponent>() : null);
			if (worldEntity != null && ((Entity)worldEntity).IsInit)
			{
				commonNpcPerformComponent?.InterestEventController.AddExternalLookAtInterestEvents(param);
			}
		}
	}

	public void RemoveNpcLookAtParams(string key)
	{
		if (!EntityLookAtCacheForKey.TryGetValue(key, out INpcInterestLookAtParamGroup value))
		{
			return;
		}
		foreach (int pbDataId in value.PbDataIds)
		{
			if (EntityLookAtCacheForId.TryGetValue(pbDataId, out HashSet<string> value2))
			{
				value2.Remove(key);
				if (value2.Count == 0)
				{
					EntityLookAtCacheForId.Remove(pbDataId);
				}
				WorldEntity? worldEntity = CreatureModel.Instance.GetEntityByPbDataId(pbDataId)?.Entity;
				CommonNpcPerformComponent commonNpcPerformComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CommonNpcPerformComponent>() : null);
				if (worldEntity != null && ((Entity)worldEntity).IsInit)
				{
					commonNpcPerformComponent?.InterestEventController.RemoveExternalInterestEvent(key);
				}
			}
		}
		EntityLookAtCacheForKey.Remove(value.Key);
	}

	public static NpcPerformController GetOrCreateInstance()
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
		_Instance = new NpcPerformController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static NpcPerformController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
