using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ActivityTurntableToggleGroupItem : GridProxyAbstract<int>
{
	private class EToggleGroupComponents
	{
		public const int ToggleNormal = 0;

		public const int ToggleDisable = 1;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityTurntableToggleGroupItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityTurntableToggleGroupItem activityTurntableToggleGroupItem = _003C_003E4__this;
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
						goto IL_0134;
					}
					UUIItem item = activityTurntableToggleGroupItem.GetItem(0);
					activityTurntableToggleGroupItem.ToggleNormal = new ActivityTurntableToggleItem();
					val2 = activityTurntableToggleGroupItem.ToggleNormal.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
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
				activityTurntableToggleGroupItem.ToggleNormal.ToggleCallBack = activityTurntableToggleGroupItem.ToggleCallBack;
				activityTurntableToggleGroupItem.ToggleNormal.CanToggleExecuteChange = activityTurntableToggleGroupItem.CanToggleExecuteChange;
				UUIItem item2 = activityTurntableToggleGroupItem.GetItem(1);
				activityTurntableToggleGroupItem.ToggleDisable = new ActivityTurntableToggleItem();
				val2 = activityTurntableToggleGroupItem.ToggleDisable.CreateThenShowByActorAsync(((UActorComponent)item2).GetOwner());
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val, ref this);
					return;
				}
				goto IL_0134;
				IL_0134:
				val.GetResult();
				activityTurntableToggleGroupItem.ToggleDisable.ToggleCallBack = activityTurntableToggleGroupItem.ToggleCallBack;
				activityTurntableToggleGroupItem.ToggleDisable.CanToggleExecuteChange = activityTurntableToggleGroupItem.CanToggleExecuteChange;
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

	private ActivityTurntableToggleItem? ToggleNormal;

	private ActivityTurntableToggleItem? ToggleDisable;

	private ActivityTurntableToggleItem? CurrentToggle;

	public Func<int, bool>? CanToggleExecuteChange;

	public Action<int, bool>? ToggleCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		SetToggleDisable(isDisable: false);
	}

	public void SetToggleDisable(bool isDisable)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		Nullable toggleState = GetToggleState();
		CurrentToggle = (isDisable ? ToggleDisable : ToggleNormal);
		if (toggleState.HasValue)
		{
			CurrentToggle.SetToggleState((int)toggleState.Value == 1);
		}
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!isDisable);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(isDisable);
		}
	}

	public override void Refresh(int roundId, bool isSelected, int gridIndex)
	{
		ToggleNormal.Refresh(roundId);
		ToggleDisable.Refresh(roundId);
	}

	public Nullable GetToggleState()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		return CurrentToggle?.GetToggleState();
	}

	public void SetToggleState(bool bSelectOn, bool bFireEvent = false)
	{
		CurrentToggle?.SetToggleState(bSelectOn, bFireEvent);
	}
}
