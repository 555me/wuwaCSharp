using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSkillView : UiViewBase
{
	private class ERoguelikeSkillViewDefine
	{
		public const int CaptionItem = 0;

		public const int SkillDetailPanelItem = 1;

		public const int BtnSkillOverView = 2;

		public const int ScrollView = 3;

		public const int TalentContentItem = 4;

		public const int BtnMask = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeSkillView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0175: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeSkillView CS_0024_003C_003E8__locals19 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					RoguelikeModel.Instance.ClearTalentTreeViewModel();
					CS_0024_003C_003E8__locals19.Vm = RoguelikeModel.Instance.GetTalentTreeViewModel();
					int seasonId = (int)CS_0024_003C_003E8__locals19.OpenParam;
					CS_0024_003C_003E8__locals19.Vm.Init(seasonId);
					CS_0024_003C_003E8__locals19.Vm.OnClickNode = CS_0024_003C_003E8__locals19.OnClickNode;
					List<UniTask> list = new List<UniTask>();
					CS_0024_003C_003E8__locals19.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals19.GetItem(0));
					CS_0024_003C_003E8__locals19.CaptionItem.SetCloseCallBack(() =>
					{
						CS_0024_003C_003E8__locals19.CloseMe();
					});
					PopupCaptionItem? captionItem = CS_0024_003C_003E8__locals19.CaptionItem;
					int[] array = new int[1];
					RogueParam value = RoguelikeModel.Instance.GetParamConfigBySeasonId().Value;
					array[0] = value.SkillPoint;
					list.Add(captionItem.SetCurrencyItemList(array));
					CS_0024_003C_003E8__locals19.SkillDetailPanel = new RoguelikeSkillDetail();
					list.Add(CS_0024_003C_003E8__locals19.SkillDetailPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals19.GetItem(1)).GetOwner()));
					CS_0024_003C_003E8__locals19.ScrollView = new GenericScrollViewNew<RoguelikeTalentTreeNodeRowItem, RoguelikeTalentTreeNodeRowData>(CS_0024_003C_003E8__locals19.GetScrollViewWithScrollbar(3), CS_0024_003C_003E8__locals19.CreateRowItem);
					list.Add(CS_0024_003C_003E8__locals19.ScrollView.RefreshByDataAsync(CS_0024_003C_003E8__locals19.Vm.RowDataList));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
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
				((ULGUIBehaviour)CS_0024_003C_003E8__locals19.GetButton(5)).RootUIComp.Get().SetUIActive(false);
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
	private struct _003CScrollToNode_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikeSkillView _003C_003E4__this;

		public RoguelikeTalentTreeNodeData node;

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
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikeSkillView roguelikeSkillView = _003C_003E4__this;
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CScrollToNode_003Ed__12>(ref val2, ref this);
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
				FVector relativeLocation = ((USceneComponent)roguelikeSkillView.ScrollView.ContentItem.Value.Get()).RelativeLocation;
				FVector2D val3 = new FVector2D(ref relativeLocation);
				UUIItem itemByKey = roguelikeSkillView.ScrollView.GetItemByKey(Math.Max(node.Row - 1, 1));
				roguelikeSkillView.GetScrollViewWithScrollbar(3).ScrollToTop(ref val3, itemByKey, tween);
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

	private RoguelikeTalentTreeViewModel Vm;

	private PopupCaptionItem? CaptionItem;

	private RoguelikeSkillDetail? SkillDetailPanel;

	private GenericScrollViewNew<RoguelikeTalentTreeNodeRowItem, RoguelikeTalentTreeNodeRowData>? ScrollView;

	public RoguelikeSkillView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnBtnSkillOverViewClick));
		BtnBindInfo = list2;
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
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		RoguelikeTalentTreeNodeData defaultSelectNode = Vm.GetDefaultSelectNode();
		OnClickNode(isSelect: true, defaultSelectNode);
		ScrollToNode(defaultSelectNode, tween: true);
	}

	protected override void OnBeforeDestroy()
	{
		RoguelikeModel.Instance.ClearTalentTreeViewModel();
	}

	protected RoguelikeTalentTreeNodeRowItem CreateRowItem()
	{
		return new RoguelikeTalentTreeNodeRowItem();
	}

	protected void OnBtnSkillOverViewClick()
	{
		UiManager.Instance.OpenView(EUiViewName.RoguelikeSkillOverView);
	}

	[AsyncStateMachine(typeof(_003CScrollToNode_003Ed__12))]
	private UniTask ScrollToNode(RoguelikeTalentTreeNodeData node, bool tween = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CScrollToNode_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.node = node;
		obj.tween = tween;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CScrollToNode_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickNode(bool isSelect, RoguelikeTalentTreeNodeData data)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (isSelect)
		{
			if (Vm.CurSelectNode != null)
			{
				Vm.CurSelectNode.SetNodeToggleState?.Invoke(arg1: false, arg2: false);
			}
			Vm.SelectNode(data);
			data.SetNodeToggleState?.Invoke(arg1: true, arg2: false);
			SkillDetailPanel.Refresh(data.Config);
		}
	}
}
