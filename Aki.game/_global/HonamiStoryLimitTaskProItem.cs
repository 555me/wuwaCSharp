using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class HonamiStoryLimitTaskProItem : UiPanelBase
{
	private enum EComponent
	{
		TxtScore,
		SprBarFill,
		PnlPointRewardLayout,
		PnlPointReward
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HonamiStoryLimitTaskProItem _003C_003E4__this;

		public int currentProgress;

		public List<HonamiStoryScoreRewardData> dataList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HonamiStoryLimitTaskProItem honamiStoryLimitTaskProItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					honamiStoryLimitTaskProItem.GetText(0).SetText(currentProgress.ToString(), true);
					int count = dataList.Count;
					float width = ((UUIItem)honamiStoryLimitTaskProItem.GetSprite(1)).GetWidth();
					float num2 = 410f / width;
					float num3 = (1f - num2) / (float)count;
					float num4 = num2 + num3;
					int score = dataList[0].Score;
					float num5;
					if (currentProgress <= score)
					{
						num5 = num4 * ((float)currentProgress / (float)score);
					}
					else
					{
						num5 = num4;
						int num6 = score;
						for (int i = 1; i < count; i++)
						{
							if (currentProgress >= dataList[i].Score)
							{
								num5 += num3;
								num6 = dataList[i].Score;
								continue;
							}
							int score2 = dataList[i].Score;
							float num7 = (float)(currentProgress - num6) / (float)(score2 - num6);
							num5 += num3 * num7;
							break;
						}
					}
					honamiStoryLimitTaskProItem.GetSprite(1).SetFillAmount(num5);
					UniTask val = honamiStoryLimitTaskProItem.ProgressLayout.RefreshByDataAsync(dataList);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshAsync_003Ed__7>(ref val2, ref this);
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

	private const float FIRST_OFFSET = 410f;

	private GenericLayout<HonamiStoryLimitTaskScoreItem, HonamiStoryScoreRewardData> ProgressLayout;

	public Action? OnClickToGet;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		ProgressLayout = new GenericLayout<HonamiStoryLimitTaskScoreItem, HonamiStoryScoreRewardData>((UUILayoutBase)(object)GetHorizontalLayout(2), InitScoreItem, (AUIBaseActor)((UActorComponent)GetItem(3)).GetOwner());
	}

	private HonamiStoryLimitTaskScoreItem InitScoreItem()
	{
		return new HonamiStoryLimitTaskScoreItem
		{
			OnClickToGet = OnClickToGet
		};
	}

	[AsyncStateMachine(typeof(_003CRefreshAsync_003Ed__7))]
	public UniTask RefreshAsync(int currentProgress, List<HonamiStoryScoreRewardData> dataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.currentProgress = currentProgress;
		obj.dataList = dataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
