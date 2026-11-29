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

public class RoguelikePopularEntriesDescPanel : UiPanelBase
{
	private class EComponents
	{
		public const int ScrollViewEntryDesc = 0;

		public const int EntryDesc = 1;

		public const int TxtMultiplier = 2;

		public const int BtnReduce = 3;

		public const int BtnAdd = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoguelikePopularEntriesDescPanel _003C_003E4__this;

		public RoguelikeEntranceViewModel vm;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoguelikePopularEntriesDescPanel roguelikePopularEntriesDescPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = roguelikePopularEntriesDescPanel.DescLayout.RefreshByDataAsync(vm.GetEntriesOverviewIdList());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__5>(ref val2, ref this);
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
				roguelikePopularEntriesDescPanel.Refresh(vm);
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

	private GenericScrollViewNew<RoguelikePopularEntryDesc, int>? DescLayout;

	public Action<bool>? OnMultiplierChange;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickReduce));
		num++;
		span2[num] = (4, new Action(OnClickAdd));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		DescLayout = new GenericScrollViewNew<RoguelikePopularEntryDesc, int>(GetScrollViewWithScrollbar(0), CreateDescItem);
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__5))]
	public UniTask Init(RoguelikeEntranceViewModel vm)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.vm = vm;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(RoguelikeEntranceViewModel vm)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		List<RoguelikePopularEntryDesc> list = DescLayout?.GetScrollItemList() ?? new List<RoguelikePopularEntryDesc>();
		List<bool> list2 = new List<bool>();
		List<bool> list3 = new List<bool>();
		int num = -1;
		for (int i = 0; i < list.Count; i++)
		{
			RoguelikePopularEntryDesc roguelikePopularEntryDesc = list[i];
			list2.Add(roguelikePopularEntryDesc.ShowState);
			bool overviewIdActiveState = vm.GetOverviewIdActiveState(roguelikePopularEntryDesc.OverviewId);
			list3.Add(overviewIdActiveState);
			if (overviewIdActiveState)
			{
				num = i;
			}
		}
		bool delayEmit = false;
		for (int j = 0; j < list.Count; j++)
		{
			if (j != num && !list2[j] && list3[j])
			{
				delayEmit = true;
				break;
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			RoguelikePopularEntryDesc roguelikePopularEntryDesc2 = list[k];
			roguelikePopularEntryDesc2.Reset();
			roguelikePopularEntryDesc2.RefreshState(list3[k], delayEmit);
		}
		RogueHotEntryGroup config = vm.CurrentEntriesGroupData.GetConfig();
		GetText(2).SetText((float)config.Rate / 100f + "%", true);
		((UUIItem)GetText(2)).SetColor(FColor.FromHex(config.RateColor));
		((UUISelectableComponent)GetButton(3)).SetSelfInteractive(vm.IsReduceMultiplierAvailable);
		((UUISelectableComponent)GetButton(4)).SetSelfInteractive(vm.IsAddMultiplierAvailable);
	}

	private RoguelikePopularEntryDesc CreateDescItem()
	{
		return new RoguelikePopularEntryDesc();
	}

	private void OnClickReduce()
	{
		OnMultiplierChange?.Invoke(obj: false);
	}

	private void OnClickAdd()
	{
		OnMultiplierChange?.Invoke(obj: true);
	}
}
