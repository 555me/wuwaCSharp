using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui.Common;

public class UiSequenceOncePlayPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string sequenceType;

		public string resourceId;

		public UUIItem parentItem;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UiSequenceOncePlayPanel uiSequenceOncePlayPanel = new UiSequenceOncePlayPanel
					{
						SequenceType = sequenceType,
						DestroyPromise = new CustomPromise()
					};
					UniTaskExtensions.Forget(uiSequenceOncePlayPanel.CreateThenShowByResourceIdAsync(resourceId, parentItem));
					UniTask promise = uiSequenceOncePlayPanel.DestroyPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAsync_003Ed__7>(ref val, ref this);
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

	private UiSequencePlayer? LevelSequencePlayer;

	private string SequenceType = "Start";

	public CustomPromise? DestroyPromise;

	protected override void OnStart()
	{
		LevelSequencePlayer = new UiSequencePlayer(RootItem);
		LevelSequencePlayer.BindOnEndSequenceEvent(OnEndSequence);
	}

	private void OnEndSequence(string sequenceName)
	{
		if (sequenceName == SequenceType)
		{
			Destroy();
		}
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.PlaySequence(SequenceType);
	}

	protected override void OnBeforeDestroyImplement()
	{
		CustomPromise? destroyPromise = DestroyPromise;
		if (destroyPromise != null)
		{
			destroyPromise.SetResult();
		}
	}

	[AsyncStateMachine(typeof(_003CPlayAsync_003Ed__7))]
	public static UniTask PlayAsync(string resourceId, UUIItem parentItem, string sequenceType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.resourceId = resourceId;
		obj.parentItem = parentItem;
		obj.sequenceType = sequenceType;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
