using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrapDefenseBdSumBuffListItem : GridProxyAbstract<TrapDefenseBdData>
{
	private class EChildType
	{
		public const int TextureBdIcon = 0;

		public const int TextTitle = 1;

		public const int LayoutBdBuff = 2;

		public const int ItemBdBuff = 3;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdSumBuffListItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdSumBuffListItem trapDefenseBdSumBuffListItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)trapDefenseBdSumBuffListItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__10>(ref val2, ref this);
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
				UUILayoutBase layoutBase = trapDefenseBdSumBuffListItem.GetLayoutBase(2);
				UUIItem? item = trapDefenseBdSumBuffListItem.GetItem(3);
				AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				AUIBaseActor gridActor = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
				trapDefenseBdSumBuffListItem.LayoutBdBuff = new GenericLayout<TrapDefenseBdBuffItem, TrapDefenseBdBuffData>(layoutBase, trapDefenseBdSumBuffListItem.CreateItemBdBuff, gridActor);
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
	private struct _003CRefreshAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TrapDefenseBdSumBuffListItem _003C_003E4__this;

		public TrapDefenseBdData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TrapDefenseBdSumBuffListItem trapDefenseBdSumBuffListItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					trapDefenseBdSumBuffListItem.ItemData = data;
					trapDefenseBdSumBuffListItem.SetTextureByPath(data.Config.Icon, trapDefenseBdSumBuffListItem.GetTexture(0));
					UUIText? text = trapDefenseBdSumBuffListItem.GetText(1);
					if (text != null)
					{
						text.ShowTextNew(data.Config.Name);
					}
					trapDefenseBdSumBuffListItem.LastSelectBuffIndex = trapDefenseBdSumBuffListItem.LayoutBdBuff.GetSelectedGridIndex();
					UniTask val = trapDefenseBdSumBuffListItem.LayoutBdBuff.RefreshByDataAsync(data.GetBdBuffShowListForSumView(), playGridAnim: true);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__11>(ref val2, ref this);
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

	public TrapDefenseBdData ItemData;

	public GenericLayout<TrapDefenseBdBuffItem, TrapDefenseBdBuffData> LayoutBdBuff;

	public Action<TrapDefenseBdBuffData, TrapDefenseBdBuffItem> OnSelectBdBuffItemCallBack;

	public int LastSelectBuffIndex = -1;

	public bool IsFireForBuffClick;

	public Func<TrapDefenseBdBuffData, bool> OnIsShowBdBuffLockStateCallback;

	public Func<TrapDefenseBdBuffData, bool> OnIsNewTagStateCallback;

	public Func<TrapDefenseBdBuffData, TrapDefenseBdBuff> OnGetBdBuffConfig;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUILayoutBase));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__10))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__11))]
	public override UniTask RefreshAsync(TrapDefenseBdData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private TrapDefenseBdBuffItem CreateItemBdBuff()
	{
		return new TrapDefenseBdBuffItem
		{
			OnSelectBuffItemCallback = OnSelectBdBuffItem,
			OnIsShowBdBuffLockStateCallback = OnIsShowBdBuffLockStateCallback,
			OnIsNewTagStateCallback = OnIsNewTagStateCallback,
			OnGetBdBuffConfig = OnGetBdBuffConfig
		};
	}

	public override void OnSelected(bool isSelected)
	{
		if (!IsFireForBuffClick)
		{
			LayoutBdBuff.SelectGridProxy(Math.Max(LastSelectBuffIndex, 0));
		}
	}

	public override void OnDeselected(bool isSelected)
	{
		LayoutBdBuff.DeselectCurrentGridProxy();
	}

	private void OnSelectBdBuffItem(TrapDefenseBdBuffData data, TrapDefenseBdBuffItem item)
	{
		IsFireForBuffClick = true;
		ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
		OnSelectBdBuffItemCallBack?.Invoke(data, item);
		IsFireForBuffClick = false;
	}
}
