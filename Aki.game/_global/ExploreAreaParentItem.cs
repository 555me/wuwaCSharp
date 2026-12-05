using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ExploreAreaParentItem : UiPanelBase, IDynamicScrollItem<ExploreAreaViewData>
{
	private enum EChildType
	{
		CountryItem,
		AreaItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ExploreAreaParentItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ExploreAreaParentItem exploreAreaParentItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = exploreAreaParentItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__14>(ref val2, ref this);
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

	private ExploreCountryItem? ExploreCountryItem;

	private Action<ExploreCountryItem, ExploreAreaViewData, EToggleState>? OnCountrySelectedCallback;

	private Action<ExploreAreaItem, ExploreAreaViewData, bool>? OnAreaSelectedCallback;

	public ExploreAreaViewData? Data { get; private set; }

	public ExploreAreaItem? ExploreAreaItem { get; private set; }

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public AUIBaseActor GetUsingItem(ExploreAreaViewData data)
	{
		if (data.IsCountry)
		{
			AActor owner = ((UActorComponent)GetItem(0)).GetOwner();
			return (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		}
		AActor owner2 = ((UActorComponent)GetItem(1)).GetOwner();
		return (AUIBaseActor)(object)((owner2 is AUIBaseActor) ? owner2 : null);
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__14))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ExploreCountryItem = new ExploreCountryItem();
		ExploreCountryItem.Initialize(GetItem(0));
		ExploreAreaItem = new ExploreAreaItem();
		ExploreAreaItem.Initialize(GetItem(1));
	}

	private void OnCountrySelected(ExploreCountryItem exploreCountryItem, ExploreAreaViewData data, EToggleState state)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		OnCountrySelectedCallback?.Invoke(exploreCountryItem, data, state);
	}

	private void OnAreaSelected(ExploreAreaItem exploreAreaItem, ExploreAreaViewData data, bool bSelected)
	{
		OnAreaSelectedCallback?.Invoke(exploreAreaItem, data, bSelected);
	}

	public void Update(ExploreAreaViewData data, int index)
	{
		Data = data;
		bool isCountry = data.IsCountry;
		if (isCountry)
		{
			ExploreCountryItem.BindOnSelected(OnCountrySelected);
			ExploreCountryItem.BindCanExecuteChange(OnCountryItemCanExecuteChange);
			ExploreCountryItem.Refresh(data);
		}
		else
		{
			ExploreAreaItem.BindOnSelected(OnAreaSelected);
			ExploreAreaItem.BindCanExecuteChange(OnAreaItemCanExecuteChange);
			ExploreAreaItem.Refresh(data);
		}
		ExploreCountryItem.SetActive(isCountry);
		ExploreAreaItem.SetActive(!isCountry);
	}

	private bool OnCountryItemCanExecuteChange()
	{
		return true;
	}

	private bool OnAreaItemCanExecuteChange()
	{
		return true;
	}

	public void BindOnCountrySelected(Action<ExploreCountryItem, ExploreAreaViewData, EToggleState> onSelectedCallback)
	{
		OnCountrySelectedCallback = onSelectedCallback;
	}

	public void BindOnAreaSelected(Action<ExploreAreaItem, ExploreAreaViewData, bool> onSelectedCallback)
	{
		OnAreaSelectedCallback = onSelectedCallback;
	}

	public void ClearItem()
	{
		Data = null;
		ExploreCountryItem?.Destroy();
		ExploreCountryItem = null;
		ExploreAreaItem?.Destroy();
		ExploreAreaItem = null;
	}
}
