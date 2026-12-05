using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Guide.StepInfo;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GuideFocusView(UiViewInfo viewInfo) : GuideBaseView(viewInfo)
{
	private enum EGuideFocusView
	{
		FocusItem
	}

	private readonly HashSet<EUiViewName> guidePopupIgnoreView = new HashSet<EUiViewName>
	{
		EUiViewName.FightPhotoFocusView,
		EUiViewName.RoleTowerExitButtonView
	};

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

	protected override void OnBeforeGuideBaseViewCreate()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Config = (GuideFocusNew)GuideStepInfo.ViewData.ViewConf;
		BindInputAfterSequence();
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
			if (guideFocusTargetViewName != (eUiViewName.HasValue ? ((string)eUiViewName.GetValueOrDefault()) : null) && !guidePopupIgnoreView.Contains(topView.ViewInfo.Name))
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
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		RootItem.SetRaycastTarget(false);
		CheckAttachedItemVisible();
		BindInputAfterSequence();
		InputManager instance = InputManager.Instance;
		GuideFocusNew value = Config.Value;
		instance.SetShowCursor(value.ShowMouse);
	}

	protected override void OnGuideBaseViewAfterHide()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Emit(EEventName.RefreshCursor);
		GuideFocusNew value = Config.Value;
		string[] inputEnums = value.InputEnums();
		value = Config.Value;
		UnbindInput(value.InputEnums(), inputEnums);
		EventSystem.Instance.Emit(EEventName.RefreshCursor);
	}

	protected override void OnGuideBaseViewDestroy()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (FocusItem != null)
		{
			FocusItem.Destroy();
			FocusItem = null;
		}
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
				Log.Instance.Warn((ELogModule)50, (ELogAuthor)54, "[Guide][引导界面打开后5秒后目标没有显示出来,触发保底]", new ReadOnlySpan<(string, object)>(("步骤Id", (object)GuideStepInfo.Id)));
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
		if (topView.ViewInfo.Name != guideFocusTargetViewName && !guidePopupIgnoreView.Contains(topView.ViewInfo.Name))
		{
			return true;
		}
		return false;
	}

	private void CheckAttachedItemVisible()
	{
		bool attachedItemVisible = GetAttachedItemVisible();
		SetActive(attachedItemVisible);
		if (IsAttachItemsReady != attachedItemVisible)
		{
			IsAttachItemsReady = attachedItemVisible;
			if (attachedItemVisible)
			{
				GetRootItem().SetAlpha(0f);
				InitFocusItem();
			}
		}
	}

	private void OnStartSequenceEnd(string _)
	{
		UiViewSequence.PlaySequence("AutoLoopManual");
	}

	private void InitFocusItem()
	{
		UUIItem attachedUiItem = GuideStepInfo.ViewData.GetAttachedUiItem();
		if (attachedUiItem != null && ((UnrealObject)attachedUiItem).IsValid())
		{
			UUIItem attachedUiItemForShow = GuideStepInfo.ViewData.GetAttachedUiItemForShow();
			FocusItem = CreateFocusItem(attachedUiItem, attachedUiItemForShow);
		}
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

	private GuideFocusItem CreateFocusItem(UUIItem attachedItem, UUIItem attachedItemForShow)
	{
		UUIItem item = GetItem(0);
		((UActorComponent)item).SetActive(false, false);
		GuideFocusItem guideFocusItem = new GuideFocusItem(attachedItem, attachedItemForShow, this);
		guideFocusItem.Init(item);
		return guideFocusItem;
	}

	private void OnOtherPopupViewDone(EUiViewName viewName, UiViewBase view)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UiViewInfo viewInfo = view.ViewInfo;
		if (viewInfo != null && viewInfo.GetContainerLayerType() == ELayerType.Pop)
		{
			GuideFocusNew value = Config.Value;
			if (!(GuideTestUtil.GetGuideFocusTargetViewName(value.ViewName, GuideStepInfo.Id) == viewName) && !guidePopupIgnoreView.Contains(viewName))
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
