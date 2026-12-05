using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorRewardBottomItem : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshProgressItem_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SpringManorRewardBottomItem _003C_003E4__this;

		public int currentProgress;

		public List<int> dataList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SpringManorRewardBottomItem springManorRewardBottomItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					UUIText? text = springManorRewardBottomItem.GetText(0);
					if (text != null)
					{
						text.SetText(currentProgress.ToString(), true);
					}
					UUISprite? sprite = springManorRewardBottomItem.GetSprite(3);
					if (sprite != null)
					{
						bool flag = currentProgress > 0;
						Nullable val = ((UUIItem)springManorRewardBottomItem.GetSprite(3)).changeColor;
						((UUIItem)sprite).SetChangeColor(flag, ref val);
					}
					float num2 = 0f;
					float num3 = 0f;
					int count = dataList.Count;
					int num4 = 0;
					for (int i = 0; i < count; i++)
					{
						int configId = dataList[i];
						Nullable scoreRewardConfigById = SpringManorConfig.Instance.GetScoreRewardConfigById(configId);
						int num5 = currentProgress;
						SpringFestivalScoreReward value = scoreRewardConfigById.Value;
						if (num5 >= value.Score)
						{
							num2 += 1f / (float)count;
						}
						else if (currentProgress > num4)
						{
							value = scoreRewardConfigById.Value;
							int score = value.Score;
							float num6 = springManorRewardBottomItem.ProgressBarWidth / (float)count - 130f;
							float num7 = (float)(currentProgress - num4) / (float)(score - num4);
							num3 = (num6 * num7 + 65f) / springManorRewardBottomItem.ProgressBarWidth;
							break;
						}
						value = scoreRewardConfigById.Value;
						num4 = value.Score;
					}
					springManorRewardBottomItem.GetSprite(4).SetFillAmount(num2 + num3);
					UniTask val2 = springManorRewardBottomItem.GiftLayout.RefreshByDataAsync(dataList);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshProgressItem_003Ed__7>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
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

	private GenericLayout<GiftItem, int>? GiftLayout;

	private float ProgressBarWidth;

	private const int REWARD_ITEM_WIDTH = 130;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUILayoutBase));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GiftLayout = new GenericLayout<GiftItem, int>(GetLayoutBase(1), CreateGiftItem);
		ProgressBarWidth = ((UUIItem)GetSprite(4)).GetWidth();
	}

	private GiftItem CreateGiftItem()
	{
		return new GiftItem
		{
			ReceiveCallback = OnReceiveCallback
		};
	}

	private void OnReceiveCallback()
	{
		Refresh();
	}

	public void Refresh()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		int currentMilestone = SpringManorModel.Instance.ActivityData.GetCurrentMilestone();
		List<int> list = new List<int>();
		foreach (SpringFestivalScoreReward scoreRewardConfig in SpringManorModel.Instance.GetScoreRewardConfigList())
		{
			SpringFestivalScoreReward current = scoreRewardConfig;
			list.Add(current.Id);
		}
		RefreshProgressItem(currentMilestone, list);
	}

	[AsyncStateMachine(typeof(_003CRefreshProgressItem_003Ed__7))]
	public UniTask RefreshProgressItem(int currentProgress, List<int> dataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshProgressItem_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.currentProgress = currentProgress;
		obj.dataList = dataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshProgressItem_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
