using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public class PinballItemSyncWeaponGridView : PinballItemView, ISyncGridProxy<IPinballItemSyncWeaponGridViewData>, ISyncGridProxy
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CApplyWithTask_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass11_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass11_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj._003C_003E4__this.Apply(obj.data);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CApplyWithTask_003Eb__0_003Ed>(ref val2, ref this);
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

		public PinballItemSyncWeaponGridView _003C_003E4__this;

		public IPinballItemDataWeapon data;

		[AsyncStateMachine(typeof(_003C_003CApplyWithTask_003Eb__0_003Ed))]
		internal UniTask _003CApplyWithTask_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CApplyWithTask_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CApplyWithTask_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	private IPinballItemSyncWeaponGridViewData? SyncGridData;

	public int GridIndex { get; set; }

	protected override void OnStart()
	{
		base.OnStart();
		GetItemToggle().bLockStateOnSelect = true;
	}

	public void Refresh(IPinballItemSyncWeaponGridViewData data)
	{
		PinballWeaponData weaponData = data.WeaponData;
		SyncGridData = data;
		RefreshToggleState(bJumpToEnd: true);
		PinballItemDataWeapon data2 = new PinballItemDataWeapon
		{
			Type = EPinballItemType.Weapon,
			Id = weaponData.Id,
			IncId = weaponData.IncId,
			IsUnavailable = !data.CanEquip,
			RoleId = weaponData.RoleId,
			IsLocked = weaponData.GetIsLock(),
			IsRecommendedWeapon = (data.CanEquip && CheckIsRecommendedWeapon(weaponData, data.RoleId))
		};
		ApplyWithTask(data2);
	}

	void ISyncGridProxy.Refresh(object data)
	{
		Refresh((IPinballItemSyncWeaponGridViewData)data);
	}

	void ISyncGridProxy.CreateByActor(AActor actor)
	{
		CreateByActor(actor);
	}

	void ISyncGridProxy.CreateThenShowByActor(AActor actor)
	{
		CreateThenShowByActor(actor);
	}

	private bool CheckIsRecommendedWeapon(PinballWeaponData weaponData, int roleId)
	{
		if (weaponData.RoleId != 0)
		{
			return false;
		}
		int roleWeaponMaxQuality = PinballModel.Instance.ActivityData.GetRoleWeaponMaxQuality(roleId);
		return weaponData.Quality == roleWeaponMaxQuality;
	}

	private void ApplyWithTask(IPinballItemDataWeapon data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass11_0();
		CS_0024_003C_003E8__locals3._003C_003E4__this = this;
		CS_0024_003C_003E8__locals3.data = data;
		UiAsyncTask task = new UiAsyncTask("PinballItemSyncWeaponGridView.Apply", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass11_0._003C_003CApplyWithTask_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass11_0._003C_003CApplyWithTask_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass11_0._003C_003CApplyWithTask_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
		UniTaskExtensions.Forget(RunAsyncTask(task));
	}

	public void RefreshToggleState(bool bJumpToEnd)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (SyncGridData != null)
		{
			EToggleState val = (EToggleState)(SyncGridData.IsSelected ? 1 : 0);
			UUIExtendToggle? itemToggle = GetItemToggle();
			if (itemToggle != null)
			{
				itemToggle.SetToggleState(val, false, false, bJumpToEnd);
			}
		}
	}

	public UUIItem? GetWeaponItemToggleRootUiItem()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? itemToggle = GetItemToggle();
		Nullable val = ((itemToggle != null) ? new Nullable(((ULGUIBehaviour)itemToggle).RootUIComp) : ((Nullable)null));
		if (!val.HasValue)
		{
			return null;
		}
		return TWeakObjectPtr<UUIItem>.op_Implicit(val.GetValueOrDefault());
	}

	public void Clear()
	{
	}
}
