using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Guide.StepInfo;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.LevelConditions;
using CSharpScript.Game.Ui;

public abstract class GuideBaseView : UiViewBase
{
	private HashSet<EUiViewName> guideConflictView = BuildGuideConflictView();

	public bool IgnoreState;

	protected bool IsFinished;

	protected GuideStepInfo? GuideStepInfo;

	protected readonly Dictionary<string, float> CombineInputMap = new Dictionary<string, float>();

	protected float RemainDuration;

	private float RemainMinShowDuration;

	private bool IsConditionRegistered;

	private bool TickConditionDirtyFlag;

	private bool IsLimitDistribute;

	private ConditionPassCallback? SuccessConditionCallback;

	private ConditionPassCallback? FailureConditionCallback;

	protected TimerHandle? TimeTicker;

	private TInputHandle<float>? InputCallback;

	public bool IsFinish => IsFinished;

	public float TotalDuration
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (GuideStepInfo == null)
			{
				return 0f;
			}
			GuideStep config = GuideStepInfo.Config;
			return config.Duration;
		}
	}

	private static HashSet<EUiViewName> BuildGuideConflictView()
	{
		HashSet<EUiViewName> hashSet = new HashSet<EUiViewName>
		{
			EUiViewName.MonthCardRewardView,
			EUiViewName.QuestRewardView,
			EUiViewName.ExploreRewardView,
			EUiViewName.CommonRewardView,
			EUiViewName.ItemTipsView,
			EUiViewName.ExploreDetailView,
			EUiViewName.TowerUnlockView,
			EUiViewName.TowerOverLockUnlockView,
			EUiViewName.PowerView,
			EUiViewName.ActivityRewardPopUpView,
			EUiViewName.RoleGenderChangeView,
			EUiViewName.ConfirmBoxView,
			EUiViewName.CdKeyInputView,
			EUiViewName.CompositeRewardView,
			EUiViewName.LogUploadView,
			EUiViewName.RacingBetsSuccessTip,
			EUiViewName.RacingBetsFailTip,
			EUiViewName.DangoAbyssInfoView,
			EUiViewName.PhantomArenaStartView,
			EUiViewName.TutorialPopView,
			EUiViewName.ResolutionListView
		};
		EUiViewName[] loadingViewList = LoadingDefine.loadingViewList;
		foreach (EUiViewName item in loadingViewList)
		{
			hashSet.Add(item);
		}
		return hashSet;
	}

	public GuideBaseView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	private void CheckCondition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideStep config = GuideStepInfo.Config;
		if (SuccessConditionCallback == null)
		{
			int successCondition = config.SuccessCondition;
			if (successCondition > 0 && LevelGeneralController.Instance.CheckCondition(successCondition.ToString(), null, false))
			{
				OnFinishConditionOk();
			}
		}
		if (FailureConditionCallback == null)
		{
			int failureCondition = config.FailureCondition;
			if (failureCondition > 0 && LevelGeneralController.Instance.CheckCondition(failureCondition.ToString(), null, false))
			{
				OnFinishConditionFail();
			}
		}
	}

	protected bool CheckTickCondition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideStep config = GuideStepInfo.Config;
		int tickCondition = config.TickCondition;
		if (tickCondition == 0)
		{
			return true;
		}
		TickConditionDirtyFlag = true;
		return LevelGeneralController.Instance.CheckCondition(tickCondition.ToString(), null, true, GetViewId());
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<bool>(EEventName.OnUiScreenRootVisibleChange, OnVisibleChanged);
		OnGuideBaseViewAddEvent();
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnUiScreenRootVisibleChange, (Delegate)new Action<bool>(OnVisibleChanged));
		OnGuideBaseViewRemoveEvent();
	}

	private void OnVisibleChanged(bool isShow)
	{
		if (GetActive())
		{
			if (isShow)
			{
				OnAfterShow();
			}
			else
			{
				OnAfterHide();
			}
		}
	}

	protected bool HasConflictView()
	{
		foreach (EUiViewName item in guideConflictView)
		{
			if (UiManager.Instance.IsViewShow(item))
			{
				return true;
			}
		}
		return false;
	}

	public void DoCloseByFinished()
	{
		if (!IsFinished)
		{
			IsFinished = true;
			OnGuideViewCloseWhenFinish();
			DoCloseWithMinShowDuration();
		}
	}

	private void DoCloseWithMinShowDuration()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		float remainMinShowDuration = RemainMinShowDuration;
		if (remainMinShowDuration < 20f)
		{
			DoClose();
			return;
		}
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			DoClose();
		}), Math.Min(remainMinShowDuration, 180000f), (Stat)null, (string)null, true, 1f);
	}

	private void DoClose()
	{
		if (TimeTicker != null)
		{
			TimeTicker.Remove();
			TimeTicker = null;
		}
		CloseMe();
	}

	protected void BindInput(List<string> rawInputEnums, List<string> inputEnums, TInputHandle<float> callback)
	{
		if (rawInputEnums.Count != inputEnums.Count || (Delegate?)InputCallback == (Delegate?)callback)
		{
			return;
		}
		InputCallback = callback;
		for (int i = 0; i < inputEnums.Count; i++)
		{
			string text = rawInputEnums[i];
			if (actionMappings.HasField(text))
			{
				InputDistributeController.Instance.BindAction(inputEnums[i], OnActionCall);
				CombineInputMap[inputEnums[i]] = 1f;
				continue;
			}
			if (axisMappings.HasField(text))
			{
				InputDistributeController.Instance.BindAxis(inputEnums[i], OnAxisCall);
				CombineInputMap[inputEnums[i]] = 0f;
				continue;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("this.GuideStepInfo!.Id", GuideStepInfo.Id);
			buffer[1] = ("错误的操作映射", text);
			instance.Error((ELogModule)52, (ELogAuthor)16, "引导步骤  填的操作映射未定义", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void OnActionCall(string name, InputDistributeDefine.EActionType value, InputIdentification inputIdentification)
	{
		InputCallback?.Invoke(name, (float)value, inputIdentification);
	}

	private void OnAxisCall(string name, float value, InputIdentification inputIdentification)
	{
		InputCallback?.Invoke(name, value, inputIdentification);
	}

	protected bool IsAllCombineInputPass()
	{
		bool flag = true;
		foreach (KeyValuePair<string, float> item in CombineInputMap)
		{
			string key = item.Key;
			float value = item.Value;
			if (actionMappings.HasField(key))
			{
				flag = flag && value != 1f;
			}
			else if (axisMappings.HasField(key))
			{
				flag = flag && value > 0f;
			}
		}
		return flag;
	}

	protected void UnbindInput(string[] rawInputEnums, string[] inputEnums)
	{
		if (rawInputEnums.Length != inputEnums.Length || InputCallback == null)
		{
			return;
		}
		for (int i = 0; i < inputEnums.Length; i++)
		{
			string text = rawInputEnums[i];
			if (actionMappings.HasField(text))
			{
				InputDistributeController.Instance.UnBindAction(inputEnums[i], OnActionCall);
			}
			else if (axisMappings.HasField(text))
			{
				InputDistributeController.Instance.UnBindAxis(inputEnums[i], OnAxisCall);
			}
			else
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("this.GuideStepInfo!.Id", GuideStepInfo.Id);
				buffer[1] = ("错误的操作映射", text);
				instance.Error((ELogModule)52, (ELogAuthor)16, "引导步骤  填的操作映射未定义", (ReadOnlySpan<(string, object)>)buffer);
			}
			CombineInputMap.Remove(inputEnums[i]);
		}
		InputCallback = null;
	}

	protected void OnFinishConditionOk(object[]? paramList = null)
	{
		if (OnCheckBaseViewFinishConditionOk())
		{
			DoCloseByFinished();
		}
	}

	protected void OnFinishConditionFail(object[]? paramList = null)
	{
		if (OnCheckBaseViewFinishConditionFail())
		{
			DoCloseWithMinShowDuration();
		}
	}

	protected override void OnBeforeCreate()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		IsConditionRegistered = false;
		GuideStepInfo = OpenParam as GuideStepInfo;
		RemainDuration = TotalDuration;
		GuideStep config = GuideStepInfo.Config;
		RemainMinShowDuration = config.MinDuration;
		GuideStepInfo.AssignGuideView(this);
		RegisterFinishCondition();
		OnBeforeGuideBaseViewCreate();
	}

	protected override void OnStart()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		OnGuideBaseViewStart();
		TimeTicker = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTick, 20f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnAfterShow()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		IsLimitDistribute = GuideStepInfo.SetLimitInputDistribute();
		GuideStep config = GuideStepInfo.Config;
		if (config.IsDangerous)
		{
			LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_Danger_Tip", RootItem, null, (EResourceLoadPriority)100);
		}
		float timeScale = config.TimeScale;
		if (timeScale < 1f && !GameModeModel.Instance.IsMulti)
		{
			InputDistributeController.Instance.RefreshInputTag();
			UiTimeDilation.Instance.SetTimeDilationHighLevel(timeScale, "GuideBase");
		}
		RegisterFinishCondition();
		OnGuideViewAfterShow();
	}

	protected override void OnAfterHide()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (IsLimitDistribute)
		{
			InputDistributeModel.Instance.ClearLimitInputDistributeActions();
			IsLimitDistribute = false;
		}
		GuideStep config = GuideStepInfo.Config;
		if (config.TimeScale < 1f && !GameModeModel.Instance.IsMulti)
		{
			UiTimeDilation.Instance.ResetTimeDilationHighLevel("GuideBase");
		}
		UnRegisterFinishCondition();
		InputDistributeController.Instance.RefreshInputTag();
		OnGuideBaseViewAfterHide();
	}

	private void RegisterFinishCondition()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (IsConditionRegistered)
		{
			return;
		}
		IsConditionRegistered = true;
		GuideStep config = GuideStepInfo.Config;
		if (config.SuccessCondition != 0)
		{
			ConditionPassCallback conditionPassCallback = new ConditionPassCallback(OnFinishConditionOk);
			if (LevelConditionRegistry.Instance.RegisterConditionGroup(config.SuccessCondition, conditionPassCallback))
			{
				SuccessConditionCallback = conditionPassCallback;
			}
		}
		if (config.FailureCondition != 0)
		{
			ConditionPassCallback conditionPassCallback2 = new ConditionPassCallback(OnFinishConditionFail);
			if (LevelConditionRegistry.Instance.RegisterConditionGroup(config.FailureCondition, conditionPassCallback2))
			{
				FailureConditionCallback = conditionPassCallback2;
			}
		}
	}

	private void UnRegisterFinishCondition()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (IsConditionRegistered)
		{
			IsConditionRegistered = false;
			GuideStep config = GuideStepInfo.Config;
			_ = config.SuccessCondition;
			if (SuccessConditionCallback != null)
			{
				LevelConditionRegistry.Instance.UnRegisterConditionGroup(config.SuccessCondition, SuccessConditionCallback);
				SuccessConditionCallback = null;
			}
			_ = config.FailureCondition;
			if (FailureConditionCallback != null)
			{
				LevelConditionRegistry.Instance.UnRegisterConditionGroup(config.FailureCondition, FailureConditionCallback);
				FailureConditionCallback = null;
			}
		}
	}

	protected override void OnBeforeDestroy()
	{
		TickConditionDirtyFlag = false;
		if (TimeTicker != null)
		{
			TimeTicker.Remove();
			TimeTicker = null;
		}
		GuideStepInfo guideStepInfo = GuideStepInfo;
		OnGuideBaseViewDestroy();
		if (!IgnoreState)
		{
			if (IsFinished)
			{
				guideStepInfo.SwitchState(EGuideStepState.Finish);
			}
			else
			{
				guideStepInfo.SwitchState(EGuideStepState.Break);
			}
		}
	}

	public void OnTick(float delta)
	{
		if (LoadingModel.Instance.IsLoadingView)
		{
			return;
		}
		OnGuideBaseViewTick(delta);
		float remainDuration = RemainDuration;
		if (remainDuration > 0f)
		{
			float num = delta;
			GuideStepInfo? guideStepInfo = GuideStepInfo;
			if (guideStepInfo != null && guideStepInfo.ViewData?.IsAttachToBattleView == true && !IsShow && !TickConditionDirtyFlag)
			{
				num = 0f;
			}
			remainDuration -= num;
			if (remainDuration <= 0f)
			{
				CloseWhileDurationEnd();
			}
			RemainDuration = remainDuration;
			OnDurationChange(remainDuration);
		}
		if (IsShow)
		{
			RemainMinShowDuration -= delta;
			CheckCondition();
		}
	}

	private void CloseWhileDurationEnd()
	{
		DoClose();
	}

	protected virtual void OnBeforeGuideBaseViewCreate()
	{
	}

	protected virtual void OnGuideBaseViewStart()
	{
	}

	protected virtual void OnGuideBaseViewAfterHide()
	{
	}

	protected virtual void OnGuideViewAfterShow()
	{
	}

	protected virtual void OnGuideBaseViewDestroy()
	{
	}

	protected virtual void OnGuideBaseViewAddEvent()
	{
	}

	protected virtual void OnGuideBaseViewRemoveEvent()
	{
	}

	protected virtual void OnGuideBaseViewTick(float delta)
	{
	}

	protected virtual void OnDurationChange(float remainDuration)
	{
	}

	protected virtual void OnGuideViewCloseWhenFinish()
	{
	}

	protected virtual bool OnCheckBaseViewFinishConditionOk()
	{
		return true;
	}

	protected virtual bool OnCheckBaseViewFinishConditionFail()
	{
		return true;
	}
}
