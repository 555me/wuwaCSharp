using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public class PinballItemWeaponGridView : PinballItemGridView<PinballWeaponData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballItemWeaponGridView _003C_003E4__this;

		public PinballWeaponData data;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballItemWeaponGridView pinballItemWeaponGridView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					pinballItemWeaponGridView.Data = data;
					PinballItemDataWeapon pinballItemDataWeapon = new PinballItemDataWeapon
					{
						Type = EPinballItemType.Weapon,
						Id = data.Id,
						IncId = data.IncId,
						IsUnavailable = (data.GetIsLock() || data.RoleId > 0),
						RoleId = data.RoleId,
						IsLocked = data.GetIsLock(),
						NeedReduceBtn = data.IsSelected
					};
					UniTask val = pinballItemWeaponGridView.Apply(pinballItemDataWeapon);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__6>(ref val2, ref this);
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
				UUIExtendToggle? itemToggle = pinballItemWeaponGridView.GetItemToggle();
				if (itemToggle != null)
				{
					itemToggle.SetToggleStateForce((EToggleState)(data.IsSelected ? 1 : 0), false, false, false);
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

	protected new PinballWeaponData? Data;

	private Func<IPinballItemButtonCallback, bool>? ReduceButtonCallback;

	private Action<IPinballItemToggleCallback>? FocusListenerCallback;

	public void BindReduceButtonCallback(Func<IPinballItemButtonCallback, bool> callback)
	{
		ReduceButtonCallback = callback;
	}

	public void BindFocusListenerDelegate(Action<IPinballItemToggleCallback> callback)
	{
		FocusListenerCallback = callback;
	}

	protected override void OnStart()
	{
		base.OnStart();
		GetItemToggle().bLockStateOnSelect = true;
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__6))]
	public override UniTask RefreshAsync(PinballWeaponData data, bool isSelected, int gridIndex)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.data = data;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void Refresh(PinballWeaponData data, bool isSelected, int gridIndex)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(RefreshAsync(data, isSelected, gridIndex));
	}
}
