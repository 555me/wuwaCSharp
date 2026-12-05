using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingDevelopBottomGrid : GridProxyAbstract<TrapDefenseBuildingSlotData>
{
	private class EGrid
	{
		public const int Item = 0;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBuildingDevelopBottomGrid _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBuildingDevelopBottomGrid trapDefenseBuildingDevelopBottomGrid = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					trapDefenseBuildingDevelopBottomGrid.DataItem = new TrapDefenseBuildingDevelopBottomInfoItem();
					trapDefenseBuildingDevelopBottomGrid.DataItem.OnClickCb = trapDefenseBuildingDevelopBottomGrid.OnClickCb;
					trapDefenseBuildingDevelopBottomGrid.DataItem.CanExecuteChangeCb = trapDefenseBuildingDevelopBottomGrid.CanExecuteChangeCb;
					UniTask val = trapDefenseBuildingDevelopBottomGrid.DataItem.CreateThenShowByActorAsync(((UActorComponent)trapDefenseBuildingDevelopBottomGrid.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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

	public Action<TrapDefenseBuildingSlotData>? OnClickCb;

	public Func<TrapDefenseBuildingSlotData, bool>? CanExecuteChangeCb;

	protected TrapDefenseBuildingSlotData? Data;

	protected TrapDefenseBuildingDevelopBottomInfoItem? DataItem;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		DataItem = null;
	}

	public override void Refresh(TrapDefenseBuildingSlotData data, bool isSelected, int gridIndex)
	{
		Data = data;
		UpdateData();
	}

	public void UpdateData()
	{
		DataItem.Refresh(Data);
	}

	public override void OnSelected(bool fireEvent)
	{
		DataItem?.SetSelected(isSelected: true);
		if (fireEvent)
		{
			OnClickCb?.Invoke(Data);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		DataItem?.SetSelected(isSelected: false);
	}

	public TrapDefenseBuildingDevelopBottomInfoItem GetDataItem()
	{
		return DataItem;
	}
}
