using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class FollowShootVisionCarUnit : HudUnitBase
{
	private enum EChildType
	{
		TargetItem,
		Left,
		Right
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayCloseSequenceAsync_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FollowShootVisionCarUnit _003C_003E4__this;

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
			FollowShootVisionCarUnit followShootVisionCarUnit = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				if (followShootVisionCarUnit.LevelSequencePlayer != null)
				{
					UniTask val2 = followShootVisionCarUnit.LevelSequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseSequenceAsync_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				goto end_IL_000e;
				IL_008e:
				val.GetResult();
				if (!followShootVisionCarUnit.IsActive)
				{
					followShootVisionCarUnit.IsClosing = false;
					((UiPanelBase)followShootVisionCarUnit).SetActive(false);
				}
				end_IL_000e:;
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
	private struct _003CPlayCloseTargetSequenceAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FollowShootVisionCarUnit _003C_003E4__this;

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
			FollowShootVisionCarUnit followShootVisionCarUnit = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008e;
				}
				if (followShootVisionCarUnit.LevelSequencePlayer != null)
				{
					UniTask val2 = followShootVisionCarUnit.LevelSequencePlayer.PlaySequenceAsync("CloseL", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayCloseTargetSequenceAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_008e;
				}
				goto end_IL_000e;
				IL_008e:
				val.GetResult();
				if (!followShootVisionCarUnit.IsTargetItemActive)
				{
					UUIItem? targetItem = followShootVisionCarUnit.TargetItem;
					if (targetItem != null)
					{
						targetItem.SetUIActive(false);
					}
				}
				end_IL_000e:;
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

	private UUIItem? TargetItem;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool IsActive;

	private bool IsTargetItemActive;

	private bool IsClosing;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		TargetItem = GetItem(0);
		TargetItem.SetUIActive(false);
		IsActive = false;
		IsTargetItemActive = false;
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		TargetItem = null;
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
		base.OnBeforeDestroy();
	}

	public override void SetActive(bool active)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (!IsCreateOrCreating && active != IsActive)
		{
			IsActive = active;
			if (active)
			{
				base.SetActive(visibility: true);
				LevelSequencePlayer?.StopSequenceByKey("Close");
				LevelSequencePlayer?.PlaySequencePurely("Start");
				IsTargetItemActive = false;
				IsClosing = false;
			}
			else
			{
				SetTargetAimVisible(isVisible: false, isTargetChanged: false);
				IsClosing = true;
				LevelSequencePlayer?.StopSequenceByKey("Start");
				UniTaskExtensions.Forget(PlayCloseSequenceAsync());
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayCloseSequenceAsync_003Ed__10))]
	private UniTask PlayCloseSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseSequenceAsync_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseSequenceAsync_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SetTargetItemOffset(float x, float y)
	{
		if (TargetItem != null)
		{
			TargetItem.SetAnchorOffsetX(x);
			TargetItem.SetAnchorOffsetY(y);
		}
	}

	public void SetTargetAimVisible(bool isVisible, bool isTargetChanged)
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (IsClosing || TargetItem == null)
		{
			return;
		}
		if (IsTargetItemActive == isVisible)
		{
			if (isVisible & isTargetChanged)
			{
				LevelSequencePlayer?.PlaySequencePurely("Start_Red");
			}
			return;
		}
		IsTargetItemActive = isVisible;
		if (isVisible)
		{
			TargetItem.SetUIActive(true);
			LevelSequencePlayer?.StopSequenceByKey("CloseL");
			LevelSequencePlayer?.PlaySequencePurely("StartL");
		}
		else
		{
			LevelSequencePlayer?.StopSequenceByKey("StartL");
			UniTaskExtensions.Forget(PlayCloseTargetSequenceAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CPlayCloseTargetSequenceAsync_003Ed__13))]
	private UniTask PlayCloseTargetSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayCloseTargetSequenceAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayCloseTargetSequenceAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
