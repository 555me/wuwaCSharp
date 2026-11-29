using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using Google.Protobuf.Collections;

[Controller(0)]
public class InfluenceReputationController : UiControllerBase
{
	private static InfluenceReputationController? _Instance;

	public static InfluenceReputationController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)RequestInfluenceInfo);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)RequestInfluenceInfo);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25653, (Action<IMessage, CallbackStatus>)NotifyInfluenceInfoUpdate);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25653);
	}

	private void NotifyInfluenceInfoUpdate(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RepeatedField<OneInfluenceInfo> influenceInfos = ((InfluenceInfoUpdateNotify)msg).InfluenceInfos;
		InfluenceReputationModel.Instance.SetInfluenceInfoList((IReadOnlyList<OneInfluenceInfo>)influenceInfos);
	}

	public void RequestInfluenceInfo()
	{
		InfluenceInfoRequest val = InfluenceInfoRequest.Create();
		Net.Instance.Call((ERequestMessageId)16854, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			RepeatedField<OneInfluenceInfo> influenceInfos = ((InfluenceInfoResponse)msg).InfluenceInfos;
			InfluenceReputationModel.Instance.SetInfluenceInfoList((IReadOnlyList<OneInfluenceInfo>)influenceInfos);
		}), 0);
	}

	public void RequestInfluenceReward(int influenceId)
	{
		InfluenceRewardRequest val = InfluenceRewardRequest.Create();
		val.InfluenceId = influenceId;
		Net.Instance.Call((ERequestMessageId)19479, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			InfluenceRewardResponse val2 = (InfluenceRewardResponse)msg;
			if ((int)val2.Code != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 29553);
			}
			else if (InfluenceReputationModel.Instance.UpdateInfluenceRewardIndex(val2.InfluenceId, val2.RewardIndex))
			{
				ShowReward((IDictionary<int, int>)val2.RewardItems);
				EventSystem.Instance.Emit(EEventName.ReceiveReputationReward);
			}
		}), 0);
	}

	private void ShowReward(IDictionary<int, int> itemList)
	{
		List<RewardItemData> list = new List<RewardItemData>();
		foreach (KeyValuePair<int, int> item2 in itemList)
		{
			int key = item2.Key;
			int value = item2.Value;
			RewardItemData item = new RewardItemData(key, value);
			list.Add(item);
		}
		ItemRewardController.Instance.OpenCommonRewardView(1009, list);
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.InfluenceReputationView, CanOpenView, "InfluenceReputationController.CanOpenView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.InfluenceReputationView, CanOpenView);
	}

	private bool CanOpenView(EUiViewName viewName, object param)
	{
		return FunctionModel.Instance.IsOpen(10029);
	}

	public static InfluenceReputationController GetOrCreateInstance()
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
		_Instance = new InfluenceReputationController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InfluenceReputationController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
