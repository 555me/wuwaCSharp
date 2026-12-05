using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks.View.Mission;

public class ChildStepItem : UiPanelBase
{
	private enum EChildComponent
	{
		StepDescribeText,
		StepDistanceText,
		StepSuccess,
		StepLose,
		StepStatusNode,
		Root,
		LockIcon,
		ProgressBar
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChildStepItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChildStepItem childStepItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiPanelBase)childStepItem).OnBeforeStartAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val2, ref this);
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
				childStepItem.LevelSequencePlayer = new LevelSequencePlayer(childStepItem.RootItem);
				UUIText? text = childStepItem.GetText(1);
				if (text != null)
				{
					((UUIItem)text).SetUIActive(false);
				}
				UUISprite? sprite = childStepItem.GetSprite(2);
				if (sprite != null)
				{
					((UUIItem)sprite).SetUIActive(false);
				}
				childStepItem.InitByOpenParam(childStepItem.OpenParam as ITargetDescribeAndScore);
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
	private struct _003CPlaySuccessAnim_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ChildStepItem _003C_003E4__this;

		private UUIText _003CstepTextComp_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ChildStepItem childStepItem = _003C_003E4__this;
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
				_003CstepTextComp_003E5__2 = childStepItem.GetText(0);
				if (childStepItem.TextKey != null && !StringUtils.IsBlank(childStepItem.TextKey))
				{
					CustomPromise<bool> stopPromise = new CustomPromise<bool>();
					UUISprite? sprite = childStepItem.GetSprite(2);
					if (sprite != null)
					{
						((UUIItem)sprite).SetUIActive(true);
					}
					UniTask val2 = childStepItem.LevelSequencePlayer.PlaySequenceAsync("Success", stopPromise);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySuccessAnim_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00cd;
				}
				((UUIItem)_003CstepTextComp_003E5__2).SetUIActive(false);
				goto end_IL_000e;
				IL_00cd:
				val.GetResult();
				((UUIItem)_003CstepTextComp_003E5__2).SetColor(childStepItem.GreenColor);
				childStepItem.IsComplete = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CstepTextComp_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CstepTextComp_003E5__2 = null;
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

	private LevelSequencePlayer? LevelSequencePlayer;

	private string? TextKey;

	private int RewardId;

	private readonly FColor WhiteColor = FColor.FromHex("ECE5D8FF");

	private readonly FColor GreenColor = FColor.FromHex("C9F797FF");

	private bool IsPlaySuccessAnim;

	private bool IsComplete;

	private int TargetScore;

	private double LastScore;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		UUIText text = GetText(0);
		if (string.IsNullOrEmpty(TextKey) || StringUtils.IsBlank(TextKey))
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		text.ShowTextNew(TextKey);
	}

	protected override void OnAfterShow()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		SlidingBlocksGameData gameData = SlidingBlocksModel.Instance.GameData;
		if ((int)gameData.PlayMode == 1 && ListExtensions.IndexOf<int>((IReadOnlyList<int>)gameData.ServerData.HistoryReceivedRewardIds, RewardId) >= 0)
		{
			UniTaskExtensions.Forget(PlaySuccessAnim());
		}
	}

	public void OnTick(float delta)
	{
		CheckScoreAndPlaySuccessAnim();
	}

	public void InitByOpenParam(ITargetDescribeAndScore? target)
	{
		if (target != null)
		{
			SetTextKey(target.DescribeTextKey);
			TargetScore = target.Score;
			RewardId = target.RewardId;
		}
	}

	public void SetTextKey(string textKey)
	{
		TextKey = textKey;
	}

	[AsyncStateMachine(typeof(_003CPlaySuccessAnim_003Ed__17))]
	private UniTask PlaySuccessAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySuccessAnim_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySuccessAnim_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CheckScoreAndPlaySuccessAnim()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise<bool> currentStopPromise = LevelSequencePlayer.GetCurrentStopPromise("Success");
		if (IsComplete || (currentStopPromise != null && currentStopPromise.IsPending))
		{
			return;
		}
		SlidingBlocksGameData gameData = SlidingBlocksModel.Instance.GameData;
		ETetrisPlayMode playMode = gameData.PlayMode;
		if ((int)playMode != 0)
		{
			if ((int)playMode == 1)
			{
				double score = gameData.Score;
				if (score >= (double)TargetScore && LastScore < (double)TargetScore)
				{
					UniTaskExtensions.Forget(PlaySuccessAnim());
				}
				LastScore = score;
			}
		}
		else if (gameData.Time <= 0.0)
		{
			UniTaskExtensions.Forget(PlaySuccessAnim());
		}
	}

	public ChildStepItem()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}
}
