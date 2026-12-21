using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public class ComboTimelineReplayView(UiViewInfo viewInfo) : RoleTeachingViewBase(viewInfo)
{
	private enum EComponentDefine
	{
		LegacyDragPanel,
		MainText,
		SubText,
		LegacyNodeItem,
		MaskItem,
		LegacyDragContent,
		NamePanel,
		NameText,
		InfoScrollView,
		RoleSkillPanel,
		StepPanel,
		RootContent,
		PnlFull
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComboTimelineReplayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComboTimelineReplayView comboTimelineReplayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					comboTimelineReplayView.ViewData = (comboTimelineReplayView.OpenParam as ComboTimelineReplayViewData) ?? new ComboTimelineReplayViewData();
					bool flag = MobilePanelOverride ?? Info.Instance.IsInTouch();
					comboTimelineReplayView.ShortcutPanel = (flag ? ((ComboTimelineReplayControlPanel)new ComboTimelineReplayMobilePanel()) : ((ComboTimelineReplayControlPanel)new ComboTimelineReplayShortcutPanel()));
					comboTimelineReplayView.TeachingTipsPanel = new ComboTimelineTeachingTipsPanel();
					UUIItem item = comboTimelineReplayView.GetItem(11);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						comboTimelineReplayView.ShortcutPanel.CreateThenShowByResourceIdAsync(flag ? "UiItem_AutoTeaching" : "UiItem_AutoTeachingPC", item),
						comboTimelineReplayView.TeachingTipsPanel.CreateThenShowByResourceIdAsync("UiItem_TeachingTips", item)
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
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

	[StaticVariableRuleIgnore]
	public static bool? MobilePanelOverride;

	private readonly List<ComboTimelineRoleSkillPanel> RolePanels = new List<ComboTimelineRoleSkillPanel>();

	private readonly Dictionary<int, ComboTimelineRoleSkillPanel> SegmentPanelMap = new Dictionary<int, ComboTimelineRoleSkillPanel>();

	private readonly Dictionary<int, int> SegmentStartOperationMap = new Dictionary<int, int>();

	private readonly Dictionary<int, ComboTimelineNodeLocation> NodeLocationMap = new Dictionary<int, ComboTimelineNodeLocation>();

	private int ActiveSegmentIndex = -1;

	private UUIHorizontalLayout? RoleLayout;

	private ComboTimelineReplayViewData ViewData = new ComboTimelineReplayViewData();

	private ComboTimelineReplayControlPanel? ShortcutPanel;

	private ComboTimelineTeachingTipsPanel? TeachingTipsPanel;

	private EComboTimelineReplayPresentation Presentation;

	private bool Paused;

	private bool FinishSequencePending;

	private bool TimelineHidden;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIScrollViewWithScrollbarComponent)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		RegisterDetailsButton();
	}

	protected override void OnStart()
	{
		UiViewSequence.StartSequenceName = string.Empty;
		UiViewSequence.AddSequenceFinishEvent("Close", OnTeachingCloseFinished);
		GetItem(0).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(10).SetUIActive(false);
		BuildRolePanels(ViewData);
		ApplyPresentation(EComboTimelineReplayPresentation.Preparing);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		FinishSequencePending = false;
		ClearReplayPanels();
	}

	protected override void OnBeforeHide()
	{
		FinishSequencePending = false;
		UiViewSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		base.OnBeforeHide();
	}

	public override void FinishTeaching()
	{
		if (!TeachingFinished && !FinishSequencePending)
		{
			TeachingTipsPanel?.Cancel();
			Presentation = EComboTimelineReplayPresentation.Finished;
			SetPaused(paused: false);
			GetItem(4).SetUIActive(false);
			FinishSequencePending = true;
			if (GetItem(12).IsUIActiveSelf())
			{
				UiViewSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
				UiViewSequence.PlaySequence("Close");
			}
			else
			{
				OnTeachingCloseFinished("Close");
			}
		}
	}

	private void OnTeachingCloseFinished(string _)
	{
		if (FinishSequencePending)
		{
			FinishSequencePending = false;
			ApplyPresentation(EComboTimelineReplayPresentation.Finished);
			ClearReplayPanels();
			base.FinishTeaching();
		}
	}

	private void ClearReplayPanels()
	{
		RoleLayout = null;
		ShortcutPanel?.Destroy();
		ShortcutPanel = null;
		TeachingTipsPanel?.Destroy();
		TeachingTipsPanel = null;
		foreach (ComboTimelineRoleSkillPanel rolePanel in RolePanels)
		{
			rolePanel.Release();
		}
		RolePanels.Clear();
		SegmentPanelMap.Clear();
		SegmentStartOperationMap.Clear();
		NodeLocationMap.Clear();
	}

	private void BuildRolePanels(ComboTimelineReplayViewData data)
	{
		UUIItem item = GetItem(9);
		AActor owner = ((UActorComponent)item).GetOwner();
		USceneComponent attachParent = ((USceneComponent)item).GetAttachParent();
		foreach (ComboTimelineReplayRoleData role in data.Roles)
		{
			int roleId = role.DisplayData.RoleId;
			SegmentStartOperationMap[role.StartOperationIndex] = role.SegmentIndex;
			AActor val = LguiUtil.Instance.DuplicateActor(owner, attachParent);
			if (val == null)
			{
				Log.Instance.Error((ELogModule)354, (ELogAuthor)96, "[ComboTimeline][UI] 克隆角色时间轴面板失败", new ReadOnlySpan<(string, object)>(("RoleId", (object)roleId)));
				continue;
			}
			ComboTimelineRoleSkillPanel comboTimelineRoleSkillPanel = new ComboTimelineRoleSkillPanel();
			comboTimelineRoleSkillPanel.CreateThenShowByActor(val);
			comboTimelineRoleSkillPanel.Setup(role);
			RolePanels.Add(comboTimelineRoleSkillPanel);
			SegmentPanelMap[role.SegmentIndex] = comboTimelineRoleSkillPanel;
			foreach (ComboTimelineReplayNodeData node in role.Nodes)
			{
				NodeLocationMap[node.OperationSequenceId] = new ComboTimelineNodeLocation
				{
					SegmentIndex = role.SegmentIndex,
					NodeIndex = node.NodeIndex
				};
			}
		}
		item.SetUIActive(false);
		if (RolePanels.Count != 0)
		{
			InitRoleLayout(item);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("角色段数", RolePanels.Count);
			buffer[1] = ("起始段", data.StartSegmentIndex);
			buffer[2] = ("起始帧", data.StartFrame);
			instance.Info((ELogModule)354, (ELogAuthor)96, "[ComboTimeline][UI] 角色时间轴面板已生成", (ReadOnlySpan<(string, object)>)buffer);
			ApplyState(data.StartSegmentIndex, data.StartFrame);
		}
	}

	private void InitRoleLayout(UUIItem templateItem)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = (UUIItem)((USceneComponent)templateItem).GetAttachParent();
		UUIItem val2 = (UUIItem)((USceneComponent)val).GetAttachParent();
		ULGUICanvas val3 = (ULGUICanvas)((UActorComponent)val2).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass()));
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(8);
		((UUIScrollViewComponent)scrollViewWithScrollbar).StopMovement();
		((ULGUIBehaviour)scrollViewWithScrollbar).SetEnable(false);
		((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetWidth(1346.3201f);
		val2.SetWidth(1346.3201f);
		val3.SetRectClipOffset(new FMargin(-10f, 0f, -10f, 0f));
		val3.SetRectClipFeather(new FMargin(10f, 0f, 10f, 0f));
		RoleLayout = (UUIHorizontalLayout)((UActorComponent)val).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIHorizontalLayout.StaticClass()));
		RoleLayout.SetWidthFitToChildren(false);
		RoleLayout.SetExpendChildrenWidth(false);
		((UUILayoutWithAnimation)RoleLayout).SetAnimationType((EUILayoutChangePositionAnimationType)0);
		val.SetPivot(new FVector2D(0.5f, 0.5f));
		val.SetAnchorHAlign((UIAnchorHorizontalAlign)2);
		val.SetAnchorOffsetX(0f);
		val.SetWidth(1346.3201f);
		FVector val4 = new FVector(1f, 1f, 1f);
		val.SetUIRelativeScale3D(ref val4);
	}

	private void ApplyState(int activeSegmentIndex, int startFrame)
	{
		TimelineHidden = false;
		foreach (ComboTimelineRoleSkillPanel rolePanel in RolePanels)
		{
			rolePanel.ApplyPlayState(startFrame);
		}
		SetActiveSegment(activeSegmentIndex, forceRefresh: true);
	}

	public void ResetTo(int activeSegmentIndex, int startFrame)
	{
		CancelTeachingTips();
		ApplyPresentation(EComboTimelineReplayPresentation.Preparing);
		ApplyState(activeSegmentIndex, startFrame);
	}

	public void MarkOperationApplied(int operationSequenceId)
	{
		if (SegmentStartOperationMap.TryGetValue(operationSequenceId, out var value))
		{
			SetActiveSegment(value);
		}
		if (NodeLocationMap.TryGetValue(operationSequenceId, out ComboTimelineNodeLocation value2) && SegmentPanelMap.TryGetValue(value2.SegmentIndex, out ComboTimelineRoleSkillPanel value3))
		{
			value3.MarkNodePlayed(value2.NodeIndex);
		}
	}

	private void SetActiveSegment(int segmentIndex, bool forceRefresh = false)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		if (!forceRefresh && segmentIndex == ActiveSegmentIndex)
		{
			return;
		}
		int activeSegmentIndex = ActiveSegmentIndex;
		bool flag = !forceRefresh && activeSegmentIndex >= 0;
		ActiveSegmentIndex = segmentIndex;
		bool flag2 = segmentIndex == ViewData.Roles.Count - 1 && ViewData.Roles[segmentIndex].Nodes.Count == 0;
		if (flag2 && !flag)
		{
			HideTimeline();
			RefreshManualScroll();
			return;
		}
		ComboTimelineRoleSkillPanel comboTimelineRoleSkillPanel = SegmentPanelMap[segmentIndex];
		(int, float, float, bool) roleLayout = ComboTimelineReplayNodeLayout.GetRoleLayout(segmentIndex, ViewData.Roles.Count, comboTimelineRoleSkillPanel.SkillWidth);
		RoleLayout.SetSpacing(roleLayout.Item2);
		RoleLayout.SetPadding(new FMargin(roleLayout.Item3, 0f, 0f, 0f));
		RoleLayout.SetAlign((ELGUILayoutAlignmentType)(roleLayout.Item4 ? 5 : 3));
		int num = roleLayout.Item1 + 4;
		foreach (ComboTimelineRoleSkillPanel rolePanel in RolePanels)
		{
			bool flag3 = rolePanel.SegmentIndex >= roleLayout.Item1 && rolePanel.SegmentIndex < num;
			if (rolePanel.GetActive() != flag3)
			{
				rolePanel.SetActive(flag3);
			}
			bool playChangeAnimation = (flag & flag3) && (rolePanel.SegmentIndex == activeSegmentIndex || rolePanel.SegmentIndex == segmentIndex);
			Action onFinished = null;
			if (flag2 && rolePanel.SegmentIndex == activeSegmentIndex)
			{
				onFinished = HideTimelineAfterRoleCollapse;
			}
			bool deferLayoutRefresh = flag2 && rolePanel.SegmentIndex == segmentIndex;
			rolePanel.SetRoleLayout(flag3 && rolePanel.SegmentIndex == segmentIndex, roleLayout.Item2, playChangeAnimation, onFinished, deferLayoutRefresh);
		}
		RefreshManualScroll();
	}

	private void HideTimelineAfterRoleCollapse()
	{
		HideTimeline();
		SegmentPanelMap[ActiveSegmentIndex].RefreshDeferredRoleLayout();
	}

	private void HideTimeline()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		TimelineHidden = true;
		((ULGUIBehaviour)GetScrollViewWithScrollbar(8)).RootUIComp.Get().SetUIActive(false);
	}

	public void ShowTeachingTips(EComboTimelineTeachingTipsScene scene, Action onFinished)
	{
		ApplyPresentation(EComboTimelineReplayPresentation.TeachingTips, scene == EComboTimelineTeachingTipsScene.ReplayComplete);
		TeachingTipsPanel.Show(scene, onFinished, ViewData.RollbackRoleNameTextId);
	}

	public void CancelTeachingTips()
	{
		TeachingTipsPanel?.Cancel();
		if (Presentation == EComboTimelineReplayPresentation.TeachingTips)
		{
			ApplyPresentation(EComboTimelineReplayPresentation.Preparing);
		}
	}

	public void ShowReplay()
	{
		CancelTeachingTips();
		SetPaused(paused: false);
		ApplyPresentation(EComboTimelineReplayPresentation.Replaying);
	}

	public void RefreshFastForwardState()
	{
		ShortcutPanel?.SetFastForward(ViewData.IsFastForward);
	}

	public void SetPaused(bool paused)
	{
		Paused = paused;
		(ShortcutPanel as ComboTimelineReplayMobilePanel)?.SetPaused(paused);
		RefreshManualScroll();
	}

	private void RefreshManualScroll()
	{
		bool flag = Paused && Presentation == EComboTimelineReplayPresentation.Replaying;
		foreach (ComboTimelineRoleSkillPanel rolePanel in RolePanels)
		{
			rolePanel.SetManualScroll(flag && rolePanel.GetActive() && rolePanel.SegmentIndex == ActiveSegmentIndex);
		}
	}

	private void ApplyPresentation(EComboTimelineReplayPresentation presentation, bool keepTimeline = false)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Presentation == EComboTimelineReplayPresentation.Replaying;
		Presentation = presentation;
		bool flag2 = presentation == EComboTimelineReplayPresentation.Replaying;
		if (flag && !flag2)
		{
			UiViewSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
		}
		if (!flag2)
		{
			SetPaused(paused: false);
		}
		bool uiActive = presentation == EComboTimelineReplayPresentation.TeachingTips;
		bool flag3 = flag2 | keepTimeline;
		GetItem(12).SetUIActive(flag3);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(8)).RootUIComp.Get().SetUIActive(flag3 && !TimelineHidden);
		GetItem(10).SetUIActive(false);
		ShortcutPanel?.SetReplayVisible(flag2);
		TeachingTipsPanel?.SetUiActive(uiActive);
		if (flag2 && !flag)
		{
			UiViewSequence.PlaySequence("Start_Show");
		}
		RefreshFastForwardState();
	}
}
