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

public class RogueInfoViewTokenDetail : UiPanelBase
{
	private class ERogueInfoViewDetailDefine
	{
		public const int LoopScrollItem = 0;

		public const int GridItem = 1;

		public const int DetailItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueInfoViewTokenDetail _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueInfoViewTokenDetail rogueInfoViewTokenDetail = _003C_003E4__this;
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
						goto IL_0129;
					}
					rogueInfoViewTokenDetail.DetailItem = new CommonSelectItem();
					val2 = rogueInfoViewTokenDetail.DetailItem.CreateThenShowByActorAsync(((UActorComponent)rogueInfoViewTokenDetail.GetItem(2)).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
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
				UUILoopScrollViewComponent? loopScrollViewComponent = rogueInfoViewTokenDetail.GetLoopScrollViewComponent(0);
				AActor owner = ((UActorComponent)rogueInfoViewTokenDetail.GetItem(1)).GetOwner();
				rogueInfoViewTokenDetail.LoopScrollView = new LoopScrollView<RogueInfoViewTokenDetailGrid, RogueGainEntry>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), rogueInfoViewTokenDetail.OnCreateGrid);
				if (rogueInfoViewTokenDetail.Vm != null)
				{
					val2 = rogueInfoViewTokenDetail.RefreshTokenListAsync(rogueInfoViewTokenDetail.Vm.BuffEntryList);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_0129;
				}
				goto end_IL_000e;
				IL_0129:
				val.GetResult();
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
	private struct _003CRefreshTokenListAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RogueInfoViewTokenDetail _003C_003E4__this;

		public List<RogueGainEntry> dataList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RogueInfoViewTokenDetail rogueInfoViewTokenDetail = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = rogueInfoViewTokenDetail.LoopScrollView.RefreshByDataAsync(rogueInfoViewTokenDetail.GetSortedBuffEntryList(dataList));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshTokenListAsync_003Ed__18>(ref val2, ref this);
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

	public LoopScrollView<RogueInfoViewTokenDetailGrid, RogueGainEntry>? LoopScrollView;

	public CommonSelectItem? DetailItem;

	public UiBehaviorLevelSequence? UiViewSequence;

	private RogueInfoViewModel? Vm;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreateImplement()
	{
		UiViewSequence = new UiBehaviorLevelSequence(this);
		AddUiBehavior(UiViewSequence);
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

	private int SortBuffEntry(RogueGainEntry a, RogueGainEntry b)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueBuffConfig = RoguelikeConfig.Instance.GetRogueBuffConfig(a.ConfigId);
		int? num;
		RogueBuffPool valueOrDefault;
		if (!rogueBuffConfig.HasValue)
		{
			num = null;
		}
		else
		{
			valueOrDefault = rogueBuffConfig.GetValueOrDefault();
			num = valueOrDefault.Quality;
		}
		int? num2 = num;
		rogueBuffConfig = RoguelikeConfig.Instance.GetRogueBuffConfig(b.ConfigId);
		int? num3;
		if (!rogueBuffConfig.HasValue)
		{
			num3 = null;
		}
		else
		{
			valueOrDefault = rogueBuffConfig.GetValueOrDefault();
			num3 = valueOrDefault.Quality;
		}
		int? num4 = num3;
		if (!num2.HasValue || !num4.HasValue)
		{
			return b.ConfigId - a.ConfigId;
		}
		return num4.Value - num2.Value;
	}

	protected override void OnStart()
	{
		DetailItem.SetActive(visibility: false);
	}

	protected override void OnAfterShow()
	{
		if (Vm == null || !Vm.IsBuffEntryEmpty())
		{
			LoopScrollView.SelectGridProxy(0, fireEvent: true);
		}
	}

	public void SelectFirstGrid()
	{
		RogueInfoViewModel? vm = Vm;
		if (vm == null || !vm.IsBuffEntryEmpty())
		{
			RogueGainEntry rogueGainEntry = LoopScrollView?.UnsafeGetGridProxy(0)?.GridData;
			if (rogueGainEntry != null)
			{
				OnSelected(rogueGainEntry, 0);
			}
		}
	}

	private RogueInfoViewTokenDetailGrid OnCreateGrid()
	{
		return new RogueInfoViewTokenDetailGrid();
	}

	public void Update(List<RogueGainEntry> dataList)
	{
		if (dataList.Count <= 0)
		{
			DetailItem?.SetActive(visibility: false);
		}
		LoopScrollView?.ReloadData(GetSortedBuffEntryList(dataList));
	}

	public void OnSelected(RogueGainEntry data, int index)
	{
		int selectedGridIndex = LoopScrollView.GetSelectedGridIndex();
		LoopScrollView.SelectGridProxy(index);
		LoopScrollView.RefreshGridProxy(selectedGridIndex);
		DetailItem.SetActive(visibility: true);
		DetailItem.Update(data);
	}

	public void SetViewModel(RogueInfoViewModel vm)
	{
		Vm = vm;
		Update(vm.BuffEntryList);
	}

	public void RefreshSelectedDetail()
	{
		if (DetailItem == null || Vm == null || !DetailItem.GetRootItem().IsUIActiveSelf())
		{
			return;
		}
		RogueGainEntry rogueGainEntry = DetailItem.RogueGainEntry;
		if (rogueGainEntry == null)
		{
			DetailItem.SetActive(visibility: false);
			return;
		}
		RogueGainEntry rogueGainEntry2 = null;
		foreach (RogueGainEntry buffEntry in Vm.BuffEntryList)
		{
			if (buffEntry.IncId == rogueGainEntry.IncId)
			{
				rogueGainEntry2 = buffEntry;
				break;
			}
		}
		if (rogueGainEntry2 == null)
		{
			DetailItem.SetActive(visibility: false);
		}
		else
		{
			DetailItem.Update(rogueGainEntry2);
		}
	}

	private List<RogueGainEntry> GetSortedBuffEntryList(List<RogueGainEntry> dataList)
	{
		List<RogueGainEntry> list = NoLinq.ToList<RogueGainEntry>((IEnumerable<RogueGainEntry>)dataList);
		list.Sort(SortBuffEntry);
		return list;
	}

	[AsyncStateMachine(typeof(_003CRefreshTokenListAsync_003Ed__18))]
	private UniTask RefreshTokenListAsync(List<RogueGainEntry> dataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshTokenListAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.dataList = dataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshTokenListAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
