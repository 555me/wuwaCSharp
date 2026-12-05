using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.AutoPilot;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class MarkItemAutoPilotTrackHandle : MarkItemComponentHandle<MarkAutoPilotTrackComponent>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MarkAutoPilotTrackComponent> _003C_003Et__builder;

		public MarkItemAutoPilotTrackHandle _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkItemAutoPilotTrackHandle markItemAutoPilotTrackHandle = _003C_003E4__this;
			MarkAutoPilotTrackComponent componentInternal;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (markItemAutoPilotTrackHandle.ComponentInternal != null)
					{
						goto IL_0096;
					}
					markItemAutoPilotTrackHandle.ComponentInternal = new MarkAutoPilotTrackComponent();
					UniTask val = markItemAutoPilotTrackHandle.ComponentInternal.CreateByPoolResourceIdAsync(AutoPilotDefine.EAutoPilotResourceId.AutoPilotTrackMark.ToEnumString(), markItemAutoPilotTrackHandle.Context.MarkComponentContainer);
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
				goto IL_0096;
				IL_0096:
				componentInternal = markItemAutoPilotTrackHandle.ComponentInternal;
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

	public MarkItemAutoPilotTrackHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadComponentAsync_003Ed__1))]
	protected override UniTask<MarkAutoPilotTrackComponent> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MarkAutoPilotTrackComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override MarkAutoPilotTrackComponent GetOrCreateComponent()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (ComponentInternal == null)
		{
			UniTaskExtensions.ContinueWith<MarkAutoPilotTrackComponent>(LoadComponentAsync(), (Action<MarkAutoPilotTrackComponent>)((MarkAutoPilotTrackComponent _) =>
			{
				ApplyModified();
			}));
		}
		return ComponentInternal;
	}

	protected override void OnApplyModified()
	{
		if (VisibleDirty)
		{
			MarkAutoPilotTrackComponent orCreateComponent = GetOrCreateComponent();
			if (IsComponentValid(orCreateComponent))
			{
				bool visible = Visible;
				CleanVisibleDirty();
				MarkItemComponentHandle<MarkAutoPilotTrackComponent>.SetComponentActive(orCreateComponent, visible);
			}
		}
	}
}
