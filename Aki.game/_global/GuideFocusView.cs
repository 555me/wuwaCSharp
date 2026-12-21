using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Guide.StepInfo;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GuideFocusView : GuideBaseView
{
	private enum EGuideFocusView
	{
		FocusItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitFocusItem_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuideFocusView _003C_003E4__this;

		private UUIItem _003CuiItem_003E5__2;

		private UUIItem _003CuiItemForShow_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuideFocusView guideFocusView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CuiItem_003E5__2 = guideFocusView.GuideStepInfo.ViewData.GetAttachedUiItem();
					_003CuiItemForShow_003E5__3 = guideFocusView.GuideStepInfo.ViewData.GetAttachedUiItemForShow();
					UUIItem item = guideFocusView.GetItem(0);
					guideFocusView.FocusItem = new GuideFocusItem(_003CuiItem_003E5__2, _003CuiItemForShow_003E5__3, guideFocusView);
					UniTask val = guideFocusView.FocusItem.OnlyCreateByActorAsync(((UActorComponent)item).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitFocusItem_003Ed__28>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				guideFocusView.AddChild(guideFocusView.FocusItem);
				UUIItem val3 = _003CuiItem_003E5__2;
				if (val3 == null || !((UnrealObject)val3).IsValid())
				{
					goto IL_0109;
				}
				UUIItem val4 = _003CuiItemForShow_003E5__3;
				if (val4 == null || !((UnrealObject)val4).IsValid())
				{
					goto IL_0109;
				}
				goto end_IL_000e;
				IL_0109:
				Log.Instance.Info((ELogModule)52, (ELogAuthor)121, "[聚焦引导界面:InitFocusItem 初始化附着UI对象管理类，uiItem 或 uiItemForShow Invalid]", new ReadOnlySpan<(string, object)>(("引导步骤", (object)guideFocusView.GuideStepInfo.Id)));
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CuiItem_003E5__2 = null;
				_003CuiItemForShow_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CuiItem_003E5__2 = null;
			_003CuiItemForShow_003E5__3 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuideFocusView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuideFocusView guideFocusView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = guideFocusView.InitFocusItem();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	public Nullable Config;

	public bool IsAttachItemsReady;

	private bool IsAttachViewReady;

	public bool ReadyToShow;

	private float FindAttachmentTime = 4000f;

	private GuideFocusItem? FocusItem;

	private string? StartSequenceName;

	private EUiViewName? OccurredOtherPopupViewName;

	private bool IsSkillButtonGuide
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			GuideFocusNew value = Config.Value;
			if (GuideTestUtil.GetGuideFocusTargetViewName(value.ViewName, GuideStepInfo.Id) == EUiViewName.BattleView)
			{
				value = Config.Value;
				if (value.ExtraParam() != null)
				{
					value = Config.Value;
					if (value.ExtraParam().Length != 0)
					{
						value = Config.Value;
						return value.ExtraParam()[0] == "Skill";
					}
				}
			}
			return false;
		}
	}

	private static bool IsGuidePopupIgnored(EUiViewName viewName)
	{
		return GuideConfig.Instance.GetGuidePopupIgnoreViews().Contains(viewName);
	}

	public GuideFocusView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnBeforeGuideBaseViewCreate()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Config = (GuideFocusNew)GuideStepInfo.ViewData.ViewConf;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnGuideBaseViewStart()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		GetRootItem().SetAlpha(0f);
		FindAttachmentTime = 4000f;
		GuideFocusNew val = Config.Value;
		if (val.ContentDirection == EGuideFocusTextDir.Down)
		{
			StartSequenceName = "StartManualUp";
		}
		else
		{
			val = Config.Value;
			if (val.ContentDirection == EGuideFocusTextDir.Up)
			{
				StartSequenceName = "StartManualDown";
			}
			else
			{
				val = Config.Value;
				if (val.ContentDirection == EGuideFocusTextDir.Left)
				{
					StartSequenceName = "StartManualRight";
				}
				else
				{
					val = Config.Value;
					if (val.ContentDirection == EGuideFocusTextDir.Right)
					{
						StartSequenceName = "StartManualLeft";
					}
				}
			}
		}
		if (StartSequenceName != null)
		{
			UiViewSequence.AddSequenceFinishEvent(StartSequenceName, OnStartSequenceEnd);
		}
		ref Nullable config = ref Config;
		if (!config.HasValue)
		{
			return;
		}
		val = config.GetValueOrDefault();
		if (!val.HideWhenOtherPopViewOccur)
		{
			return;
		}
		UiViewBase topView = UiModel.Instance.GetTopView(ELayerType.Pop);
		val = Config.Value;
		string guideFocusTargetViewName = GuideTestUtil.GetGuideFocusTargetViewName(val.ViewName, GuideStepInfo.Id);
		if (topView != null && topView.IsShowOrShowing)
		{
			EUiViewName? eUiViewName = topView.ViewInfo?.Name;
			if (guideFocusTargetViewName != (eUiViewName.HasValue ? ((string)eUiViewName.GetValueOrDefault()) : null) && !IsGuidePopupIgnored(topView.ViewInfo.Name))
			{
				OccurredOtherPopupViewName = topView.ViewInfo?.Name;
			}
		}
		EventSystem.Instance.Add<EUiViewName, UiViewBase>(EEventName.OnViewDone, OnOtherPopupViewDone);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnOtherPopupViewClose);
	}

	protected override void OnGuideBaseViewAddEvent()
	{
		EventSystem.Instance.Add(EEventName.OnSkillButtonIndexRefresh, (Action)CheckSkillItem);
		EventSystem.Instance.Add<bool>(EEventName.OnPreparePhotoScreenShot, OnPreparePhotoScreenShot);
	}

	protected override void OnGuideBaseViewRemoveEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnSkillButtonIndexRefresh, (Action)CheckSkillItem);
		EventSystem.Instance.Remove(EEventName.OnPreparePhotoScreenShot, (Delegate)new Action<bool>(OnPreparePhotoScreenShot));
	}

	protected override void OnGuideViewAfterShow()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		RootItem.SetRaycastTarget(false);
		RootItem.SetAlpha(0f);
		BindInputAfterSequence();
		InputManager instance = InputManager.Instance;
		GuideFocusNew value = Config.Value;
		instance.SetShowCursor(value.ShowMouse);
		CheckAttachedItemVisible();
	}

	protected override void OnGuideBaseViewAfterHide()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		ReadyToShow = false;
		GuideFocusNew value = Config.Value;
		string[] inputEnums = value.InputEnums();
		value = Config.Value;
		UnbindInput(value.InputEnums(), inputEnums);
		EventSystem.Instance.Emit(EEventName.RefreshCursor);
		UiNavigationViewManager.Instance.RequestRefreshCurrentNavigation();
	}

	protected override void OnGuideBaseViewDestroy()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable config = ref Config;
		if (config.HasValue)
		{
			GuideFocusNew valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.HideWhenOtherPopViewOccur)
			{
				EventSystem.Instance.Remove(EEventName.OnViewDone, (Delegate)new Action<EUiViewName, UiViewBase>(OnOtherPopupViewDone));
				EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnOtherPopupViewClose));
			}
		}
	}

	private void CheckSkillItem()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (IsSkillButtonGuide)
		{
			UiViewBase? viewByName = UiManager.Instance.GetViewByName(EUiViewName.BattleView);
			object obj;
			if (viewByName == null)
			{
				obj = null;
			}
			else
			{
				GuideFocusNew value = Config.Value;
				obj = viewByName.GetGuideUiItemAndUiItemForShowEx(value.ExtraParam());
			}
			UUIItem[] array = (UUIItem[])obj;
			if (array == null || array[0] != GuideStepInfo?.ViewData?.GetAttachedUiItem())
			{
				GuideStepInfo.SwitchState(EGuideStepState.Break);
			}
		}
	}

	protected override void OnGuideBaseViewTick(float delta)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		CheckAttachedItemVisible();
		if (IsShow)
		{
			GuideFocusNew value = Config.Value;
			if (value.ShowMouse)
			{
				InputManager.Instance.SetShowCursor(value: true);
			}
		}
		FocusItem?.OnTick(delta);
		ShowInner();
		if (IsAttachViewReady && !IsAttachItemsReady)
		{
			FindAttachmentTime -= delta;
			if (FindAttachmentTime < 0f)
			{
				Log.Instance.Warn((ELogModule)52, (ELogAuthor)54, "[Guide][引导界面打开后5秒后目标没有显示出来,触发保底]", new ReadOnlySpan<(string, object)>(("步骤Id", (object)GuideStepInfo.Id)));
				CloseMe();
			}
		}
	}

	protected override void OnDurationChange(float remainDuration)
	{
		FocusItem?.OnDurationChange(remainDuration);
	}

	private bool GetAttachedItemVisible()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		IsAttachViewReady = false;
		UiPanelBase attachedView = GuideStepInfo.ViewData.GetAttachedView();
		if (attachedView == null)
		{
			return false;
		}
		if (attachedView.GetRootActor() == null)
		{
			return false;
		}
		if (!attachedView.IsUiActiveInHierarchy())
		{
			return false;
		}
		ref Nullable config = ref Config;
		bool flag;
		if (config.HasValue)
		{
			GuideFocusNew valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.CheckShowByIsShowOrShowing)
			{
				flag = attachedView.IsShowOrShowing;
				goto IL_0060;
			}
		}
		flag = attachedView.IsShow;
		goto IL_0060;
		IL_0060:
		if (!flag)
		{
			return false;
		}
		if (HasConflictView())
		{
			return false;
		}
		if (HasBlockingPopup())
		{
			return false;
		}
		if (!CheckTickCondition())
		{
			return false;
		}
		if (OccurredOtherPopupViewName.HasValue)
		{
			UiViewBase? viewByName = UiManager.Instance.GetViewByName(OccurredOtherPopupViewName.Value);
			if (viewByName != null && viewByName.IsShowOrShowing)
			{
				return false;
			}
		}
		IsAttachViewReady = true;
		if (GuideStepInfo.ViewData.IsMultiAttach)
		{
			List<UUIItem> multiAttachItems = GuideStepInfo.ViewData.GetMultiAttachItems();
			if (multiAttachItems == null || multiAttachItems.Count == 0)
			{
				return false;
			}
			foreach (UUIItem item in multiAttachItems)
			{
				if (!ObjectUtils.IsValid((UObject)(object)item) || !item.IsUIActiveInHierarchy())
				{
					return false;
				}
			}
			return true;
		}
		UUIItem attachedUiItemForShow = GuideStepInfo.ViewData.GetAttachedUiItemForShow();
		if (!ObjectUtils.IsValid((UObject)(object)attachedUiItemForShow) || !attachedUiItemForShow.IsUIActiveInHierarchy())
		{
			return false;
		}
		return true;
	}

	private bool HasBlockingPopup()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!Config.HasValue)
		{
			return true;
		}
		GuideFocusNew value = Config.Value;
		string guideFocusTargetViewName = GuideTestUtil.GetGuideFocusTargetViewName(value.ViewName, GuideStepInfo.Id);
		UiViewBase topView = UiModel.Instance.GetTopView(ELayerType.Pop);
		if (topView == null || !topView.IsShowOrShowing)
		{
			return false;
		}
		if (topView.ViewInfo.Name != guideFocusTargetViewName && !IsGuidePopupIgnored(topView.ViewInfo.Name))
		{
			return true;
		}
		return false;
	}

	private void CheckAttachedItemVisible()
	{
		bool attachedItemVisible = GetAttachedItemVisible();
		if (attachedItemVisible)
		{
			_ = IsAttachItemsReady;
		}
		IsAttachItemsReady = attachedItemVisible;
		SetActive(attachedItemVisible);
	}

	private void OnStartSequenceEnd(string _)
	{
		UiViewSequence.PlaySequence("AutoLoopManual");
	}

	[AsyncStateMachine(typeof(_003CInitFocusItem_003Ed__28))]
	private UniTask InitFocusItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitFocusItem_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitFocusItem_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ShowInner()
	{
		if (GetActive() && ReadyToShow)
		{
			ReadyToShow = false;
			GetRootItem().SetAlpha(1f);
			if (StartSequenceName != null)
			{
				UiViewSequence.PlaySequence(StartSequenceName);
			}
			else
			{
				OnStartSequenceEnd("");
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public GuideStepInfo? GetGuideStepInfo()
	{
		return GuideStepInfo;
	}

	public Nullable GetFocusViewConf()
	{
		return Config;
	}

	public void BindInputAfterSequence()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideFocusNew value = Config.Value;
		List<string> list = new List<string>(value.InputEnumsIter());
		BindInput(list, list, ProcessInput);
	}

	private void ProcessInput(string? name, float value, InputIdentification _)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (RootItem != null && !RootItem.bIsUIActive)
		{
			return;
		}
		if (name != null)
		{
			CombineInputMap[name] = value;
			if (!IsAllCombineInputPass())
			{
				return;
			}
		}
		GuideFocusNew value2 = Config.Value;
		string[] inputEnums = value2.InputEnums();
		value2 = Config.Value;
		UnbindInput(value2.InputEnums(), inputEnums);
		DoCloseByFinished();
	}

	protected override void OnGuideViewCloseWhenFinish()
	{
		UiBehaviorLevelSequence? uiViewSequence = UiViewSequence;
		if (uiViewSequence != null && uiViewSequence.HasSequenceNameInPlaying("Start"))
		{
			UiViewSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		}
		FocusItem?.OnBaseViewCloseWhenFinish();
	}

	private void OnOtherPopupViewDone(EUiViewName viewName, UiViewBase view)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UiViewInfo viewInfo = view.ViewInfo;
		if (viewInfo != null && viewInfo.GetContainerLayerType() == ELayerType.Pop)
		{
			GuideFocusNew value = Config.Value;
			if (!(GuideTestUtil.GetGuideFocusTargetViewName(value.ViewName, GuideStepInfo.Id) == viewName) && !IsGuidePopupIgnored(viewName))
			{
				OccurredOtherPopupViewName = viewName;
			}
		}
	}

	private void OnOtherPopupViewClose(EUiViewName viewName, int viewId)
	{
		if (OccurredOtherPopupViewName == viewName)
		{
			OccurredOtherPopupViewName = null;
		}
	}

	private void OnPreparePhotoScreenShot(bool bShow)
	{
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetUIActive(bShow);
		}
	}
}
