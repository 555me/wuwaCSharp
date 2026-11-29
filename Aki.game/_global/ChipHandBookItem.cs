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

public class ChipHandBookItem : UiPanelBase, IDynamicScrollItem<HandBookChipDynamicData>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInit_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChipHandBookItem _003C_003E4__this;

		public UUIItem actor;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChipHandBookItem chipHandBookItem = _003C_003E4__this;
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
						goto IL_00d7;
					}
					val2 = chipHandBookItem.CreateByActorAsync(((UActorComponent)actor).GetOwner(), null, usePool: true);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val, ref this);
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
				val2 = chipHandBookItem.InitChildItem();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInit_003Ed__4>(ref val, ref this);
					return;
				}
				goto IL_00d7;
				IL_00d7:
				val.GetResult();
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
	private struct _003CInitChildItem_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChipHandBookItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChipHandBookItem chipHandBookItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					chipHandBookItem.HandBookChipToggleItem = new HandBookChipToggleItem();
					chipHandBookItem.AddChild(chipHandBookItem.HandBookChipToggleItem);
					chipHandBookItem.HandBookChipDesItem = new HandBookChipDesItem();
					chipHandBookItem.AddChild(chipHandBookItem.HandBookChipDesItem);
					UUIItem item = chipHandBookItem.GetItem(0);
					item.SetUIActive(false);
					UUIItem item2 = chipHandBookItem.GetItem(1);
					item2.SetUIActive(false);
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						chipHandBookItem.HandBookChipToggleItem.CreateByActorAsync(((UActorComponent)item).GetOwner()),
						chipHandBookItem.HandBookChipDesItem.CreateByActorAsync(((UActorComponent)item2).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitChildItem_003Ed__5>(ref val2, ref this);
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
				chipHandBookItem.HandBookChipToggleItem.BindToggleCallback(chipHandBookItem.OnToggleCallback);
				chipHandBookItem.HandBookChipDesItem.BindChildToggleCallback(chipHandBookItem.OnChildToggleCallback);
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

	private HandBookChipToggleItem? HandBookChipToggleItem;

	private HandBookChipDesItem? HandBookChipDesItem;

	private TChipToggleFunction? OnToggleCallback;

	private TChildChipToggleFunction? OnChildToggleCallback;

	[AsyncStateMachine(typeof(_003CInit_003Ed__4))]
	public UniTask Init(UUIItem actor)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CInit_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.actor = actor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInit_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitChildItem_003Ed__5))]
	private UniTask InitChildItem()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitChildItem_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitChildItem_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public AUIBaseActor? GetUsingItem(HandBookChipDynamicData data)
	{
		int? handBookChipConfigId = data.HandBookChipConfigId;
		if (handBookChipConfigId.HasValue && handBookChipConfigId.GetValueOrDefault() != 0)
		{
			AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
			return (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null);
		}
		AActor owner2 = ((UActorComponent)GetItem(0)).GetOwner();
		return (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null);
	}

	public void ClearItem()
	{
		Destroy();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	public void Update(HandBookChipDynamicData data, int gridIndex)
	{
		HandBookChipDesItem?.SetUiActive(visibility: false);
		HandBookChipToggleItem?.SetUiActive(visibility: false);
		int? handBookChipConfigId = data.HandBookChipConfigId;
		if (handBookChipConfigId.HasValue && handBookChipConfigId.GetValueOrDefault() != 0)
		{
			HandBookChipDesItem?.SetUiActive(visibility: true);
			HandBookChipDesItem?.Refresh(data.HandBookChipConfigId.Value, data.IsShowContent);
		}
		else if (data.HandBookCommonItemData != null)
		{
			HandBookChipToggleItem?.SetUiActive(visibility: true);
			HandBookChipToggleItem?.Refresh(data.HandBookCommonItemData, data.IsShowContent);
		}
	}

	public void RefreshNewState()
	{
		HandBookChipToggleItem?.RefreshNewState();
		HandBookChipDesItem?.RefreshNewState();
	}

	public void BindChildToggleCallback(TChildChipToggleFunction toggleFunction)
	{
		OnChildToggleCallback = toggleFunction;
	}

	public void BindToggleCallback(TChipToggleFunction toggleFunction)
	{
		OnToggleCallback = toggleFunction;
	}
}
