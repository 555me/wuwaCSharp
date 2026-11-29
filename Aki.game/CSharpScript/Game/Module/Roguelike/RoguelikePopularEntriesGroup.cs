using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikePopularEntriesGroup : GridProxyAbstract<RoguelikeEntriesGroupData>
{
	private class EComponent
	{
		public const int LayoutGroupRow1 = 0;

		public const int LayoutGroupRow2 = 1;

		public const int LayoutGroupRow3 = 2;

		public const int LayoutItemRow1 = 3;

		public const int LayoutItemRow2 = 4;

		public const int LayoutItemRow3 = 5;

		public const int ItemLine = 6;

		public const int PanelValue = 7;

		public const int TxtMultiplier = 8;

		public const int PanelLock = 9;

		public const int SpriteLock = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikePopularEntriesGroup _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikePopularEntriesGroup roguelikePopularEntriesGroup = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					roguelikePopularEntriesGroup.EntryRow1 = new RoguelikePopularEntryItem();
					roguelikePopularEntriesGroup.EntryRow1.IsValid = false;
					list.Add(roguelikePopularEntriesGroup.EntryRow1.CreateByActorAsync(((UActorComponent)roguelikePopularEntriesGroup.GetItem(3)).GetOwner()));
					roguelikePopularEntriesGroup.EntryRow2 = new RoguelikePopularEntryItem();
					roguelikePopularEntriesGroup.EntryRow2.IsValid = false;
					list.Add(roguelikePopularEntriesGroup.EntryRow2.CreateByActorAsync(((UActorComponent)roguelikePopularEntriesGroup.GetItem(4)).GetOwner()));
					roguelikePopularEntriesGroup.EntryRow3 = new RoguelikePopularEntryItem();
					roguelikePopularEntriesGroup.EntryRow3.IsValid = false;
					list.Add(roguelikePopularEntriesGroup.EntryRow3.CreateByActorAsync(((UActorComponent)roguelikePopularEntriesGroup.GetItem(5)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				roguelikePopularEntriesGroup.BarLevelSequencePlayer = new LevelSequencePlayer(roguelikePopularEntriesGroup.GetItem(9));
				roguelikePopularEntriesGroup.GetItem(9).SetUIActive(true);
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
	private struct _003CRefreshAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikePopularEntriesGroup _003C_003E4__this;

		public RoguelikeEntriesGroupData data;

		public int gridIndex;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikePopularEntriesGroup roguelikePopularEntriesGroup = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					roguelikePopularEntriesGroup.Data = data;
					List<UniTask> list = new List<UniTask>();
					List<RoguelikeEntryData> groupDataListRow = data.GroupDataListRow1;
					List<RoguelikeEntryData> groupDataListRow2 = data.GroupDataListRow2;
					List<RoguelikeEntryData> groupDataListRow3 = data.GroupDataListRow3;
					list.Add(roguelikePopularEntriesGroup.LayoutRow1.RefreshByDataAsync(groupDataListRow));
					list.Add(roguelikePopularEntriesGroup.LayoutRow2.RefreshByDataAsync(groupDataListRow2));
					list.Add(roguelikePopularEntriesGroup.LayoutRow3.RefreshByDataAsync(groupDataListRow3));
					if (groupDataListRow.Count == 0)
					{
						roguelikePopularEntriesGroup.EntryRow1.SetEmpty();
					}
					if (groupDataListRow2.Count == 0)
					{
						roguelikePopularEntriesGroup.EntryRow2.SetEmpty();
					}
					if (groupDataListRow3.Count == 0)
					{
						roguelikePopularEntriesGroup.EntryRow3.SetEmpty();
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__14>(ref val2, ref this);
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
				RogueHotEntryGroup config = data.GetConfig();
				roguelikePopularEntriesGroup.GetText(8).SetText((float)config.Rate / 100f + "%", true);
				((UUIItem)roguelikePopularEntriesGroup.GetText(8)).SetColor(FColor.FromHex(config.RateColor));
				((UUIItem)roguelikePopularEntriesGroup.GetSprite(10)).SetUIActive(!data.IsUnlock && !data.IsActive);
				roguelikePopularEntriesGroup.GetItem(6).SetUIActive(!(roguelikePopularEntriesGroup.IsLastGroup?.Invoke(gridIndex) ?? false));
				roguelikePopularEntriesGroup.ActiveStateChange(data.IsActive);
				roguelikePopularEntriesGroup.FocusStateChange(data.IsFocus);
				data.ActiveStateChange = roguelikePopularEntriesGroup.ActiveStateChange;
				data.FocusStateChange = roguelikePopularEntriesGroup.FocusStateChange;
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

	private RoguelikeEntriesGroupData? Data;

	private GenericLayout<RoguelikePopularEntryItem, RoguelikeEntryData>? LayoutRow1;

	private GenericLayout<RoguelikePopularEntryItem, RoguelikeEntryData>? LayoutRow2;

	private GenericLayout<RoguelikePopularEntryItem, RoguelikeEntryData>? LayoutRow3;

	private RoguelikePopularEntryItem? EntryRow1;

	private RoguelikePopularEntryItem? EntryRow2;

	private RoguelikePopularEntryItem? EntryRow3;

	private LevelSequencePlayer? BarLevelSequencePlayer;

	public Func<int, bool>? IsLastGroup;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		LayoutRow1 = new GenericLayout<RoguelikePopularEntryItem, RoguelikeEntryData>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateEntryItem);
		LayoutRow2 = new GenericLayout<RoguelikePopularEntryItem, RoguelikeEntryData>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateEntryItem);
		LayoutRow3 = new GenericLayout<RoguelikePopularEntryItem, RoguelikeEntryData>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateEntryItem);
	}

	protected override void OnBeforeDestroy()
	{
		if (Data != null)
		{
			Data.ActiveStateChange = null;
			Data.FocusStateChange = null;
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__14))]
	public override UniTask RefreshAsync(RoguelikeEntriesGroupData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj.gridIndex = gridIndex;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private RoguelikePopularEntryItem CreateEntryItem()
	{
		return new RoguelikePopularEntryItem();
	}

	private List<RoguelikePopularEntryItem> GetAllEntryItems()
	{
		List<RoguelikePopularEntryItem> list = new List<RoguelikePopularEntryItem>();
		list.AddRange(LayoutRow1.GetLayoutItemList());
		list.AddRange(LayoutRow2.GetLayoutItemList());
		list.AddRange(LayoutRow3.GetLayoutItemList());
		return list;
	}

	private void ActiveStateChange(bool isActive)
	{
		BarLevelSequencePlayer.StopPlayingSequence();
		BarLevelSequencePlayer.PlayOrReplaySequenceByName(isActive ? "Close" : "Start");
		foreach (RoguelikePopularEntryItem allEntryItem in GetAllEntryItems())
		{
			allEntryItem.SetActiveState(isActive);
		}
	}

	private void FocusStateChange(bool isFocus)
	{
		foreach (RoguelikePopularEntryItem allEntryItem in GetAllEntryItems())
		{
			allEntryItem.SetFocusState(isFocus);
		}
	}

	public override object GetKey(RoguelikeEntriesGroupData data, int displayIndex)
	{
		return data.Id;
	}
}
