using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay.Common;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks.View;

public class PrepareCountDownItem(FVectorDouble targetPosition) : CommonMarkItem(in targetPosition)
{
	private enum EViewComponent
	{
		CountDownText
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnHideAsyncImplementImplement_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PrepareCountDownItem _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PrepareCountDownItem prepareCountDownItem = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				CustomPromise<bool> currentStopPromise2;
				CustomPromise<bool> stopPromise;
				UniTask val3;
				switch (num)
				{
				default:
					if (prepareCountDownItem.SequencePlayer != null)
					{
						CustomPromise<bool> currentStopPromise = prepareCountDownItem.SequencePlayer.GetCurrentStopPromise("Start");
						if (currentStopPromise != null && currentStopPromise.IsPending)
						{
							val2 = currentStopPromise.Promise.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHideAsyncImplementImplement_003Ed__10>(ref val2, ref this);
								return;
							}
							goto IL_00a4;
						}
						goto IL_00ac;
					}
					goto end_IL_000e;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0123;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00a4:
					val2.GetResult();
					goto IL_00ac;
					IL_00ac:
					currentStopPromise2 = prepareCountDownItem.SequencePlayer.GetCurrentStopPromise("Up");
					if (currentStopPromise2 != null && currentStopPromise2.IsPending)
					{
						val2 = currentStopPromise2.Promise.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnHideAsyncImplementImplement_003Ed__10>(ref val2, ref this);
							return;
						}
						goto IL_0123;
					}
					goto IL_012b;
					IL_012b:
					stopPromise = new CustomPromise<bool>();
					val3 = prepareCountDownItem.SequencePlayer.PlaySequenceAsync("Close", stopPromise);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHideAsyncImplementImplement_003Ed__10>(ref val, ref this);
						return;
					}
					break;
					IL_0123:
					val2.GetResult();
					goto IL_012b;
				}
				val.GetResult();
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
	private struct _003COnShowAsyncImplementImplement_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PrepareCountDownItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PrepareCountDownItem prepareCountDownItem = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				}
				if (prepareCountDownItem.SequencePlayer != null)
				{
					CustomPromise<bool> currentStopPromise = prepareCountDownItem.SequencePlayer.GetCurrentStopPromise("Up");
					if (currentStopPromise != null && currentStopPromise.IsPending)
					{
						prepareCountDownItem.SequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
					}
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UniTask val2 = prepareCountDownItem.SequencePlayer.PlaySequenceAsync("Start", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnShowAsyncImplementImplement_003Ed__9>(ref val, ref this);
						return;
					}
					goto IL_00c0;
				}
				goto end_IL_000e;
				IL_00c0:
				val.GetResult();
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

	private readonly Vector TargetWorldLocation = Vector.Create();

	private readonly Vector2D TargetCoord = Vector2D.Create();

	private readonly Vector2D TempCoord = Vector2D.Create();

	private double LastSecond;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	[AsyncStateMachine(typeof(_003COnShowAsyncImplementImplement_003Ed__9))]
	protected override UniTask OnShowAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnShowAsyncImplementImplement_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnShowAsyncImplementImplement_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHideAsyncImplementImplement_003Ed__10))]
	protected override UniTask OnHideAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnHideAsyncImplementImplement_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHideAsyncImplementImplement_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void OnTick(float delta)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		SlidingBlocksGameData gameData = SlidingBlocksModel.Instance.GameData;
		Tetromino curTetromino = gameData.CurTetromino;
		if (curTetromino == null || curTetromino.GetState() != ETetrominoState.Aiming)
		{
			SetShowOrHide(bShow: false);
			return;
		}
		SetShowOrHide(bShow: true);
		double num = Math.Ceiling((double)curTetromino.RemainAimTime * TimeUtil.Instance.Millisecond);
		if (!num.Equals(LastSecond) && num <= 5.0 && SequencePlayer?.GetCurrentSequence() == null)
		{
			CustomPromise<bool> stopPromise = new CustomPromise<bool>();
			LevelSequencePlayer? sequencePlayer = SequencePlayer;
			if (sequencePlayer != null)
			{
				UniTaskExtensions.Forget(sequencePlayer.PlaySequenceAsync("Up", stopPromise));
			}
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(num.ToString(), true);
		}
		LastSecond = num;
		GetTargetCoord(curTetromino, TargetCoord);
		SlidingBlocksUtil.GetWorldLocationByCoord(TargetCoord.X, TargetCoord.Y, gameData.OriginTransform, TargetWorldLocation);
		TargetPosition.Set(TargetWorldLocation.X, TargetWorldLocation.Y, TargetWorldLocation.Z);
		base.OnTick(delta);
	}

	protected override bool ClampToEllipse(Vector2D vector, bool inFront)
	{
		return true;
	}

	private void GetTargetCoord(Tetromino tetromino, Vector2D @out)
	{
		Mino geometricCenterMino = tetromino.GeometricCenterMino;
		if (geometricCenterMino == null)
		{
			return;
		}
		tetromino.GetMinoCoordInGrid(geometricCenterMino.Coord.X, geometricCenterMino.Coord.Y, @out);
		if (@out.Y > 2.0)
		{
			return;
		}
		foreach (var (_, mino2) in tetromino.MinoDataMap)
		{
			tetromino.GetMinoCoordInGrid(mino2.Coord.X, mino2.Coord.Y, TempCoord);
			if (TempCoord.X.Equals(@out.X) && TempCoord.Y > @out.Y)
			{
				@out.Y = TempCoord.Y;
			}
		}
	}

	private void SetShowOrHide(bool bShow)
	{
		if (bShow)
		{
			if (!IsShowOrShowing)
			{
				Show();
			}
		}
		else if (!IsHideOrHiding)
		{
			Hide();
		}
	}
}
