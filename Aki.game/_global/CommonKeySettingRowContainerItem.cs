using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class CommonKeySettingRowContainerItem : UiPanelBase, IDynamicScrollItem<KeySettingRowData>
{
	private static class EChildType
	{
		public const int Toggle = 0;

		public const int KeyTypeItem = 1;

		public const int KeySettingItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonKeySettingRowContainerItem _003C_003E4__this;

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
			CommonKeySettingRowContainerItem commonKeySettingRowContainerItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						commonKeySettingRowContainerItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true),
						commonKeySettingRowContainerItem.NewKeySettingRowKeyItem(),
						commonKeySettingRowContainerItem.NewKeySettingRowTypeItem()
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__7>(ref val2, ref this);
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
	private struct _003CNewKeySettingRowKeyItem_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonKeySettingRowContainerItem _003C_003E4__this;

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
			CommonKeySettingRowContainerItem commonKeySettingRowContainerItem = _003C_003E4__this;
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
				UUIItem? item = commonKeySettingRowContainerItem.GetItem(2);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					commonKeySettingRowContainerItem.KeySettingRowKeyItem = new CommonKeySettingRowKeyItem();
					UniTask val3 = commonKeySettingRowContainerItem.KeySettingRowKeyItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewKeySettingRowKeyItem_003Ed__11>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewKeySettingRowTypeItem_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CommonKeySettingRowContainerItem _003C_003E4__this;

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
			CommonKeySettingRowContainerItem commonKeySettingRowContainerItem = _003C_003E4__this;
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
				UUIItem? item = commonKeySettingRowContainerItem.GetItem(1);
				AActor val2 = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
				if (val2 != null)
				{
					commonKeySettingRowContainerItem.KeySettingRowTypeItem = new CommonKeySettingRowTypeItem();
					UniTask val3 = commonKeySettingRowContainerItem.KeySettingRowTypeItem.CreateThenShowByActorAsync(val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewKeySettingRowTypeItem_003Ed__12>(ref val, ref this);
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

	private CommonKeySettingRowKeyItem? KeySettingRowKeyItem;

	private CommonKeySettingRowTypeItem? KeySettingRowTypeItem;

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
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnStateChanged);
			extendToggle.OnHover.Add((Action)OnHover);
			extendToggle.OnUnHover.Add((Action)OnUnHover);
		}
		SetActive(visibility: true);
	}

	protected override void OnBeforeDestroy()
	{
		KeySettingRowData = null;
		KeySettingRowKeyItem = null;
		KeySettingRowTypeItem = null;
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Remove((Action<EToggleState>)OnStateChanged);
			extendToggle.OnHover.Remove((Action)OnHover);
			extendToggle.OnUnHover.Remove((Action)OnUnHover);
		}
	}

	[AsyncStateMachine(typeof(_003CInit_003Ed__7))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Update(KeySettingRowData data, int index)
	{
		KeySettingRowData = data;
		EInputControllerType inputControllerType = KeySettingViewModel.InputControllerType;
		switch (data.GetRowType())
		{
		case EKeySettingRowType.KeySetting:
		{
			UUIExtendToggle? extendToggle2 = GetExtendToggle(0);
			if (extendToggle2 != null)
			{
				((UUISelectableComponent)extendToggle2).SetSelfInteractive(true);
			}
			KeySettingRowKeyItem.Refresh(data, inputControllerType);
			GetItem(2).SetUIActive(true);
			GetItem(1).SetUIActive(false);
			break;
		}
		case EKeySettingRowType.KeyType:
		{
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
		SetToggleState(data.IsExpandDetail);
	}

	public void ClearItem()
	{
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

	[AsyncStateMachine(typeof(_003CNewKeySettingRowKeyItem_003Ed__11))]
	private UniTask NewKeySettingRowKeyItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewKeySettingRowKeyItem_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewKeySettingRowKeyItem_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewKeySettingRowTypeItem_003Ed__12))]
	private UniTask NewKeySettingRowTypeItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CNewKeySettingRowTypeItem_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewKeySettingRowTypeItem_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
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

	private void OnStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 0)
		{
			KeySettingRowKeyItem?.SetDetailItemVisible(visible: false);
		}
		else
		{
			KeySettingRowKeyItem?.SetDetailItemVisible(visible: true);
		}
	}

	private void OnHover()
	{
		KeySettingViewModel.HoverKey(KeySettingRowData);
	}

	private void OnUnHover()
	{
		KeySettingViewModel.UnHoverKey(KeySettingRowData);
	}
}
