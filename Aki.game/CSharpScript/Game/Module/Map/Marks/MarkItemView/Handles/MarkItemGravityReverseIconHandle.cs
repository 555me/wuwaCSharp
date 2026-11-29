using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class MarkItemGravityReverseIconHandle : MarkItemComponentHandle<MarkGravityReverseIconComponent>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MarkGravityReverseIconComponent> _003C_003Et__builder;

		public MarkItemGravityReverseIconHandle _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkItemGravityReverseIconHandle markItemGravityReverseIconHandle = _003C_003E4__this;
			MarkGravityReverseIconComponent componentInternal;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (markItemGravityReverseIconHandle.ComponentInternal != null)
					{
						goto IL_0095;
					}
					markItemGravityReverseIconHandle.ComponentInternal = new MarkGravityReverseIconComponent();
					UniTask val = markItemGravityReverseIconHandle.ComponentInternal.CreateByPoolResourceIdAsync("UiItem_MarkReverse", markItemGravityReverseIconHandle.Context.MarkComponentContainer);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadComponentAsync_003Ed__1>(ref val2, ref this);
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
				goto IL_0095;
				IL_0095:
				componentInternal = markItemGravityReverseIconHandle.ComponentInternal;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(componentInternal);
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

	public MarkItemGravityReverseIconHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadComponentAsync_003Ed__1))]
	protected override UniTask<MarkGravityReverseIconComponent> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MarkGravityReverseIconComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override MarkGravityReverseIconComponent GetOrCreateComponent()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentInternal == null)
		{
			UniTaskExtensions.ContinueWith<MarkGravityReverseIconComponent>(LoadComponentAsync(), (Action<MarkGravityReverseIconComponent>)((MarkGravityReverseIconComponent _) =>
			{
				//IL_0028: Unknown result type (might be due to invalid IL or missing references)
				//IL_002d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				MarkGravityReverseIconComponent? componentInternal = ComponentInternal;
				if (componentInternal != null)
				{
					UUIItem? rootItem = componentInternal.GetRootItem();
					if (rootItem != null)
					{
						FVectorDouble val = Context.MarkItem.CornerScaleVector.ToUeVector(false);
						FVector val2 = FVectorDouble.op_Implicit(ref val);
						rootItem.SetUIRelativeScale3D(ref val2);
					}
				}
				ApplyModified();
			}));
		}
		return ComponentInternal;
	}

	protected override void OnApplyModified()
	{
		if (VisibleDirty)
		{
			MarkGravityReverseIconComponent orCreateComponent = GetOrCreateComponent();
			if (IsComponentValid(orCreateComponent))
			{
				bool visible = Visible;
				CleanVisibleDirty();
				orCreateComponent.Gravity = Context.MarkItem.Gravity;
				MarkItemComponentHandle<MarkGravityReverseIconComponent>.SetComponentActive(orCreateComponent, visible);
			}
		}
	}
}
