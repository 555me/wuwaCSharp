using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Level;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Settlement;

public class PinballSettleProgressRewardView : UiPanelBase
{
	private enum EComponent
	{
		TextScore,
		ProgressOne,
		ProgressTwo,
		ProgressRewardItemOne,
		ProgressRewardItemTwo,
		ProgressRewardItemThree
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PinballSettleProgressRewardView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PinballSettleProgressRewardView pinballSettleProgressRewardView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					PinballLevelInfoScoreItem pinballLevelInfoScoreItem = new PinballLevelInfoScoreItem();
					pinballSettleProgressRewardView.Items.Add(pinballLevelInfoScoreItem);
					PinballLevelInfoScoreItem pinballLevelInfoScoreItem2 = new PinballLevelInfoScoreItem();
					pinballSettleProgressRewardView.Items.Add(pinballLevelInfoScoreItem2);
					PinballLevelInfoScoreItem pinballLevelInfoScoreItem3 = new PinballLevelInfoScoreItem();
					pinballSettleProgressRewardView.Items.Add(pinballLevelInfoScoreItem3);
					UniTask val = UniTask.WhenAll(new UniTask[3]
					{
						pinballLevelInfoScoreItem.CreateThenShowByActorAsync(((UActorComponent)pinballSettleProgressRewardView.GetItem(3)).GetOwner()),
						pinballLevelInfoScoreItem2.CreateThenShowByActorAsync(((UActorComponent)pinballSettleProgressRewardView.GetItem(4)).GetOwner()),
						pinballLevelInfoScoreItem3.CreateThenShowByActorAsync(((UActorComponent)pinballSettleProgressRewardView.GetItem(5)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val2, ref this);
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

	private readonly List<PinballLevelInfoScoreItem> Items = new List<PinballLevelInfoScoreItem>();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ShowProgressRewardList(int progress, int[] progressList, int[] scoreLevelDropId)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(0), "Pinball_BattleSettlement_Score", new _003C_003Ez__ReadOnlySingleElementList<object>(progress));
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			sprite.SetFillAmount((progress < progressList[0]) ? 0f : ((float)(progress - progressList[0]) / (float)(progressList[1] - progressList[0])));
		}
		UUISprite? sprite2 = GetSprite(2);
		if (sprite2 != null)
		{
			sprite2.SetFillAmount((progress < progressList[1]) ? 0f : ((float)(progress - progressList[1]) / (float)(progressList[2] - progressList[1])));
		}
		for (int i = 0; i < Items.Count; i++)
		{
			PinballLevelScoreData data = new PinballLevelScoreData
			{
				CurScore = progress,
				ConfigScore = progressList[i],
				ConfigDropId = scoreLevelDropId[i]
			};
			Items[i].Refresh(data);
		}
	}
}
