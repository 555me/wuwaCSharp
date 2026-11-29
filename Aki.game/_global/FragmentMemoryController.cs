using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class FragmentMemoryController : ControllerBase
{
	public const int INFO_FRAGMENTMEMORYITEM = 70140004;

	private static FragmentMemoryController? _Instance;

	public static FragmentMemoryController Instance => _Instance;

	protected override bool OnInit()
	{
		OnAddEvents();
		OnRegisterNetEvent();
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		OnUnRegisterNetEvent();
		return true;
	}

	protected void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Add(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Add(EEventName.OnSpecialItemUse, (Delegate)new Action<int, int>(OnItemUse));
		EventSystem.Instance.Add<UiViewBase>(EEventName.CreateViewInstance, OnCreateViewInstance);
		EventSystem.Instance.Add(EEventName.OnWorldMapClose, (Action)OnWorldMapClose);
	}

	protected void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnSpecialItemUse, (Delegate)new Action<int, int>(OnItemUse));
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Remove(EEventName.ActiveBattleView, (Action)OnActiveBattleView);
		EventSystem.Instance.Remove(EEventName.CreateViewInstance, (Delegate)new Action<UiViewBase>(OnCreateViewInstance));
		EventSystem.Instance.Remove(EEventName.OnWorldMapClose, (Action)OnWorldMapClose);
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)22112, (Action<IMessage, CallbackStatus>)OnPhotoMemoryUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)26815, (Action<IMessage, CallbackStatus>)OnPhotoMemoryCollectNotify);
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)22112);
		Net.Instance.UnRegister((ENotifyMessageId)26815);
	}

	private void OnLoadingNetDataDone()
	{
		RequestPhotoMemory();
	}

	private void OnWorldMapClose()
	{
		FragmentMemoryModel.Instance.TryRemoveUntrackedCurrentTrackEntity();
	}

	private void OnPhotoMemoryUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhotoMemoryUpdateNotify notify = (PhotoMemoryUpdateNotify)msg;
		List<int> collectedIds = FragmentMemoryModel.Instance.GetCollectedIds();
		FragmentMemoryModel.Instance.OnPhotoMemoryUpdate(notify);
		List<int> collectedIds2 = FragmentMemoryModel.Instance.GetCollectedIds();
		List<int> list = new List<int>();
		foreach (int item in collectedIds2)
		{
			if (!collectedIds.Contains(item))
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			FragmentMemoryModel.Instance.CurrentUnlockCollectId = list[0];
		}
		DoShowNewItemView();
		foreach (ActivityBaseData value in ActivityModel.Instance.GetAllActivityMap().Values)
		{
			if (value is FragmentMemoryActivityData)
			{
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, value.Id);
			}
		}
	}

	private void OnActiveBattleView()
	{
		DoShowNewItemView();
	}

	private void DoShowNewItemView()
	{
		if (FragmentMemoryModel.Instance.CurrentUnlockCollectId != 0 && !UiManager.Instance.IsViewShow(EUiViewName.ObtainFragmentView) && UiManager.Instance.IsViewShow(EUiViewName.BattleView))
		{
			if (FragmentMemoryModel.Instance.CurrentUnlockCollectId == FragmentMemoryModel.Instance.CurrentTrackFragmentId)
			{
				FragmentMemoryModel.Instance.TryRemoveCurrentTrackEntity();
			}
			UiManager.Instance.OpenView(EUiViewName.ObtainFragmentView, FragmentMemoryModel.Instance.CurrentUnlockCollectId);
		}
	}

	private void OnPhotoMemoryCollectNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		PhotoMemoryCollectNotify notify = (PhotoMemoryCollectNotify)msg;
		FragmentMemoryModel.Instance.OnPhotoMemoryCollectUpdate(notify);
		FragmentMemoryModel.Instance.TryRemoveCurrentTrackEntity();
	}

	public void RequestPhotoMemory()
	{
		Net.Instance.Call((ERequestMessageId)18699, (IMessage)(object)PhotoMemoryRequest.Create(), (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			PhotoMemoryResponse response = (PhotoMemoryResponse)msg;
			FragmentMemoryModel.Instance.OnPhotoMemoryResponse(response);
		}), 0);
	}

	public void RequestMemoryReward(int[] ids)
	{
		PhotoMemoryRewardRequest val = PhotoMemoryRewardRequest.Create();
		val.CollectIds.Clear();
		val.CollectIds.AddRange((IEnumerable<int>)ids);
		Net.Instance.Call((ERequestMessageId)22466, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			PhotoMemoryRewardResponse val2 = (PhotoMemoryRewardResponse)msg;
			if (val2 != null && (int)val2.Error != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Error, 24184);
			}
		}), 0);
	}

	private void OnItemUse(int configId, int useCount)
	{
		if (configId == 70140004)
		{
			OpenFragmentMemoryView();
		}
	}

	private void OnCreateViewInstance(UiViewBase view)
	{
		if (view.ViewInfo.Name == EUiViewName.CommonActivityView)
		{
			FragmentMemoryModel.Instance.ActivitySubViewTryPlayAnimation = "";
		}
	}

	public void OpenFragmentMemoryView()
	{
		UiManager.Instance.OpenView(EUiViewName.MemoryDetailView);
	}

	public static FragmentMemoryController GetOrCreateInstance()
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
		_Instance = new FragmentMemoryController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FragmentMemoryController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
