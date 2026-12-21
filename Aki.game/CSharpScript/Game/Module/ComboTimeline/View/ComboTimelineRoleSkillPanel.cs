using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public class ComboTimelineRoleSkillPanel : UiPanelBase
{
	private enum EComponentDefine
	{
		RoleIcon,
		HotKeyItem,
		NameText,
		DragPanel,
		DragContent,
		NodeItem,
		BarSprite,
		RoundPanel,
		RoundText,
		SkillSlot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateRollbackKeyAsync_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComboTimelineRoleSkillPanel _003C_003E4__this;

		private InputMultiKeyItem _003CkeyComponent_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComboTimelineRoleSkillPanel comboTimelineRoleSkillPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CkeyComponent_003E5__2 = new InputMultiKeyItem();
					UniTask val = _003CkeyComponent_003E5__2.CreateByActorAsync(((UActorComponent)comboTimelineRoleSkillPanel.GetItem(1)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateRollbackKeyAsync_003Ed__28>(ref val2, ref this);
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
				if (comboTimelineRoleSkillPanel.IsDestroyOrDestroying || comboTimelineRoleSkillPanel.WaitToDestroy)
				{
					if (!_003CkeyComponent_003E5__2.IsDestroyOrDestroying)
					{
						_003CkeyComponent_003E5__2.Destroy();
					}
				}
				else if (!_003CkeyComponent_003E5__2.IsDestroyOrDestroying)
				{
					comboTimelineRoleSkillPanel.RollbackKeyComponent = _003CkeyComponent_003E5__2;
					comboTimelineRoleSkillPanel.AddChild(_003CkeyComponent_003E5__2);
					if (!string.IsNullOrEmpty(comboTimelineRoleSkillPanel.RollbackActionName))
					{
						_003CkeyComponent_003E5__2.RefreshByActionOrAxis(new InputActionOrAxisKeyItem
						{
							ActionOrAxisName = comboTimelineRoleSkillPanel.RollbackActionName
						});
					}
					comboTimelineRoleSkillPanel.RefreshRollbackKeyVisibility();
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CkeyComponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CkeyComponent_003E5__2 = null;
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

	private ComboTimelineReplayScrollView? AttachView;

	private List<ComboTimelineReplayNodeData> Nodes = new List<ComboTimelineReplayNodeData>();

	private int CurrentNodeIndex;

	private int DisplayNodeIndex = -1;

	private UUIHorizontalLayout? RoleLayout;

	private UUIItem? SkillNamePanel;

	private LevelSequencePlayer? RoleChangeSequence;

	private Action? RoleChangeFinishedCallback;

	private bool DeferRoleLayoutRefresh;

	private bool RoleExpanded;

	private float LayoutSpacing;

	private int RoleIdValue;

	private InputMultiKeyItem? RollbackKeyComponent;

	private string RollbackActionName = "";

	public int SegmentIndex { get; private set; }

	public int RoleId => RoleIdValue;

	public float SkillWidth { get; private set; }

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		RoleChangeSequence = new LevelSequencePlayer(GetRootItem());
		RoleChangeSequence.BindSequenceCloseEvent(OnRoleChangeFinished);
	}

	public void Setup(ComboTimelineReplayRoleData data)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		SegmentIndex = data.SegmentIndex;
		RollbackActionName = data.RollbackActionName;
		RoleIdValue = data.DisplayData.RoleId;
		Nodes = data.Nodes;
		CurrentNodeIndex = 0;
		InitRoleLayout();
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		SetRoleHead(data.DisplayData);
		bool flag = !string.IsNullOrEmpty(data.RoundTextId);
		GetItem(7).SetUIActive(flag);
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), data.RoundTextId);
		}
		UniTaskExtensions.Forget(CreateRollbackKeyAsync());
		InitAttachView();
	}

	[AsyncStateMachine(typeof(_003CCreateRollbackKeyAsync_003Ed__28))]
	private UniTask CreateRollbackKeyAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateRollbackKeyAsync_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateRollbackKeyAsync_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAfterShow()
	{
		RefreshRollbackKeyVisibility();
	}

	protected override void OnBeforeDestroy()
	{
		RoleChangeFinishedCallback = null;
		DeferRoleLayoutRefresh = false;
		RoleChangeSequence?.StopCurrentSequence(needEvent: false, toLastFrame: true);
		RoleChangeSequence?.Clear();
		RoleChangeSequence = null;
		RoleLayout = null;
		SkillNamePanel = null;
		AttachView?.SetManualScroll(enabled: false);
		AttachView?.Clear();
		AttachView = null;
		RollbackKeyComponent = null;
	}

	private void RefreshRollbackKeyVisibility()
	{
		RollbackKeyComponent?.SetActive(GetActive() && !string.IsNullOrEmpty(RollbackActionName));
	}

	private void InitRoleLayout()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		SkillNamePanel = (UUIItem)((USceneComponent)GetText(2)).GetAttachParent();
		UUIItem val = (UUIItem)((USceneComponent)SkillNamePanel).GetAttachParent();
		UUIItem val2 = (UUIItem)((USceneComponent)GetTexture(0)).GetAttachParent();
		val.SetWidth(170f);
		FVector val3 = new FVector(1f, 1f, 1f);
		val.SetUIRelativeScale3D(ref val3);
		val2.SetPivot(new FVector2D(0.5f, 0.5f));
		val2.SetAnchorHAlign((UIAnchorHorizontalAlign)2);
		val2.SetAnchorOffsetX(0f);
		val2.SetWidth(106f);
		val2.SetHeight(106f);
		val3 = new FVector(1f, 1f, 1f);
		val2.SetUIRelativeScale3D(ref val3);
		RoleLayout = (UUIHorizontalLayout)((AActor)RootActor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIHorizontalLayout.StaticClass()));
		RoleLayout.SetWidthFitToChildren(true);
		RoleLayout.SetExpendChildrenWidth(false);
		RoleLayout.SetPadding(new FMargin(0f, 0f, 0f, 0f));
		RoleLayout.SetAlign((ELGUILayoutAlignmentType)3);
		((UUILayoutWithAnimation)RoleLayout).SetAnimationType((EUILayoutChangePositionAnimationType)0);
	}

	public void SetRoleLayout(bool expanded, float spacing, bool playChangeAnimation = false, Action? onFinished = null, bool deferLayoutRefresh = false)
	{
		RoleChangeFinishedCallback = null;
		RoleChangeSequence.StopCurrentSequence(needEvent: false, toLastFrame: true);
		DeferRoleLayoutRefresh = deferLayoutRefresh;
		RoleExpanded = expanded;
		LayoutSpacing = spacing;
		RefreshRoleLayout(playChangeAnimation);
		if (playChangeAnimation)
		{
			RoleChangeFinishedCallback = onFinished;
			RoleChangeSequence.PlayLevelSequenceByName(expanded ? "UI_Change_2" : "UI_Change_1");
		}
	}

	public void RefreshDeferredRoleLayout()
	{
		DeferRoleLayoutRefresh = false;
		RefreshRoleLayout();
	}

	private void OnRoleChangeFinished(string _)
	{
		Action? roleChangeFinishedCallback = RoleChangeFinishedCallback;
		RoleChangeFinishedCallback = null;
		roleChangeFinishedCallback?.Invoke();
		if (!DeferRoleLayoutRefresh)
		{
			RefreshRoleLayout();
		}
	}

	private void ResetRoleChangeAnimation()
	{
		RoleChangeFinishedCallback = null;
		DeferRoleLayoutRefresh = false;
		RoleChangeSequence.StopCurrentSequence();
		RoleChangeSequence.PlayLevelSequenceByName("UI_Change_1");
		RoleChangeSequence.SequenceJumpToStartWhenPlaying("UI_Change_1");
		RoleChangeSequence.StopCurrentSequence();
	}

	private void RefreshRoleLayout(bool keepSkillsVisible = false)
	{
		bool flag = (RoleExpanded | keepSkillsVisible) && Nodes.Count > 0;
		float num = (flag ? LayoutSpacing : 0f);
		((ULGUIBehaviour)RoleLayout).SetEnable(true);
		RoleLayout.SetSpacing(num);
		UUIItem? item = GetItem(9);
		item.SetWidth(SkillWidth);
		item.SetUIActive(flag);
		GetItem(4).SetWidth(SkillWidth);
		UUIItem? item2 = GetItem(3);
		item2.SetAnchorOffsetX(0f);
		item2.SetWidth(SkillWidth);
		item2.SetAlpha(1f);
		item2.SetUIActive(true);
		((UUIItem)GetText(2)).SetUIActive(RoleExpanded && DisplayNodeIndex >= 0);
		SkillNamePanel.SetAnchorOffsetX(170f + num);
	}

	public void SetManualScroll(bool enabled)
	{
		UUIItem item = GetItem(3);
		enabled = enabled && item.IsUIActiveInHierarchy();
		item.SetRaycastTarget(enabled);
		if (AttachView != null && AttachView.IsManualScrollEnabled != enabled)
		{
			AttachView.SetManualScroll(enabled);
			if (!enabled)
			{
				RefreshDisplayNode(force: true);
			}
		}
	}

	public void ApplyPlayState(int startFrame)
	{
		ResetRoleChangeAnimation();
		CurrentNodeIndex = Nodes.Count;
		for (int i = 0; i < Nodes.Count; i++)
		{
			Nodes[i].IsPlayed = Nodes[i].RecordFrame < startFrame;
			Nodes[i].IsSelected = false;
		}
		for (int j = 0; j < Nodes.Count; j++)
		{
			if (!Nodes[j].IsPlayed)
			{
				CurrentNodeIndex = j;
				break;
			}
		}
		DisplayNodeIndex = ComboTimelineReplayNodeLayout.GetDisplayNodeIndex(CurrentNodeIndex, Nodes.Count);
		if (DisplayNodeIndex >= 0)
		{
			Nodes[DisplayNodeIndex].IsSelected = true;
		}
		for (int k = 0; k < Nodes.Count; k++)
		{
			RefreshNode(k);
		}
		RefreshDisplayNode(force: true);
	}

	public void MarkNodePlayed(int nodeIndex)
	{
		if (nodeIndex < 0 || nodeIndex >= Nodes.Count || Nodes[nodeIndex].IsPlayed)
		{
			return;
		}
		Nodes[nodeIndex].IsPlayed = true;
		RefreshNode(nodeIndex);
		int displayNodeIndex = DisplayNodeIndex;
		for (int i = CurrentNodeIndex; i < Nodes.Count && Nodes[i].IsPlayed; i++)
		{
			CurrentNodeIndex = i + 1;
		}
		DisplayNodeIndex = ComboTimelineReplayNodeLayout.GetDisplayNodeIndex(CurrentNodeIndex, Nodes.Count);
		if (DisplayNodeIndex != displayNodeIndex)
		{
			if (displayNodeIndex >= 0)
			{
				Nodes[displayNodeIndex].IsSelected = false;
				RefreshNode(displayNodeIndex);
			}
			Nodes[DisplayNodeIndex].IsSelected = true;
			RefreshNode(DisplayNodeIndex);
			RefreshDisplayNode(force: false);
		}
	}

	private void RefreshDisplayNode(bool force)
	{
		RefreshDisplayNodeName();
		if (DisplayNodeIndex < 0 || AttachView == null)
		{
			((UUIItem)GetSprite(6)).SetUIActive(false);
			return;
		}
		float scrollDistance = ComboTimelineReplayNodeLayout.GetScrollDistance(DisplayNodeIndex, Nodes.Count, SkillWidth);
		AttachView.ScrollToOffset(ComboTimelineReplayNodeLayout.GetFirstNodePosition(SkillWidth) - scrollDistance, force);
		RefreshProgressBar();
	}

	private void RefreshProgressBar()
	{
		if (DisplayNodeIndex >= 0 && AttachView != null)
		{
			UUISprite? sprite = GetSprite(6);
			((UUIItem)sprite).SetUIActive(true);
			sprite.SetFillAmount(ComboTimelineReplayNodeLayout.GetProgressBarFill(DisplayNodeIndex, AttachView.GetCurrentOffset(), SkillWidth));
		}
	}

	public void Release()
	{
		Destroy();
	}

	private void InitAttachView()
	{
		UUIItem item = GetItem(3);
		UUIItem item2 = GetItem(4);
		UUIItem item3 = GetItem(5);
		SkillWidth = ComboTimelineReplayNodeLayout.GetSkillViewportWidth(Nodes.Count);
		InitSkillLayout(item, item2, item3);
		item3.SetUIActive(false);
		if (Nodes.Count != 0)
		{
			AttachView = new ComboTimelineReplayScrollView(((UActorComponent)item).GetOwner(), RefreshProgressBar);
			AttachView.SetControllerItem(item2);
			AttachView.CreateItems(((UActorComponent)item3).GetOwner(), 37.36f, CreateAttachItem);
			AttachView.SetManualScroll(enabled: false);
			PrepareNodeLayout();
			AttachView.ReloadView(Nodes.Count, Nodes.ToArray());
		}
	}

	private void InitSkillLayout(UUIItem dragPanel, UUIItem dragContent, UUIItem nodeItem)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(9);
		item.SetPivot(new FVector2D(0f, 0.5f));
		item.SetWidth(SkillWidth);
		item.SetRaycastTarget(false);
		FVector val = new FVector(1f, 1f, 1f);
		item.SetUIRelativeScale3D(ref val);
		dragPanel.SetPivot(new FVector2D(0f, 0.5f));
		dragPanel.SetAnchorHAlign((UIAnchorHorizontalAlign)1);
		dragPanel.SetAnchorVAlign((UIAnchorVerticalAlign)2);
		dragPanel.SetAnchorOffsetX(0f);
		dragPanel.SetAnchorOffsetY(0f);
		dragPanel.SetWidth(SkillWidth);
		dragPanel.SetRaycastTarget(false);
		val = new FVector(1f, 1f, 1f);
		dragPanel.SetUIRelativeScale3D(ref val);
		dragContent.SetPivot(new FVector2D(0.5f, 0.5f));
		dragContent.SetAnchorHAlign((UIAnchorHorizontalAlign)2);
		dragContent.SetAnchorOffsetX(0f);
		dragContent.SetWidth(SkillWidth);
		val = new FVector(1f, 1f, 1f);
		dragContent.SetUIRelativeScale3D(ref val);
		ULGUICanvas val2 = (ULGUICanvas)((UActorComponent)dragContent).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass()));
		FMargin clipFeather = val2.GetClipFeather();
		clipFeather.Left = (clipFeather.Right = ((Nodes.Count <= 4) ? 0f : 20f));
		val2.SetRectClipFeather(clipFeather);
		val2.SetRectClipOffset(new FMargin(0f - clipFeather.Left, 0f, 0f - clipFeather.Right, 0f));
		nodeItem.SetPivot(new FVector2D(0.5f, 0.5f));
		nodeItem.SetAnchorHAlign((UIAnchorHorizontalAlign)2);
		nodeItem.SetAnchorOffsetX(0f);
		nodeItem.SetWidth(112.64f);
		val = new FVector(1f, 1f, 1f);
		nodeItem.SetUIRelativeScale3D(ref val);
		UUISprite? sprite = GetSprite(6);
		UUIItem val3 = (UUIItem)((USceneComponent)sprite).GetAttachParent();
		val3.SetPivot(new FVector2D(0.5f, 0.5f));
		val3.SetAnchorHAlign((UIAnchorHorizontalAlign)2);
		val3.SetAnchorOffsetX(0f);
		val3.SetWidth(SkillWidth);
		val = new FVector(1f, 1f, 1f);
		val3.SetUIRelativeScale3D(ref val);
		((UUIItem)sprite).SetPivot(new FVector2D(0f, 0.5f));
		((UUIItem)sprite).SetAnchorHAlign((UIAnchorHorizontalAlign)1);
		((UUIItem)sprite).SetAnchorOffsetX(0f);
		((UUIItem)sprite).SetWidth(SkillWidth);
		val = new FVector(1f, 1f, 1f);
		((UUIItem)sprite).SetUIRelativeScale3D(ref val);
		sprite.SetSpriteType((UISpriteType)4);
		sprite.SetFillMethod((UISpriteFillMethod)0);
	}

	private void PrepareNodeLayout()
	{
		int num = 1;
		foreach (ComboTimelineReplayNodeData node in Nodes)
		{
			node.BackgroundWidth = ComboTimelineReplayNodeLayout.GetBackgroundWidth(node.BackgroundNodeCount);
			num = Math.Max(num, node.BackgroundNodeCount);
		}
		AttachView.SetShowItemNum(ComboTimelineReplayNodeLayout.GetRequiredShowItemNum(num, SkillWidth));
	}

	private void SetRoleHead(ComboTimelineReplayRoleDisplayData displayData)
	{
		UUITexture texture = GetTexture(0);
		if (texture != null && !string.IsNullOrEmpty(displayData.HeadIconPath))
		{
			SetRoleIcon(displayData.HeadIconPath, texture, displayData.RoleId);
		}
	}

	private void RefreshDisplayNodeName()
	{
		UUIText text = GetText(2);
		if (text == null)
		{
			return;
		}
		((UUIItem)text).SetUIActive(RoleExpanded && DisplayNodeIndex >= 0);
		if (DisplayNodeIndex < 0)
		{
			text.SetText("", true);
			return;
		}
		ComboTimelineReplayNodeDisplayData displayData = Nodes[DisplayNodeIndex].DisplayData;
		if (displayData.HasNodeNameKey)
		{
			LguiUtil.Instance.SetLocalTextNew(text, displayData.NodeName);
		}
		else
		{
			text.SetText(displayData.NodeName, true);
		}
	}

	private void RefreshNode(int index)
	{
		AttachView?.GetItemByShowIndex(index)?.RefreshState();
	}

	private ComboTimelineReplayNode CreateAttachItem(AActor actor, int index, int showNum)
	{
		return new ComboTimelineReplayNode(actor);
	}
}
