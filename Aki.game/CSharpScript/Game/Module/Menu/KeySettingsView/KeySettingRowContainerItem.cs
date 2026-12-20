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

namespace CSharpScript.Game.Module.Menu.KeySettingsView;

public class KeySettingRowContainerItem : UiPanelBase, IDynamicScrollItem<KeySettingRowData>
{
	public class EChildType
	{
		public const int Toggle = 0;

		public const int KeyTypeItem = 1;

		public const int KeySettingItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KeySettingRowContainerItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KeySettingRowContainerItem keySettingRowContainerItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						keySettingRowContainerItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true),
						keySettingRowContainerItem.NewKeySettingRowTypeItem(),
						keySettingRowContainerItem.NewKeySettingRowKeyItem()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__21>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewKeySettingRowKeyItem_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KeySettingRowContainerItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KeySettingRowContainerItem keySettingRowContainerItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d2;
				}
				UUIItem? item = keySettingRowContainerItem.GetItem(2);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					keySettingRowContainerItem.KeySettingRowKeyItem = new KeySettingRowKeyItem();
					keySettingRowContainerItem.KeySettingRowKeyItem.BindOnWaitInput(keySettingRowContainerItem.OnWaitKeyInput);
					keySettingRowContainerItem.KeySettingRowKeyItem.BindHoverCallbacks(keySettingRowContainerItem.OnKeyHover, keySettingRowContainerItem.OnKeyUnHover);
					UniTask val3 = keySettingRowContainerItem.KeySettingRowKeyItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewKeySettingRowKeyItem_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_00d2;
				}
				goto end_IL_000e;
				IL_00d2:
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
	private struct _003CNewKeySettingRowTypeItem_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KeySettingRowContainerItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KeySettingRowContainerItem keySettingRowContainerItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0095;
				}
				UUIItem? item = keySettingRowContainerItem.GetItem(1);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					keySettingRowContainerItem.KeySettingRowTypeItem = new KeySettingRowTypeItem();
					UniTask val3 = keySettingRowContainerItem.KeySettingRowTypeItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewKeySettingRowTypeItem_003Ed__27>(ref val, ref this);
						return;
					}
					goto IL_0095;
				}
				goto end_IL_000e;
				IL_0095:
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

	public KeySettingRowData? KeySettingRowData;

	private KeySettingRowKeyItem? KeySettingRowKeyItem;

	private KeySettingRowTypeItem? KeySettingRowTypeItem;

	private Action<KeySettingRowData, KeySettingRowKeyItem, KeySettingRowContainerItem>? OnWaitInput;

	private Action<KeySettingRowContainerItem, EToggleState>? OnToggleStateChanged;

	private Action<KeySettingRowData?>? OnHoverCallback;

	private Action<KeySettingRowData?>? OnUnHoverCallback;

	private bool IsDualKeyRow
	{
		get
		{
			if (MenuModel.Instance.KeySettingInputControllerType == EInputControllerType.Gamepad)
			{
				return KeySettingRowData?.SubRowData != null;
			}
			return false;
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnStateChanged);
		}
		if (extendToggle != null)
		{
			extendToggle.OnHover.Add((Action)OnHover);
		}
		if (extendToggle != null)
		{
			extendToggle.OnUnHover.Add((Action)OnUnHover);
		}
		SetActive(visibility: true);
	}

	protected override void OnBeforeDestroy()
	{
		KeySettingRowData = null;
		KeySettingRowKeyItem = null;
		KeySettingRowTypeItem = null;
		OnWaitInput = null;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Remove((Action<EToggleState>)OnStateChanged);
		}
		if (extendToggle != null)
		{
			extendToggle.OnHover.Remove((Action)OnHover);
		}
		if (extendToggle != null)
		{
			extendToggle.OnUnHover.Remove((Action)OnUnHover);
		}
	}

	private void OnStateChanged(EToggleState state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		OnToggleStateChanged?.Invoke(this, state);
	}

	private void OnHover()
	{
		if (!IsDualKeyRow)
		{
			OnHoverCallback?.Invoke(KeySettingRowKeyItem?.GetActiveRowData() ?? KeySettingRowData);
		}
	}

	private void OnUnHover()
	{
		if (!IsDualKeyRow)
		{
			OnUnHoverCallback?.Invoke(KeySettingRowKeyItem?.GetActiveRowData() ?? KeySettingRowData);
		}
	}

	private void OnKeyHover(KeySettingRowData? data)
	{
		OnHoverCallback?.Invoke(data);
	}

	private void OnKeyUnHover(KeySettingRowData? data)
	{
		OnUnHoverCallback?.Invoke(data);
	}

	public void BindOnToggleStateChanged(Action<KeySettingRowContainerItem, EToggleState> onToggleStateChanged)
	{
		OnToggleStateChanged = onToggleStateChanged;
	}

	public void BindOnHover(Action<KeySettingRowData?> onHoverCallback)
	{
		OnHoverCallback = onHoverCallback;
	}

	public void BindOnUnHover(Action<KeySettingRowData?> onUnHoverCallback)
	{
		OnUnHoverCallback = onUnHoverCallback;
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__21))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClearItem()
	{
		KeySettingRowKeyItem?.ClearData();
		KeySettingRowData = null;
	}

	public void Update(KeySettingRowData data, int index)
	{
		EInputControllerType keySettingInputControllerType = MenuModel.Instance.KeySettingInputControllerType;
		KeySettingRowData = data;
		switch (data.GetRowType())
		{
		case EKeySettingRowType.KeySetting:
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
			if (extendToggle2 != null)
			{
				((UUISelectableComponent)extendToggle2).SetSelfInteractive(true);
			}
			KeySettingRowKeyItem.Refresh(data, keySettingInputControllerType);
			GetItem(2).SetUIActive(true);
			GetItem(1).SetUIActive(false);
			break;
		}
		case EKeySettingRowType.KeyType:
		{
			KeySettingRowKeyItem?.ClearData();
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			if (extendToggle != null)
			{
				((UUISelectableComponent)extendToggle).SetSelfInteractive(false);
			}
			KeySettingRowTypeItem.Refresh(data);
			GetItem(2).SetUIActive(false);
			GetItem(1).SetUIActive(true);
			break;
		}
		}
		SetSelected(bSelected: false);
		SetToggleState(data.IsExpandDetail);
	}

	[AsyncStateMachine(typeof(_003CNewKeySettingRowKeyItem_003Ed__24))]
	private UniTask NewKeySettingRowKeyItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewKeySettingRowKeyItem_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewKeySettingRowKeyItem_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnWaitKeyInput(KeySettingRowData keySettingRowData, KeySettingRowKeyItem keySettingRowKeyItem)
	{
		OnWaitInput?.Invoke(keySettingRowData, keySettingRowKeyItem, this);
	}

	public void BindOnWaitInput(Action<KeySettingRowData, KeySettingRowKeyItem, KeySettingRowContainerItem> onWaitInput)
	{
		OnWaitInput = onWaitInput;
	}

	[AsyncStateMachine(typeof(_003CNewKeySettingRowTypeItem_003Ed__27))]
	private UniTask NewKeySettingRowTypeItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewKeySettingRowTypeItem_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewKeySettingRowTypeItem_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public AUIBaseActor? GetUsingItem(KeySettingRowData data)
	{
		switch (data.GetRowType())
		{
		case EKeySettingRowType.KeyType:
		{
			AActor owner2 = ((UActorComponent)GetItem(1)).GetOwner();
			return (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null);
		}
		case EKeySettingRowType.KeySetting:
		{
			AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
			return (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
		}
		default:
			return null;
		}
	}

	public void SetSelected(bool bSelected, KeySettingRowData? selectedData = null)
	{
		KeySettingRowKeyItem?.SetSelected(bSelected, selectedData);
	}

	public void SetDetailItemVisible(bool bVisible)
	{
		KeySettingRowKeyItem?.SetDetailItemVisible(bVisible);
		SetToggleState(bVisible);
	}

	private void SetToggleState(bool bChecked)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(bChecked ? 1 : 0), false, false, false);
		}
	}
}
