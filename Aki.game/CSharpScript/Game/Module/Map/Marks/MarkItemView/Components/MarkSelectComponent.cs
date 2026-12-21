using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;

public class MarkSelectComponent : MarkPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySequenceAndSetActive_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MarkSelectComponent _003C_003E4__this;

		public bool visibility;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MarkSelectComponent markSelectComponent = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cd;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_014b;
				}
				if (markSelectComponent.LastVisibility != visibility)
				{
					markSelectComponent.LastVisibility = visibility;
					UniTask val2;
					if (markSelectComponent.LastVisibility)
					{
						markSelectComponent.RootItem.SetUIActive(markSelectComponent.LastVisibility);
						val2 = markSelectComponent.LevelSequencePlayer.PlaySequenceAsync(markSelectComponent.GetSelectSequenceName(), new CustomPromise<bool>());
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAndSetActive_003Ed__7>(ref val, ref this);
							return;
						}
						goto IL_00cd;
					}
					val2 = markSelectComponent.LevelSequencePlayer.PlaySequenceAsync(markSelectComponent.GetUnSelectSequenceName(), new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAndSetActive_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_014b;
				}
				result = true;
				goto end_IL_000e;
				IL_00cd:
				val.GetResult();
				goto IL_0177;
				IL_0177:
				result = true;
				goto end_IL_000e;
				IL_014b:
				val.GetResult();
				UUIItem? rootItem = markSelectComponent.RootItem;
				if (rootItem != null && ((UnrealObject)rootItem).IsValid())
				{
					markSelectComponent.RootItem.SetUIActive(markSelectComponent.LastVisibility);
				}
				goto IL_0177;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected bool LastVisibility;

	protected virtual string GetSelectSequenceName()
	{
		return "xuanzhong";
	}

	protected virtual string GetUnSelectSequenceName()
	{
		return "Close";
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	public override void SetActive(bool visibility)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		PlaySequenceAndSetActive(visibility);
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceAndSetActive_003Ed__7))]
	protected UniTask<bool> PlaySequenceAndSetActive(bool visibility)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceAndSetActive_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.visibility = visibility;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceAndSetActive_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
