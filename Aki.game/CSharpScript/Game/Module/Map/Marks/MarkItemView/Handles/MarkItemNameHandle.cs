using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class MarkItemNameHandle : MarkItemComponentHandle<MarkNameComponent>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MarkNameComponent> _003C_003Et__builder;

		public MarkItemNameHandle _003C_003E4__this;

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
			MarkItemNameHandle markItemNameHandle = _003C_003E4__this;
			MarkNameComponent componentInternal;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (markItemNameHandle.ComponentInternal != null)
					{
						goto IL_0095;
					}
					markItemNameHandle.ComponentInternal = new MarkNameComponent();
					UniTask val = markItemNameHandle.ComponentInternal.CreateByPoolResourceIdAsync("UiItem_MarkMapName_Prefab", markItemNameHandle.Context.MarkComponentContainer);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadComponentAsync_003Ed__2>(ref val2, ref this);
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
				componentInternal = markItemNameHandle.ComponentInternal;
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

	private IMarkItemParam? Param;

	public MarkItemNameHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadComponentAsync_003Ed__2))]
	protected override UniTask<MarkNameComponent> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MarkNameComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override MarkNameComponent GetOrCreateComponent()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentInternal == null)
		{
			UniTaskExtensions.ContinueWith<MarkNameComponent>(LoadComponentAsync(), (Action<MarkNameComponent>)((MarkNameComponent _) =>
			{
				ApplyModified();
			}));
		}
		return ComponentInternal;
	}

	public void SetName(IMarkItemParam param)
	{
		Param = param;
	}

	protected override void OnApplyModified()
	{
		if (!VisibleDirty)
		{
			return;
		}
		MarkNameComponent orCreateComponent = GetOrCreateComponent();
		if (IsComponentValid(orCreateComponent))
		{
			bool visible = Visible;
			CleanVisibleDirty();
			if (Param != null)
			{
				orCreateComponent.SetNameParam(Param);
			}
			MarkItemComponentHandle<MarkNameComponent>.SetComponentActive(orCreateComponent, visible);
		}
	}
}
