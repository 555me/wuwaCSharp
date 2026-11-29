using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class QuestTreeSeriesNodeItem : QuestTreeNodeItemBase<QuestTreeNodeData>
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int ItemFinish = 1;

		public const int ItemAvailable = 2;

		public const int ItemTracking = 3;

		public const int ItemLock = 4;

		public const int ItemInProgress = 5;

		public const int SpriteTypeIcon = 6;

		public const int TextName = 7;

		public const int TextProgress = 8;

		public const int ItemLeftLineParallel = 9;

		public const int ItemLeftLineUp = 10;

		public const int ItemChildren = 11;

		public const int LayoutChildren = 12;

		public const int ItemChild = 13;

		public const int ItemSize = 14;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowHideChildren_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool hide;

		public QuestTreeSeriesNodeItem _003C_003E4__this;

		private UUIScrollViewWithScrollbarComponent _003Cscroll_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0182: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			QuestTreeSeriesNodeItem questTreeSeriesNodeItem = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					_003Cscroll_003E5__2 = QuestTreeModel.Instance.ViewModelChapter.View.GetScrollView();
					((UUIScrollViewComponent)_003Cscroll_003E5__2).SetHorizontal(false);
					if (hide)
					{
						questTreeSeriesNodeItem.UiSequencePlayer.PlaySequenceAsync("CloseList", new CustomPromise<bool>());
						val2 = TimerSystem.Instance.Wait(200f, (Stat)null);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowHideChildren_003Ed__22>(ref val, ref this);
							return;
						}
						goto IL_00d5;
					}
					questTreeSeriesNodeItem.StartExpandHeightInterpolation();
					questTreeSeriesNodeItem.SetSizeItemActive(active: true);
					val2 = questTreeSeriesNodeItem.UiSequencePlayer.PlaySequenceAsync("OpenList", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowHideChildren_003Ed__22>(ref val, ref this);
						return;
					}
					goto IL_0167;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d5;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0167;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_016e:
					val2 = TimerSystem.Instance.Wait(500f, (Stat)null);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowHideChildren_003Ed__22>(ref val, ref this);
						return;
					}
					break;
					IL_0167:
					val.GetResult();
					goto IL_016e;
					IL_00d5:
					val.GetResult();
					questTreeSeriesNodeItem.StartShrinkHeightInterpolation();
					goto IL_016e;
				}
				val.GetResult();
				((UUIScrollViewComponent)_003Cscroll_003E5__2).SetHorizontal(true);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cscroll_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cscroll_003E5__2 = null;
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

	private QuestTreeNodeData Data;

	private GenericLayout<QuestTreeNodeItemBase<QuestTreeNodeData>, QuestTreeNodeData> LayoutChildren;

	private bool HidingLayout;

	private LevelSequencePlayer UiSequencePlayer;

	private FLTweenFloatSetterDynamic? InterpDelegate;

	private float OriginalAdditionalHeight;

	public override EQuestTreeNodeType Type => EQuestTreeNodeType.Series;

	public override bool IsNodeTreeReady
	{
		get
		{
			if (base.IsNodeTreeReady)
			{
				return QuestTreeNodeItemBase<QuestTreeNodeData>.AreLayoutNodesReady(LayoutChildren);
			}
			return false;
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUISizeControlByOther));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LayoutChildren = new GenericLayout<QuestTreeNodeItemBase<QuestTreeNodeData>, QuestTreeNodeData>((UUILayoutBase)(object)GetVerticalLayout(12), () => Loader.CreateLogicalNodeItem<QuestTreeNodeData>(EQuestTreeNodeType.Text));
		UiSequencePlayer = new LevelSequencePlayer(GetRootItem());
		InterpDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenFloatSetterDynamic>((Delegate)new Action<float>(OnInterpUpdate));
		OriginalAdditionalHeight = GetUiSizeControlByOther(14).GetAdditionalHeight();
		GetExtendToggle(0).bLockStateOnSelect = false;
		QuestTreeModel.Instance.ViewModelChapter.AddOnLocatingNode(OnLocateToNode);
		QuestTreeModel.Instance.ViewModelChapter.AddOnUpdateNode(OnUpdateNode);
		EventSystem.Instance.Add(EEventName.QuestTreeNodeDataUpdate, (Delegate)new Action<QuestTreeNodeData>(OnNodeUpdate));
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.QuestTreeNodeDataUpdate, (Delegate)new Action<QuestTreeNodeData>(OnNodeUpdate));
		UiSequencePlayer.Clear();
		QuestTreeModel.Instance.ViewModelChapter.RemoveOnUpdateNode(OnUpdateNode);
		QuestTreeModel.Instance.ViewModelChapter.RemoveOnLocatingNode(OnLocateToNode);
		if (InterpDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<float>(OnInterpUpdate));
			InterpDelegate = null;
		}
	}

	public override UniTask CreateSelf(UUIItem parent)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return CreateThenShowByResourceIdAsync("UiItem_TaskTreeBranchTab", parent);
	}

	public override void UpdateData(QuestTreeNodeData data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		HasRefreshedData = false;
		Data = data;
		int num;
		if (data.PreQuestNodes.Count != 0)
		{
			QuestTreeNodeData questTreeNodeData = data.PreQuestNodes[0];
			if (questTreeNodeData == null)
			{
				num = 0;
			}
			else
			{
				QuestTreeNode config = questTreeNodeData.Config;
				num = ((config.QuestType == 1) ? 1 : 0);
			}
		}
		else
		{
			num = 1;
		}
		bool flag = (byte)num != 0;
		RefreshInfo(data);
		RefreshChildren(data.GetIncludeNodes());
		GetItem(10).SetUIActive(flag);
		GetItem(9).SetUIActive(!flag);
		SetSizeItemActive(active: true);
		HasRefreshedData = true;
	}

	public override float GetAdditionalHeight()
	{
		return GetRootItem().GetHeight();
	}

	public override UUIItem? GetGuideFocusUiItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).GetRootComponent();
	}

	private void RefreshInfo(QuestTreeNodeData data)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		EQuestTreeNodeState displayState = data.DisplayState;
		GetItem(4).SetUIActive(!data.IsTracking && displayState == EQuestTreeNodeState.Locked);
		GetItem(1).SetUIActive(!data.IsTracking && displayState == EQuestTreeNodeState.Finished);
		GetItem(2).SetUIActive(!data.IsTracking && displayState == EQuestTreeNodeState.Available);
		GetItem(3).SetUIActive(data.IsTracking);
		GetItem(5).SetUIActive(!data.IsTracking && displayState == EQuestTreeNodeState.InProgress);
		SetSpriteByPath(data.TypeIconPath, GetSprite(6), setSize: false);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(7);
		QuestTreeNode config = data.Config;
		instance.SetLocalTextNew(text, config.Name);
		var (value, value2) = data.GetIncludeNodesProgress();
		GetText(8).SetText($"{value}/{value2}", true);
	}

	private void RefreshChildren(List<QuestTreeNodeData> data)
	{
		LayoutChildren.RefreshByData(data, null, playGridAnim: true);
	}

	private void OnToggleClick(EToggleState _)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		HidingLayout = !HidingLayout;
		UniTaskExtensions.Forget(ShowHideChildren(HidingLayout));
	}

	private void OnLocateToNode(QuestTreeNodeData data, bool tween)
	{
		if (data == Data || data?.BelongedNode == Data)
		{
			LocateSelf(tween);
			UiNavigationNewController.Instance.SetNavigationFocusForView(RootItem, checkDirty: true);
			if (data.IsTracking)
			{
				UiSequencePlayer.PlayLevelSequenceByName("Jumpy");
			}
		}
	}

	[AsyncStateMachine(typeof(_003CShowHideChildren_003Ed__22))]
	private UniTask ShowHideChildren(bool hide)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CShowHideChildren_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.hide = hide;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowHideChildren_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SetSizeItemActive(bool active)
	{
		if (Data.IsLastNodeOfMainQuestChildren())
		{
			((ULGUIBehaviour)GetUiSizeControlByOther(14)).GetRootComponent().SetUIActive(false);
		}
		else
		{
			((ULGUIBehaviour)GetUiSizeControlByOther(14)).GetRootComponent().SetUIActive(active);
		}
	}

	private void OnNodeUpdate(QuestTreeNodeData node)
	{
		if (node == Data || node?.BelongedNode == Data)
		{
			RefreshInfo(Data);
		}
	}

	private void OnUpdateNode()
	{
		if (Data != null)
		{
			RefreshInfo(Data);
		}
	}

	private void StartExpandHeightInterpolation()
	{
		UUISizeControlByOther? uiSizeControlByOther = GetUiSizeControlByOther(14);
		float num = 0f - (((ULGUIBehaviour)GetVerticalLayout(12)).GetRootComponent().GetHeight() + OriginalAdditionalHeight);
		float originalAdditionalHeight = OriginalAdditionalHeight;
		uiSizeControlByOther.SetAdditionalHeight(num);
		ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, InterpDelegate, num, originalAdditionalHeight, 0.3f, 0f, (LTweenEase)5);
	}

	private void StartShrinkHeightInterpolation()
	{
		float originalAdditionalHeight = OriginalAdditionalHeight;
		float num = 0f - ((ULGUIBehaviour)GetVerticalLayout(12)).GetRootComponent().GetHeight();
		ULTweenBPLibrary.FloatTo((UObject)(object)GlobalData.World, InterpDelegate, originalAdditionalHeight, num, 0.3f, 0f, (LTweenEase)5);
	}

	private void OnInterpUpdate(float value)
	{
		GetUiSizeControlByOther(14).SetAdditionalHeight(value);
	}
}
