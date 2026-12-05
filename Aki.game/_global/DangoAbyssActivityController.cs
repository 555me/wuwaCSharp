using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Dango;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using Google.Protobuf.Collections;

public class DangoAbyssActivityController : ActivityControllerBase
{
	private static DangoAbyssActivityController? _Instance;

	public static DangoAbyssActivityController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiView_CelebrationGuideMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new DangoAbyssSubView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new DangoAbyssActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)17390, (Action<IMessage, CallbackStatus>)OnRoleInfoUpdate);
		Net.Instance.Register((ENotifyMessageId)23255, (Action<IMessage, CallbackStatus>)OnRoleAdd);
		Net.Instance.Register((ENotifyMessageId)23091, (Action<IMessage, CallbackStatus>)OnPluginInfoUpdate);
		Net.Instance.Register((ENotifyMessageId)25037, (Action<IMessage, CallbackStatus>)OnPluginRemove);
		Net.Instance.Register((ENotifyMessageId)21881, (Action<IMessage, CallbackStatus>)OnRewardStateUpdate);
		Net.Instance.Register((ENotifyMessageId)15136, (Action<IMessage, CallbackStatus>)OnPluginAdd);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)17390);
		Net.Instance.UnRegister((ENotifyMessageId)23255);
		Net.Instance.UnRegister((ENotifyMessageId)23091);
		Net.Instance.UnRegister((ENotifyMessageId)25037);
		Net.Instance.UnRegister((ENotifyMessageId)21881);
		Net.Instance.UnRegister((ENotifyMessageId)15136);
	}

	private DangoAbyssActivityData? GetCurrentOpenAbyssActivityData()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<int, ActivityBaseData> item in ActivityModel.Instance.GetAllActivityMap())
		{
			if ((int)item.Value.Type == 44)
			{
				return item.Value as DangoAbyssActivityData;
			}
		}
		return null;
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.DangoAbyssActivityOpen);
	}

	public void OpenCurrentRoleUpView()
	{
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)199, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return;
		}
		DangoRootViewData dangoRootViewData = new DangoRootViewData();
		dangoRootViewData.ActivityId = currentOpenAbyssActivityData.Id;
		UiManager.Instance.OpenView(EUiViewName.DangoAbyssRootView, dangoRootViewData);
	}

	private void OnRoleInfoUpdate(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AbyssRoleInfoUpdateNotify notify = (AbyssRoleInfoUpdateNotify)msg;
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)199, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return;
		}
		currentOpenAbyssActivityData.OnRoleInfoUpdate(notify);
		EventSystem.Instance.Emit(EEventName.OnAbyssRoleInfoUpdate);
	}

	private void OnRoleAdd(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AbyssRoleAddNotify val = (AbyssRoleAddNotify)msg;
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)199, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return;
		}
		currentOpenAbyssActivityData.OnAddRoleInfo(val);
		EventSystem.Instance.Emit(EEventName.OnAbyssAddRole);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (AbyssRoleInfo role in val.RoleList)
		{
			dictionary[role.Id] = role.Level;
		}
		DangoAbyssController.Instance.OpenGetDangoView(dictionary);
	}

	private void OnPluginInfoUpdate(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AbyssPluginItemInfoUpdateNotify notify = (AbyssPluginItemInfoUpdateNotify)msg;
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)199, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return;
		}
		currentOpenAbyssActivityData.OnPluginInfoUpdate(notify);
		EventSystem.Instance.Emit(EEventName.OnAbyssPluginInfoUpdate);
	}

	private void OnPluginRemove(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AbyssPluginItemRemoveNotify notify = (AbyssPluginItemRemoveNotify)msg;
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)199, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return;
		}
		currentOpenAbyssActivityData.OnPluginRemove(notify);
		EventSystem.Instance.Emit(EEventName.OnAbyssPluginInfoUpdate);
	}

	private void OnPluginAdd(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AbyssPluginItemAddNotify val = (AbyssPluginItemAddNotify)msg;
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)199, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return;
		}
		currentOpenAbyssActivityData.OnPluginAdd(val);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (AbyssPluginItemInfo pluginItem in val.PluginItems)
		{
			dictionary[pluginItem.ItemId] = pluginItem.Count;
		}
		ItemHintController.Instance.AddAbyssItemList(dictionary);
		EventSystem.Instance.Emit(EEventName.OnAbyssPluginInfoUpdate);
	}

	private void OnRewardStateUpdate(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AbyssRewardsUpdateNotify notify = (AbyssRewardsUpdateNotify)msg;
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)199, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return;
		}
		currentOpenAbyssActivityData.OnUpdateRewardIdList(notify);
		EventSystem.Instance.Emit(EEventName.OnAbyssRewardStateUpdate);
		int id = currentOpenAbyssActivityData.Id;
		EventSystem.Instance.Emit(EEventName.RefreshAbyssRewardRedDot, id);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, id);
	}

	public void RequestGetAbyssRewardList(int[] rewardIdList)
	{
		AbyssRewardRequest val = AbyssRewardRequest.Create();
		val.Ids.AddRange((IEnumerable<int>)rewardIdList);
		Net.Instance.Call((ERequestMessageId)27914, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			AbyssRewardResponse val2 = (AbyssRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 26593);
			}
		}), 0);
	}

	public void RequestAbyssDangoLevelUp(int dangoId, int level)
	{
		AbyssLittleRoleLevelUpRequest val = AbyssLittleRoleLevelUpRequest.Create();
		val.Id = dangoId;
		val.Level = level;
		Net.Instance.Call((ERequestMessageId)21041, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			AbyssLittleRoleLevelUpResponse val2 = (AbyssLittleRoleLevelUpResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 22337);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnAbyssDangoLevelUp, dangoId, level);
			}
		}), 0);
	}

	public void RequestPutPluginOnDango(int dangoId, int[] equipIds, DangoAbyssDefine.EAbyssItemTipsState state)
	{
		AbyssPluginPutRequest val = AbyssPluginPutRequest.Create();
		val.LittleRoleId = dangoId;
		val.EquipItems.AddRange((IEnumerable<int>)equipIds);
		Net.Instance.Call((ERequestMessageId)27978, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			AbyssPluginPutResponse val2 = (AbyssPluginPutResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 23547);
			}
			else
			{
				ShowEquipTipsByState(state);
			}
		}), 0);
	}

	public void RequestPluginRecovery(List<int> incIdList)
	{
		AbyssPluginSynthesisRequest val = AbyssPluginSynthesisRequest.Create();
		val.PluginItemIncrId.AddRange((IEnumerable<int>)incIdList);
		Net.Instance.Call((ERequestMessageId)15330, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			AbyssPluginSynthesisResponse val2 = (AbyssPluginSynthesisResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20432);
			}
			else
			{
				RepeatedField<AddCountItemInfo> outputItems = val2.OutputItems;
				EventSystem.Instance.Emit(EEventName.OnAbyssPluginRecovery, (IReadOnlyList<AddCountItemInfo>)outputItems);
			}
		}), 0);
	}

	public AbyssChallengeData[] GetAbyssChallengeByActivityId(int activityId)
	{
		if (!(ActivityModel.Instance.GetActivityById(activityId) is DangoAbyssActivityData dangoAbyssActivityData))
		{
			return new AbyssChallengeData[0];
		}
		return dangoAbyssActivityData.GetAbyssChallengeDataList();
	}

	public AbyssChallengeData[] GetAbyssChallengeRankListByActivityId(int activityId)
	{
		if (!(ActivityModel.Instance.GetActivityById(activityId) is DangoAbyssActivityData dangoAbyssActivityData))
		{
			return new AbyssChallengeData[0];
		}
		return dangoAbyssActivityData.GetAbyssChallengeRankList();
	}

	public void ShowEquipTipsByState(DangoAbyssDefine.EAbyssItemTipsState state)
	{
		switch (state)
		{
		case DangoAbyssDefine.EAbyssItemTipsState.DiffDango:
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_DangoEquipSuccessSwitch_Text");
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.TakeOff:
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_DangoEquipSuccessTakeOff_Text");
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.Switch:
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_DangoEquipSuccessSwitch_Text");
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.Move:
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_DangoEquipSuccessPutOn_Text");
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.Replace:
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_DangoEquipSuccessSwitch_Text");
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.PutOn:
			ScrollingTipsController.Instance.ShowTipsByTextId("Text_DangoEquipSuccessPutOn_Text");
			break;
		}
	}

	public static DangoAbyssActivityController GetOrCreateInstance()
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
		_Instance = new DangoAbyssActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DangoAbyssActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
