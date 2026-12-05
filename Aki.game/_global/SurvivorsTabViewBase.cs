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

public abstract class SurvivorsTabViewBase<TProxy, TData> : UiTabViewBase where TProxy : class, IGridProxy<TData> where TData : ISurvivorsHandbookItemDataBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInitItemScroll_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTabViewBase<TProxy, TData> _003C_003E4__this;

		private IReadOnlyList<TData> _003CuiDataList_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Expected Obj, but got Unknown
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTabViewBase<TProxy, TData> survivorsTabViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					survivorsTabViewBase.ItemScroll = new LoopScrollView<TProxy, TData>(survivorsTabViewBase.GetLoopScrollViewComponent(survivorsTabViewBase.GetLoopScrollComponentIndex()), (AUIBaseActor)((UActorComponent)survivorsTabViewBase.GetItem(survivorsTabViewBase.GetLoopItemIndex())).GetOwner(), survivorsTabViewBase.CreateLoopItem, isAsync: true);
					_003CuiDataList_003E5__2 = survivorsTabViewBase.GenerateItemUiDataList();
					survivorsTabViewBase.RefreshTitle(_003CuiDataList_003E5__2);
					UniTask val = survivorsTabViewBase.ItemScroll.RefreshByDataAsync(_003CuiDataList_003E5__2, keepContentPosition: false, playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitItemScroll_003Ed__17>(ref val2, ref this);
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
				int? num2 = survivorsTabViewBase.ExtraParams as int?;
				int gridIndex = 0;
				if (num2.HasValue)
				{
					int num3 = -1;
					for (int i = 0; i < _003CuiDataList_003E5__2.Count; i++)
					{
						if (_003CuiDataList_003E5__2[i].Id == num2.Value)
						{
							num3 = i;
							break;
						}
					}
					if (num3 != -1)
					{
						gridIndex = num3;
					}
				}
				survivorsTabViewBase.ItemScroll.SelectGridProxy(gridIndex);
				survivorsTabViewBase.SelectItemByIndex(gridIndex, isFromClick: false);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CuiDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CuiDataList_003E5__2 = null;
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
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsTabViewBase<TProxy, TData> _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsTabViewBase<TProxy, TData> survivorsTabViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
					{
						survivorsTabViewBase.InitSubComponents(),
						survivorsTabViewBase.InitItemScroll()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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

	protected LoopScrollView<TProxy, TData>? ItemScroll;

	protected int? CurrentItemId = -1;

	protected abstract ESurvivorsRogueItemType ItemType { get; }

	protected abstract TProxy CreateLoopItem();

	protected abstract IReadOnlyList<TData> GenerateItemUiDataList();

	protected abstract int GetLoopItemIndex();

	protected abstract int GetLoopScrollComponentIndex();

	protected virtual UniTask InitSubComponents()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected abstract void OnSelectItem(TData data, bool isFromClick);

	protected virtual void OnTriggerSequenceStartEvent()
	{
	}

	private void OnActivitySequenceEmitEvent(string name)
	{
		if (name == "Start")
		{
			OnTriggerSequenceStartEvent();
		}
	}

	protected override void AddEventListener()
	{
		EventSystem.Instance.Add<string>(EEventName.OnActivitySequenceEmitEvent, OnActivitySequenceEmitEvent);
	}

	protected override void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivitySequenceEmitEvent, (Delegate)new Action<string>(OnActivitySequenceEmitEvent));
	}

	[AsyncStateMachine(typeof(SurvivorsTabViewBase<, >._003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnShowUiTabViewFromToggle()
	{
		ItemScroll?.ResetGridController();
		UiViewSequence?.PlaySequence("Start");
	}

	protected override void OnShowUiTabViewFromView()
	{
		ItemScroll?.ResetGridController();
		UiViewSequence?.PlaySequence("Start");
	}

	[AsyncStateMachine(typeof(SurvivorsTabViewBase<, >._003CInitItemScroll_003Ed__17))]
	private UniTask InitItemScroll()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitItemScroll_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitItemScroll_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected bool OnCanClickItem(object? data, bool isForceSelected, EToggleState state)
	{
		if (data == null)
		{
			return false;
		}
		if (((TData)data).Id == CurrentItemId)
		{
			return false;
		}
		return true;
	}

	protected void OnItemClick(TData data, TProxy itemGrid)
	{
		if (data.Id != CurrentItemId)
		{
			int gridIndex = itemGrid.GridIndex;
			SelectItemByIndex(gridIndex);
		}
	}

	private void SelectItemByIndex(int gridIndex, bool isFromClick = true)
	{
		ItemScroll.SelectGridProxy(gridIndex);
		TData data = ItemScroll.TryGetCachedData(gridIndex);
		CurrentItemId = data.Id;
		if (data.IsNew == true)
		{
			SurvivorsRogueModel.Instance.SetItemClicked(ItemType, data.Id);
			data.IsNew = false;
			ItemScroll?.RefreshGridProxy(gridIndex);
		}
		OnSelectItem(data, isFromClick);
	}

	private void RefreshTitle(IReadOnlyList<TData> uiDataList)
	{
		int num = 0;
		for (int i = 0; i < uiDataList.Count; i++)
		{
			TData val = uiDataList[i];
			if (!val.LockState.HasValue || !val.LockState.Value)
			{
				num++;
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "WeaponEvolveTitle_UnlockedNum", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			num.ToString(),
			uiDataList.Count.ToString()
		}));
	}
}
