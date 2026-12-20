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

public sealed class DiceGameNpcSelectView : UiViewBase
{
	private enum EComponents
	{
		Caption,
		RankPanel,
		Title,
		CategoryLayout,
		CategoryTemplate,
		NpcScrollView,
		NpcTemplate,
		RankLayout,
		RankStars
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameNpcSelectView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameNpcSelectView CS_0024_003C_003E8__locals20 = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0139;
					}
					CS_0024_003C_003E8__locals20.Caption = new PopupCaptionItem();
					val2 = CS_0024_003C_003E8__locals20.Caption.OnlyCreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(0)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				CS_0024_003C_003E8__locals20.AddChild(CS_0024_003C_003E8__locals20.Caption);
				CS_0024_003C_003E8__locals20.Caption.SetCloseCallBack(() =>
				{
					CS_0024_003C_003E8__locals20.CloseMe();
				});
				CS_0024_003C_003E8__locals20.Caption.SetHelpBtnActive(state: false);
				CS_0024_003C_003E8__locals20.RankPanel = new DiceGameEntryRankPanel();
				val2 = CS_0024_003C_003E8__locals20.RankPanel.OnlyCreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(1)).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val, ref this);
					return;
				}
				goto IL_0139;
				IL_0139:
				val.GetResult();
				CS_0024_003C_003E8__locals20.AddChild(CS_0024_003C_003E8__locals20.RankPanel);
				UUIVerticalLayout? verticalLayout = CS_0024_003C_003E8__locals20.GetVerticalLayout(3);
				if (verticalLayout != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(false);
					}
				}
				UUIItem? item = CS_0024_003C_003E8__locals20.GetItem(4);
				if (item != null)
				{
					item.SetUIActive(false);
				}
				UUIHorizontalLayout? horizontalLayout = CS_0024_003C_003E8__locals20.GetHorizontalLayout(7);
				if (horizontalLayout != null)
				{
					UUIItem val4 = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
					if (val4 != null)
					{
						val4.SetUIActive(false);
					}
				}
				UUIItem? item2 = CS_0024_003C_003E8__locals20.GetItem(8);
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				UUILoopScrollViewComponent? loopScrollViewComponent = CS_0024_003C_003E8__locals20.GetLoopScrollViewComponent(5);
				AActor owner = ((UActorComponent)CS_0024_003C_003E8__locals20.GetItem(6)).GetOwner();
				CS_0024_003C_003E8__locals20.Npcs = new LoopScrollView<DiceGameNpcSelectItem, DiceGameNpcSelectData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () => new DiceGameNpcSelectItem());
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
	private struct _003CReloadAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameNpcSelectView _003C_003E4__this;

		public int generation;

		private Awaiter<DiceGameViewData?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameNpcSelectView diceGameNpcSelectView = _003C_003E4__this;
			try
			{
				Awaiter<DiceGameViewData> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ea;
					}
					val = DiceGameEntryController.RefreshActivityAsync(diceGameNpcSelectView.ActivityId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CReloadAsync_003Ed__15>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				if (generation == diceGameNpcSelectView.RequestGeneration)
				{
					val = DiceGameEntryController.RefreshNpcListAsync(diceGameNpcSelectView.ActivityId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DiceGameViewData>, _003CReloadAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_00ea;
				}
				goto end_IL_000e;
				IL_00ea:
				DiceGameViewData result = val.GetResult();
				if (generation == diceGameNpcSelectView.RequestGeneration)
				{
					diceGameNpcSelectView.Refresh(result ?? DiceGameModel.Instance.GetViewData(diceGameNpcSelectView.ActivityId));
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

	private int ActivityId;

	private int RequestGeneration;

	private int SelectedNpcId;

	private PopupCaptionItem? Caption;

	private DiceGameEntryRankPanel? RankPanel;

	private LoopScrollView<DiceGameNpcSelectItem, DiceGameNpcSelectData>? Npcs;

	public DiceGameNpcSelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		base.OnBeforeShow();
		DiceGameNpcSelectParam diceGameNpcSelectParam = OpenParam as DiceGameNpcSelectParam;
		int activityId = diceGameNpcSelectParam?.ActivityId ?? 0;
		if (OpenParam is int num)
		{
			activityId = num;
		}
		ActivityId = activityId;
		DiceGameEntryController.CheckActivityId(ActivityId, "DiceGameNpcSelectView");
		SelectedNpcId = diceGameNpcSelectParam?.SelectedNpcId ?? 0;
		DiceGameActivityData activityData = DiceGameController.Instance.GetActivityData(ActivityId);
		if (activityData != null)
		{
			Caption?.SetTitleLocalText(activityData.GetTitleTextId());
		}
		Refresh(DiceGameModel.Instance.GetViewData(ActivityId));
		UniTaskExtensions.Forget(ReloadAsync(++RequestGeneration));
	}

	protected override void OnBeforeHide()
	{
		RequestGeneration++;
	}

	protected override void OnAddEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged += OnSnapshotChanged;
	}

	protected override void OnRemoveEventListener()
	{
		DiceGameModel.Instance.ViewDataChanged -= OnSnapshotChanged;
	}

	private void OnSnapshotChanged(int activityId)
	{
		if (activityId == ActivityId)
		{
			Refresh(DiceGameModel.Instance.GetViewData(activityId));
		}
	}

	[AsyncStateMachine(typeof(_003CReloadAsync_003Ed__15))]
	private UniTask ReloadAsync(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CReloadAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReloadAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void Refresh(DiceGameViewData? data)
	{
		List<DiceGameNpcSelectData> list = new List<DiceGameNpcSelectData>();
		if (data != null)
		{
			foreach (DiceGameNpcSnapshot npc in data.NpcList)
			{
				list.Add(new DiceGameNpcSelectData(ActivityId, npc, npc.NpcId == SelectedNpcId, () =>
				{
					OpenPrepare(npc.NpcId);
				}));
			}
			list.Sort(CompareNpcRows);
		}
		RankPanel?.Refresh(ActivityId, (data?.RankInfo?.RankLevel).GetValueOrDefault());
		Npcs?.RefreshByData(list);
	}

	private int CompareNpcRows(DiceGameNpcSelectData left, DiceGameNpcSelectData right)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (left.Selected != right.Selected)
		{
			if (left.Selected)
			{
				return -1;
			}
			return 1;
		}
		Nullable npc = DiceGameConfig.Instance.GetNpc(left.Npc.NpcId);
		int num;
		DiceGameNpc valueOrDefault;
		if (!npc.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = npc.GetValueOrDefault();
			num = valueOrDefault.SortIndex;
		}
		int num2 = num;
		npc = DiceGameConfig.Instance.GetNpc(right.Npc.NpcId);
		int num3;
		if (!npc.HasValue)
		{
			num3 = 0;
		}
		else
		{
			valueOrDefault = npc.GetValueOrDefault();
			num3 = valueOrDefault.SortIndex;
		}
		int value = num3;
		return num2.CompareTo(value);
	}

	private void OpenPrepare(int npcId)
	{
		DiceGameEntryController.OpenPrepare(ActivityId, npcId);
	}
}
