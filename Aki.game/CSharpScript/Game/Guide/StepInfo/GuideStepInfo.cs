using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Guide.GroupInfo;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Guide.StepInfo;

public class GuideStepInfo
{
	public readonly int Id;

	public readonly GuideGroupInfo? OwnerGroup;

	public readonly int OwnerGroupPriority;

	public readonly StateMachine<GuideStepInfo, EGuideStepState>? StateMachine;

	public readonly GuideStepViewData? ViewData;

	public GuideBaseView? GuideView;

	public UiBehaviorBaseProxy? GuideFocusBehaviorProxy;

	private UiBehaviorGuideFocus? GuideFocusBehavior;

	private Nullable ConfigInner;

	private TimerHandle? LockInputTimer;

	public bool IsExitingFromExecuting;

	public GuideStep Config
	{
		get
		{
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			if (!ConfigInner.HasValue)
			{
				ConfigInner = GuideConfig.Instance.GetStep(Id).Value;
			}
			return ConfigInner.Value;
		}
	}

	public GuideStepInfo(int stepId, GuideGroupInfo owner)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		Id = stepId;
		OwnerGroup = owner;
		Nullable val = GuideConfig.Instance.GetGroup(owner.Id);
		int ownerGroupPriority;
		if (!val.HasValue)
		{
			ownerGroupPriority = 0;
		}
		else
		{
			GuideGroup valueOrDefault = val.GetValueOrDefault();
			ownerGroupPriority = valueOrDefault.Priority;
		}
		OwnerGroupPriority = ownerGroupPriority;
		ViewData = new GuideStepViewData(this);
		StateMachine = new StateMachine<GuideStepInfo, EGuideStepState>(this, (Action<EGuideStepState, EGuideStepState>)null);
		StateMachine.AddState<InitState>(EGuideStepState.Init, (IEntityArgs)null);
		StateMachine.AddState<ExecutingState>(EGuideStepState.Executing, (IEntityArgs)null);
		StateMachine.AddState<PendingState>(EGuideStepState.Pending, (IEntityArgs)null);
		StateMachine.AddState<BreakState>(EGuideStepState.Break, (IEntityArgs)null);
		StateMachine.AddState<FinishState>(EGuideStepState.Finish, (IEntityArgs)null);
		StateMachine.AddState<EndState>(EGuideStepState.End, (IEntityArgs)null);
		StateMachine.Start(EGuideStepState.Init);
	}

	public void TryEnterExecuting()
	{
		if (CanEnterExecuting())
		{
			SwitchState(EGuideStepState.Executing);
		}
		else
		{
			SwitchState(EGuideStepState.Pending);
		}
	}

	public void AssignGuideView(GuideBaseView? view)
	{
		if (view != null)
		{
			_ = view.ViewInfo.Name;
			int viewId = view.GetViewId();
			if (StateMachine.CurrentState != EGuideStepState.Executing)
			{
				UiManager.Instance.CloseViewById(viewId);
			}
			else
			{
				GuideView = view;
			}
		}
	}

	public void SwitchState(EGuideStepState toState)
	{
		if (StateMachine.CurrentState != EGuideStepState.End || toState == EGuideStepState.Init)
		{
			StateMachine.Switch(toState);
		}
	}

	private bool CheckEnterExecutingConditions()
	{
		if (!UiLayer.Instance.IsUiActive())
		{
			return false;
		}
		if (GuideModel.Instance.ShouldBlockGuideBecauseUiNotRender)
		{
			return false;
		}
		if (UiManager.Instance.IsViewShow(EUiViewName.PhantomExploreView))
		{
			return false;
		}
		return true;
	}

	private bool IsNeedNormalMask()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		GuideStep config = Config;
		if (config.ContentType == 4)
		{
			Nullable guideFocus = GuideConfig.Instance.GetGuideFocus(Id);
			if (guideFocus.HasValue)
			{
				GuideFocusNew value = guideFocus.Value;
				if (value.UseMask)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool CheckTargetViewOpen()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = GuideConfig.Instance.GetGuideFocus(Id).Value;
		string viewName = value.ViewName;
		string dynamicTabName = value.DynamicTabName;
		if (GuideTestUtil.CheckIsTestStep(Id))
		{
			viewName = GuideTestUtil.GuideTestParams.ViewName;
		}
		if (string.IsNullOrEmpty(viewName))
		{
			Log.Instance.Warn((ELogModule)50, (ELogAuthor)16, "聚焦引导步骤未配置界面名称", new ReadOnlySpan<(string, object)>(("步骤Id", (object)value.GuideId)));
			return false;
		}
		UiViewInfo uiViewInfo = UiConfig.Instance.TryGetViewInfo((EUiViewName)viewName);
		if (uiViewInfo == null)
		{
			return false;
		}
		UiViewBase uiViewBase = null;
		if (uiViewInfo.Type == ELayerType.Float)
		{
			uiViewBase = UiModel.Instance.GetFloatView((EUiViewName)viewName);
			if (uiViewBase != null)
			{
			}
		}
		else
		{
			uiViewBase = UiModel.Instance.GetTopView(uiViewInfo.Type);
		}
		if (uiViewBase == null)
		{
			return false;
		}
		if (uiViewBase.ViewInfo.Name != viewName)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("当前打开界面", uiViewBase.ViewInfo.Name);
			buffer[1] = ("聚焦引导目标界面", viewName);
			buffer[2] = ("步骤Id", value.GuideId);
			instance.Warn((ELogModule)50, (ELogAuthor)16, "当前打开的界面与聚焦步骤的目标界面不一致", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!string.IsNullOrEmpty(dynamicTabName))
		{
			EventSystem.Instance.Emit<GuideStepInfo, GuideFocusNew>(EEventName.GuideFocusNeedUiTabView, this, value);
		}
		else
		{
			ViewData.SetAttachedView(uiViewBase);
		}
		return true;
	}

	private bool CheckCanTriggerTimeDilationGuide()
	{
		if (UiTimeDilation.Instance.IsUiTimeDilated)
		{
			return true;
		}
		if (UiModel.Instance.GetTopView(ELayerType.Pop) != null)
		{
			return false;
		}
		return UiModel.Instance.GetTopView(ELayerType.Normal)?.ViewInfo?.Name == EUiViewName.BattleView;
	}

	private void StartLockInput()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		if (LockInputTimer != null)
		{
			return;
		}
		GuideModel.Instance.AddGuideLockInput();
		LockInputTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float id) =>
		{
			Log.Instance.Error((ELogModule)50, (ELogAuthor)54, "[Guide][引导触发后5秒没打开对应界面,触发保底]", new ReadOnlySpan<(string, object)>(("步骤Id", (object)Id)));
			SwitchState(EGuideStepState.Break);
			if (GuideModel.Instance.IsGuideLockingInput)
			{
				GuideModel.Instance.RemoveGuideLockInput();
			}
		}), 4000f, (Stat)null, (string)null, true, 1f);
	}

	public void StopLockInput()
	{
		if (LockInputTimer != null)
		{
			GuideModel.Instance.RemoveGuideLockInput();
			TimerSystem.GameplayTimeInstance.Remove(LockInputTimer);
			LockInputTimer = null;
		}
	}

	public bool CanEnterExecuting()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckEnterExecutingConditions())
		{
			return false;
		}
		GuideStep config = Config;
		switch (config.ContentType)
		{
		case 4:
		{
			if (!CheckTargetViewOpen())
			{
				StopLockInput();
				return false;
			}
			if (IsNeedNormalMask())
			{
				StartLockInput();
			}
			UiPanelBase viewObj = ViewData.GetAttachedView();
			if (viewObj == null)
			{
				Log.Instance.Warn((ELogModule)50, (ELogAuthor)16, "聚焦引导  依附的页签界面不存在或未打开", new ReadOnlySpan<(string, object)>(("this.Id", (object)Id)));
				return false;
			}
			if (GuideFocusBehavior == null)
			{
				GuideFocusBehavior = new UiBehaviorGuideFocus(viewObj);
				GuideFocusBehavior.SetParam(this);
			}
			GuideFocusBehavior.SetOwner(viewObj);
			if (!GuideFocusBehavior.PrepareForOpenGuideFocus())
			{
				return false;
			}
			UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.GuideFocusView);
			if (viewByName != null && !viewByName.WaitToDestroy && !viewByName.IsDestroyOrDestroying)
			{
				GuideModel instance2 = GuideModel.Instance;
				config = Config;
				instance2.BreakTypeViewStep((EGuideViewType)config.ContentType);
				return false;
			}
			if (GuideFocusBehaviorProxy == null)
			{
				GuideFocusBehaviorProxy = new UiBehaviorBaseProxy(GuideFocusBehavior);
				UniTaskExtensions.ContinueWith<bool>(GuideFocusBehaviorProxy.CreateAsync(), (Action<bool>)((bool _) =>
				{
					//IL_0019: Unknown result type (might be due to invalid IL or missing references)
					if (GuideFocusBehaviorProxy != null)
					{
						UniTaskExtensions.Forget<bool>(GuideFocusBehaviorProxy.StartAsync());
						viewObj.AddUiBehaviorProxy(GuideFocusBehaviorProxy);
					}
				}));
			}
			StopLockInput();
			return true;
		}
		case 1:
		{
			bool flag = false;
			foreach (EUiViewName guideTipsAllowedView in GuideDefine.guideTipsAllowedViews)
			{
				if (UiManager.Instance.IsViewOpen(guideTipsAllowedView))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				Log.Instance.Warn((ELogModule)50, (ELogAuthor)65, "tip引导步骤触发时, 玩家没有位于允许触发的界面", new ReadOnlySpan<(string, object)>(("步骤Id", (object)Id)));
				return false;
			}
			if (UiManager.Instance.IsViewOpen(EUiViewName.GuideTipsView))
			{
				GuideModel instance = GuideModel.Instance;
				config = Config;
				instance.BreakTypeViewStep((EGuideViewType)config.ContentType);
				return false;
			}
			if (!CheckCanTriggerTimeDilationGuide())
			{
				config = Config;
				if (config.TimeScale < 1f)
				{
					Log.Instance.Warn((ELogModule)50, (ELogAuthor)65, "[Guide][有时停的【tip引导】触发时，有非战斗的页面打开，且ui未时停。引导不可触发]", new ReadOnlySpan<(string, object)>(("步骤Id", (object)Id)));
					return false;
				}
			}
			return true;
		}
		case 3:
			if (!CheckCanTriggerTimeDilationGuide())
			{
				config = Config;
				if (config.TimeScale < 1f)
				{
					Log.Instance.Warn((ELogModule)50, (ELogAuthor)65, "[Guide][有时停的【图文引导】触发时，有非战斗的页面打开，且ui未时停。引导不可触发]", new ReadOnlySpan<(string, object)>(("步骤Id", (object)Id)));
					return false;
				}
			}
			return true;
		default:
			return true;
		}
	}

	public void ClearGuideFocusBehavior()
	{
		GuideFocusBehavior?.CleanGuideStep();
		GuideFocusBehavior = null;
		GuideFocusBehaviorProxy = null;
	}

	public bool SetLimitInputDistribute()
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		GuideStep config = Config;
		switch (config.ContentType)
		{
		case 4:
		{
			GuideFocusNew value2 = GuideConfig.Instance.GetGuideFocus(Id).Value;
			foreach (string item in value2.LimitInputEnumsIter())
			{
				InputDistributeModel.Instance.AddToLimitInputDistributeActions(item);
			}
			if (!InputDistributeModel.Instance.HasActionLimitSet())
			{
				break;
			}
			if (!value2.UseClick && !value2.UseMask)
			{
				config = Config;
				if (!(config.TimeScale < 1f))
				{
					goto IL_00c9;
				}
			}
			InputDistributeModel.Instance.AddToLimitInputDistributeActions("UI左键点击");
			InputDistributeModel.Instance.AddToLimitInputDistributeActions("显示鼠标");
			goto IL_00c9;
		}
		case 1:
			{
				GuideTips value = GuideConfig.Instance.GetGuideTips(Id).Value;
				foreach (string item2 in value.LimitInputEnumsIter())
				{
					InputDistributeModel.Instance.AddToLimitInputDistributeActions(item2);
				}
				if (InputDistributeModel.Instance.HasActionLimitSet())
				{
					result = true;
				}
				break;
			}
			IL_00c9:
			result = true;
			break;
		}
		return result;
	}
}
