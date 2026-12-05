using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefenseUi.HeadState;

public class TowerDefenseHeadStateDynamicBatchView : UiPanelBase
{
	private enum EChildType
	{
		UIDynamicBatchMesh,
		HpContainerItem
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TowerDefenseHeadStateDynamicBatchView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TowerDefenseHeadStateDynamicBatchView towerDefenseHeadStateDynamicBatchView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					towerDefenseHeadStateDynamicBatchView.HeadStateView = new TowerDefenseHeadStateView();
					UniTask val = towerDefenseHeadStateDynamicBatchView.HeadStateView.CreateByResourceIdAsync("UiItem_TowerDefenseHP", towerDefenseHeadStateDynamicBatchView.GetItem(1));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private bool IsEnable;

	private TowerDefenseHeadStateView? HeadStateView;

	private UUIDynamicBatchMesh? DynamicBatch;

	private UUIItem? HpParentItem;

	private UUIItem? HpItem;

	private readonly Rotator ActorRotation = Rotator.Create();

	private readonly Vector HpItemWorldPos = Vector.Create();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIDynamicBatchMesh));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		IsEnable = true;
		DynamicBatch = GetDynamicBatchMesh(0);
		HpParentItem = GetItem(1);
		HpItem = HeadStateView.GetRootItem();
		Vector hpItemWorldPos = HpItemWorldPos;
		FVector uIWorldPosition = HpItem.GetUIWorldPosition();
		hpItemWorldPos.FromUeVector(ref uIWorldPosition);
		HpParentItem.SetUIActive(true);
	}

	protected override void OnBeforeDestroy()
	{
		IsEnable = false;
		if (HeadStateView != null)
		{
			HeadStateView.Destroy();
			HeadStateView = null;
		}
	}

	public bool GetIsEnable()
	{
		return IsEnable;
	}

	public void RefreshRotation(Rotator cameraRotation)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		ActorRotation.Yaw = cameraRotation.Yaw + 90f;
		ActorRotation.Roll = cameraRotation.Pitch - 90f;
		ActorRotation.Pitch = 0f;
		FHitResult val = null;
		((USceneComponent)HpParentItem).K2_SetWorldRotation(ActorRotation.ToUeRotator(), false, ref val, true);
	}

	public void AddToDynamicBatchMesh(TowerDefenseHeadStateData headStateData)
	{
		HeadStateView.Refresh(headStateData, HpItemWorldPos);
		DynamicBatch.AddContainerNode(HpItem, true);
	}

	public void ClearDynamicBatchMesh()
	{
		DynamicBatch.ClearAllGeometries();
	}
}
