using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeTalentTreeView : UiViewBase
{
	private class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int DetailPanelItem = 1;

		public const int ScrollView = 2;

		public const int TalentRowTemplateItem = 3;

		public const int BtnMask = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeTalentTreeView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeTalentTreeView CS_0024_003C_003E8__locals22 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a7;
				}
				RoverlikeActivityData currentActivityData = RoverlikeActivityController.Instance.GetCurrentActivityData();
				if (currentActivityData != null)
				{
					CS_0024_003C_003E8__locals22.TreeData = currentActivityData.TalentTreeData;
					CS_0024_003C_003E8__locals22.TreeData.Reset();
					CS_0024_003C_003E8__locals22.TreeData.OnClickNode = CS_0024_003C_003E8__locals22.OnClickNode;
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals22.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals22.GetItem(0));
					CS_0024_003C_003E8__locals22.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals22.CloseMe();
					});
					list.Add(CS_0024_003C_003E8__locals22.CaptionItem.SetCurrencyItemList(new int[1] { CS_0024_003C_003E8__locals22.TreeData.TalentPointItemId }));
					CS_0024_003C_003E8__locals22.DetailPanel = new RoverlikeTalentTreeDetailPanel();
					CS_0024_003C_003E8__locals22.DetailPanel.OnUnlockSuccess = CS_0024_003C_003E8__locals22.OnUnlockSuccess;
					list.Add(CS_0024_003C_003E8__locals22.DetailPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals22.GetItem(1)).GetOwner()));
					CS_0024_003C_003E8__locals22.ScrollView = new GenericScrollViewNew<RoverlikeTalentTreeNodeRowItem, RoverlikeTalentTreeNodeRowData>(CS_0024_003C_003E8__locals22.GetScrollViewWithScrollbar(2), CS_0024_003C_003E8__locals22.CreateRowItem, null, isRefreshAsync: true);
					list.Add(CS_0024_003C_003E8__locals22.ScrollView.RefreshByDataAsync(CS_0024_003C_003E8__locals22.TreeData.RowDataList));
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_01a7;
				}
				Log.Instance.Error((ELogModule)199, (ELogAuthor)100, "打开Roverlike天赋树失败：活动数据不存在", default(ReadOnlySpan<(string, object)>));
				CS_0024_003C_003E8__locals22.CloseMe();
				goto end_IL_000e;
				IL_01a7:
				val.GetResult();
				UUIItem val3 = ((ULGUIBehaviour)CS_0024_003C_003E8__locals22.GetButton(4)).RootUIComp.Get();
				if (val3 != null)
				{
					val3.SetUIActive(false);
				}
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CScrollToNode_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoverlikeTalentTreeView _003C_003E4__this;

		public RoverlikeTalentNodeData node;

		public bool tween;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoverlikeTalentTreeView roverlikeTalentTreeView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = TimerSystem.Instance.Wait(20f, (Stat)null);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CScrollToNode_003Ed__13>(ref val2, ref this);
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
				GenericScrollViewNew<RoverlikeTalentTreeNodeRowItem, RoverlikeTalentTreeNodeRowData>? scrollView = roverlikeTalentTreeView.ScrollView;
				if (scrollView != null && scrollView.ContentItem.HasValue)
				{
					FVector relativeLocation = ((USceneComponent)roverlikeTalentTreeView.ScrollView.ContentItem.Value.Get()).RelativeLocation;
					FVector2D val3 = new FVector2D(ref relativeLocation);
					UUIItem itemByKey = roverlikeTalentTreeView.ScrollView.GetItemByKey(Math.Max(node.Row - 1, 1));
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = roverlikeTalentTreeView.GetScrollViewWithScrollbar(2);
					((UUIScrollViewComponent)scrollViewWithScrollbar).ScrollToDuration = 0.6f;
					((UUIScrollViewComponent)scrollViewWithScrollbar).ScrollToEaseType = (LTweenEase)11;
					scrollViewWithScrollbar.ScrollToTop(ref val3, itemByKey, tween);
				}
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

	private RoverlikeTalentTreeData? TreeData;

	private PopupCaptionItem? CaptionItem;

	private RoverlikeTalentTreeDetailPanel? DetailPanel;

	private GenericScrollViewNew<RoverlikeTalentTreeNodeRowItem, RoverlikeTalentTreeNodeRowData>? ScrollView;

	public RoverlikeTalentTreeView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (TreeData != null)
		{
			RoverlikeTalentNodeData defaultSelectNode = TreeData.GetDefaultSelectNode();
			if (defaultSelectNode != null)
			{
				OnClickNode(isSelect: true, defaultSelectNode);
				UniTaskExtensions.Forget(ScrollToNode(defaultSelectNode, tween: true));
			}
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoverlikeTalentUnlockDataUpdate, (Action)OnTalentUnlockDataUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoverlikeTalentUnlockDataUpdate, (Action)OnTalentUnlockDataUpdate);
	}

	protected override void OnBeforeDestroy()
	{
		TreeData?.Reset();
		TreeData = null;
	}

	private RoverlikeTalentTreeNodeRowItem CreateRowItem()
	{
		return new RoverlikeTalentTreeNodeRowItem();
	}

	[AsyncStateMachine(typeof(_003CScrollToNode_003Ed__13))]
	private UniTask ScrollToNode(RoverlikeTalentNodeData node, bool tween = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CScrollToNode_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.node = node;
		obj.tween = tween;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CScrollToNode_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickNode(bool isSelect, RoverlikeTalentNodeData data)
	{
		if (isSelect && TreeData != null)
		{
			if (TreeData.CurSelectNode != null)
			{
				TreeData.CurSelectNode.SetNodeToggleState?.Invoke(arg1: false, arg2: false);
			}
			TreeData.SelectNode(data);
			data.SetNodeToggleState?.Invoke(arg1: true, arg2: false);
			DetailPanel?.Refresh(data);
		}
	}

	private void OnUnlockSuccess(RoverlikeTalentNodeData data)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (TreeData != null)
		{
			GenericScrollViewNew<RoverlikeTalentTreeNodeRowItem, RoverlikeTalentTreeNodeRowData>? scrollView = ScrollView;
			if (scrollView != null)
			{
				UniTaskExtensions.Forget(scrollView.RefreshByDataAsync(TreeData.RowDataList));
			}
		}
	}

	private void OnTalentUnlockDataUpdate()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (TreeData != null)
		{
			GenericScrollViewNew<RoverlikeTalentTreeNodeRowItem, RoverlikeTalentTreeNodeRowData>? scrollView = ScrollView;
			if (scrollView != null)
			{
				UniTaskExtensions.Forget(scrollView.RefreshByDataAsync(TreeData.RowDataList));
			}
			if (TreeData.CurSelectNode != null)
			{
				DetailPanel?.Refresh(TreeData.CurSelectNode);
			}
		}
	}
}
