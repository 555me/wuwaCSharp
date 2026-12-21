using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;

public class DiceGameNpcMarkItemTrackHandle : MarkItemTrackHandle
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadComponentAsync_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<MarkTrackComponent> _003C_003Et__builder;

		public DiceGameNpcMarkItemTrackHandle _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameNpcMarkItemTrackHandle diceGameNpcMarkItemTrackHandle = _003C_003E4__this;
			MarkTrackComponent componentInternal;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (diceGameNpcMarkItemTrackHandle.ComponentInternal != null)
					{
						goto IL_00cc;
					}
					diceGameNpcMarkItemTrackHandle.ComponentInternal = new MarkTrackComponent
					{
						MapType = diceGameNpcMarkItemTrackHandle.Context.MarkItem.MapType,
						TrackFxScale = diceGameNpcMarkItemTrackHandle.Context.MarkItem.TrackFxScale
					};
					UniTask val = diceGameNpcMarkItemTrackHandle.ComponentInternal.CreateByPoolResourceIdAsync("UiItem_MarkTrackNia_Prefab", diceGameNpcMarkItemTrackHandle.Context.MarkRootItem);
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
				goto IL_00cc;
				IL_00cc:
				componentInternal = diceGameNpcMarkItemTrackHandle.ComponentInternal;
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

	public DiceGameNpcMarkItemTrackHandle(IMarkItemComponentContext context)
		: base(context)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadComponentAsync_003Ed__1))]
	protected override UniTask<MarkTrackComponent> LoadComponentAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadComponentAsync_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<MarkTrackComponent>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadComponentAsync_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
