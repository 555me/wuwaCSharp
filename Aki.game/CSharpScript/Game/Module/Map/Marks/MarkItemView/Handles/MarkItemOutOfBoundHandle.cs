using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class MarkItemOutOfBoundHandle : MarkItemComponentHandle<MarkOutOfBoundComponent>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MarkOutOfBoundComponent> _003C_003Et__builder;

		public MarkItemOutOfBoundHandle _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkItemOutOfBoundHandle markItemOutOfBoundHandle = _003C_003E4__this;
			MarkOutOfBoundComponent componentInternal;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				}
				if (markItemOutOfBoundHandle.ComponentInternal == null)
				{
					markItemOutOfBoundHandle.ComponentInternal = new MarkOutOfBoundComponent();
					UniTask val2 = markItemOutOfBoundHandle.ComponentInternal.CreateByPoolResourceIdAsync("UiItem_MarkOut_Prefab", markItemOutOfBoundHandle.Context.MarkComponentContainer);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadComponentAsync_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_009a;
				}
				componentInternal = markItemOutOfBoundHandle.ComponentInternal;
				goto end_IL_000e;
				IL_009a:
				val.GetResult();
				componentInternal = markItemOutOfBoundHandle.ComponentInternal;
				end_IL_000e:;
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

	public MarkItemOutOfBoundHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadComponentAsync_003Ed__1))]
	protected override UniTask<MarkOutOfBoundComponent> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MarkOutOfBoundComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override MarkOutOfBoundComponent GetOrCreateComponent()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentInternal == null)
		{
			UniTaskExtensions.ContinueWith<MarkOutOfBoundComponent>(LoadComponentAsync(), (Action<MarkOutOfBoundComponent>)((MarkOutOfBoundComponent _) =>
			{
				ApplyModified();
			}));
		}
		return ComponentInternal;
	}

	protected override void OnApplyModified()
	{
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem markItem = Context.MarkItem;
		bool isOutOfBoundDirectionDirty = markItem.IsOutOfBoundDirectionDirty;
		if (!isOutOfBoundDirectionDirty && !VisibleDirty)
		{
			return;
		}
		MarkOutOfBoundComponent orCreateComponent = GetOrCreateComponent();
		if (IsComponentValid(orCreateComponent))
		{
			if (isOutOfBoundDirectionDirty)
			{
				Vector uiPosition = markItem.UiPosition;
				Vector2D val = Vector2D.Create(uiPosition.X, uiPosition.Y);
				Vector2D outOfBoundDirection = markItem.OutOfBoundDirection;
				val.SubtractionEqual(outOfBoundDirection);
				orCreateComponent.SetOutOfBoundDirection(val);
				markItem.IsOutOfBoundDirectionDirty = false;
			}
			if (VisibleDirty)
			{
				bool visible = Visible;
				CleanVisibleDirty();
				MarkItemComponentHandle<MarkOutOfBoundComponent>.SetComponentActive(orCreateComponent, visible);
			}
		}
	}
}
