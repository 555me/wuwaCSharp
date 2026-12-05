using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Google.Protobuf;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;

public class ActivityDirectTrainController : ActivityControllerBase
{
	private static ActivityDirectTrainController? _Instance;

	private Dictionary<EDirectTrainStartCondition, bool> DirectTrainStartConditionMap => ActivityDirectTrainHelper.DirectTrainStartConditionMap;

	public static ActivityDirectTrainController Instance => _Instance;

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		throw new NotImplementedException();
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, OnActivityUpdate);
		EventSystem.Instance.Add<int, IReadOnlyList<int>>(EEventName.OnReceiveActivityData, OnReceiveActivityData);
		Net.Instance.Register((ENotifyMessageId)29505, (Action<IMessage, CallbackStatus>)OnThroughTrainForceRemindNotify);
		Net.Instance.Register((ENotifyMessageId)24510, (Action<IMessage, CallbackStatus>)OnDirectTrainPreOpenCloseNotify);
		Net.Instance.Register((ENotifyMessageId)28851, (Action<IMessage, CallbackStatus>)OnDirectTrainInfoNotify);
		Net.Instance.Register((ENotifyMessageId)16954, (Action<IMessage, CallbackStatus>)OnDirectTrainInfoUpdateNotify);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, OnActivityUpdate);
		EventSystem.Instance.Remove<int, IReadOnlyList<int>>(EEventName.OnReceiveActivityData, OnReceiveActivityData);
		Net.Instance.UnRegister((ENotifyMessageId)29505);
		Net.Instance.UnRegister((ENotifyMessageId)24510);
		Net.Instance.UnRegister((ENotifyMessageId)28851);
		Net.Instance.UnRegister((ENotifyMessageId)16954);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new ActivityDirectTrainData();
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivityDirectTrainSubView();
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return ActivityDirectTrainModel.Instance.GetPrefabResource(data.Id);
	}

	private void OnReceiveActivityData(int type, IReadOnlyList<int> activityIds)
	{
		if (type != 30)
		{
			return;
		}
		foreach (int activityId in activityIds)
		{
			DirectTrainModel.Instance.RefreshSubActivityCache(activityId);
		}
		EventSystem.Instance.Emit(EEventName.ActivityDirectTrainRedDotUpdate, 0);
	}

	private void OnWorldDone()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = null;
		if (FunctionModel.Instance.IsOpen(10053))
		{
			CheckIsStart();
		}
		else if (!UiManager.Instance.IsViewOpen(EUiViewName.DirectTrainProView) && !UiManager.Instance.IsViewOpen(EUiViewName.DirectTrainDetailView))
		{
			val = ActivityDirectTrainHelper.TryOpenPro();
		}
		if (val.HasValue)
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(val.Value, (Action)LoadInitDataIfNeed));
		}
		else
		{
			LoadInitDataIfNeed();
		}
	}

	private void LoadInitDataIfNeed()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!ActivityDirectTrainModel.Instance.HasInitData())
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<DirectTrainInfoResponse>(ActivityDirectTrainHelper.RequestDirectTrainInfoBeforeActivityOpen(), (Action<DirectTrainInfoResponse>)((DirectTrainInfoResponse result) =>
			{
				ActivityDirectTrainModel.Instance.LoadDataFromInfoProto(result);
			})));
		}
	}

	private void OnActivityUpdate(int activityId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		if (!FunctionModel.Instance.IsOpen(10053))
		{
			return;
		}
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(activityId);
		if (activityById != null && (int)activityById.Type == 30 && activityById.Id == activityId)
		{
			bool flag = activityById.IsUnLock();
			DirectTrainStartConditionMap[EDirectTrainStartCondition.ActivityOpen] = flag;
			if (flag)
			{
				CheckIsStart(isInstantly: true);
			}
		}
	}

	private void OnThroughTrainForceRemindNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ThroughTrainForceRemindNotify val = (ThroughTrainForceRemindNotify)msg;
		ActivityDirectTrainModel.Instance.SetServerRemindActivityId(val.ActivityId);
	}

	private void OnDirectTrainPreOpenCloseNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = (DirectTrainPreOpenCloseNotify)msg;
		SplashScreenController.Instance.FinishCurTask(ESplashScreenSourceModuleType.DirectTrainPro);
		if (UiManager.Instance.IsViewOpen(EUiViewName.DirectTrainProView))
		{
			UiManager.Instance.CloseView(EUiViewName.DirectTrainProView);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.DirectTrainDetailView))
		{
			UiManager.Instance.CloseView(EUiViewName.DirectTrainDetailView);
		}
		ActivityDirectTrainHelper.IsProOpen = false;
		ActivityDirectTrainHelper.EmitEventsForOther(active: false);
	}

	private void OnDirectTrainInfoUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		DirectTrainInfoUpdateNotify proto = (DirectTrainInfoUpdateNotify)msg;
		ActivityDirectTrainModel.Instance.UpdateDataFromNotify(proto);
	}

	private void OnDirectTrainInfoNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		DirectTrainInfoNotify val = (DirectTrainInfoNotify)msg;
		if (val.Activity != null && val.Activity.Id != 0)
		{
			ActivityDirectTrainHelper.IsProOpen = true;
			ActivityDirectTrainHelper.EmitEventsForOther(active: true);
			if (!LocalStorage.GetPlayer(ELocalStoragePlayerKey.IsDirectTrainProOpened, defaultValue: false) && GameModeModel.Instance.WorldDoneAndLoadingClosed)
			{
				UniTaskExtensions.Forget(ActivityDirectTrainHelper.TryOpenPro());
			}
		}
	}

	private void CheckIsStart(bool isInstantly = false)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (PublicUtil.Instance.GetIsSilentLogin())
		{
			return;
		}
		int severRemindId = ActivityDirectTrainModel.Instance.GetDirectTrainServerRemindId();
		if (severRemindId != 0)
		{
			Nullable directTrainActivityConfById = ActivityDirectTrainConfig.Instance.GetDirectTrainActivityConfById(severRemindId);
			if (directTrainActivityConfById.HasValue)
			{
				DirectTrainActivity value = directTrainActivityConfById.Value;
				if (value.IsForceRemind)
				{
					DirectTrainStartConditionMap[EDirectTrainStartCondition.ServerConditionDone] = true;
				}
			}
		}
		bool flag = true;
		foreach (EDirectTrainStartCondition value3 in Enum.GetValues(typeof(EDirectTrainStartCondition)))
		{
			if (!(DirectTrainStartConditionMap.TryGetValue(value3, out var value2) & value2))
			{
				flag = false;
				value3.ToString();
				break;
			}
		}
		if (!flag || ActivityDirectTrainModel.Instance.AlreadyStartView || severRemindId == 0)
		{
			return;
		}
		SplashScreenTask splashScreenTask = new SplashScreenTask(ESplashScreenSourceModuleType.DirectTrain, ESplashScreenType.Config, () =>
		{
			DirectTrainSubActivityViewModel directTrainSubActivityViewModel = DirectTrainModel.Instance.BuildSubActivityViewModel(severRemindId);
			if (directTrainSubActivityViewModel == null)
			{
				SplashScreenController.Instance.FinishCurTask(ESplashScreenSourceModuleType.DirectTrain);
			}
			else
			{
				UiManager.Instance.OpenView(EUiViewName.DirectTrainDetailView, directTrainSubActivityViewModel);
			}
		});
		SplashScreenController.Instance.PushSplashScreenTask(splashScreenTask, isInstantly);
	}

	public static ActivityDirectTrainController GetOrCreateInstance()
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
		_Instance = new ActivityDirectTrainController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityDirectTrainController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
