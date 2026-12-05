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

public class FloroRanchMilestoneItem : UiPanelBase
{
	private class EComponent
	{
		public const int TxtProgress = 0;

		public const int ProgressLayout = 1;

		public const int ProgressItem = 2;

		public const int DotStart = 3;

		public const int BarProgress = 4;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshProgressItem_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchMilestoneItem _003C_003E4__this;

		public float currentProgress;

		public List<FloroRanchMilestoneData> dataList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchMilestoneItem floroRanchMilestoneItem = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					floroRanchMilestoneItem.GetText(0).SetText(currentProgress.ToString(), true);
					UUISprite? sprite = floroRanchMilestoneItem.GetSprite(3);
					bool flag = currentProgress > 0f;
					Nullable val = ((UUIItem)floroRanchMilestoneItem.GetSprite(3)).changeColor;
					((UUIItem)sprite).SetChangeColor(flag, ref val);
					float num2 = 0f;
					float num3 = 0f;
					int count = dataList.Count;
					for (int i = 0; i < count; i++)
					{
						if (dataList[i].IsFinished)
						{
							num2 += 1f / (float)count;
							continue;
						}
						int num4 = ((i > 0) ? dataList[i - 1].Goal : 0);
						if (!(currentProgress <= (float)num4))
						{
							int goal = dataList[i].Goal;
							float num5 = floroRanchMilestoneItem.ProgressBarWidth / (float)count - 108f;
							float num6 = (currentProgress - (float)num4) / (float)(goal - num4);
							num3 = num5 * num6 / floroRanchMilestoneItem.ProgressBarWidth;
						}
					}
					floroRanchMilestoneItem.GetSprite(4).SetFillAmount(num2 + num3);
					UniTask val2 = floroRanchMilestoneItem.ProgressLayout.RefreshByDataAsync(dataList);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshProgressItem_003Ed__8>(ref val3, ref this);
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

	protected GenericLayout<FloroRanchMilestoneRewardItem, FloroRanchMilestoneData> ProgressLayout;

	protected float ProgressBarWidth;

	public Action? OnClickToGet;

	private const float REWARD_ITEM_WIDTH = 108f;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ProgressLayout = new GenericLayout<FloroRanchMilestoneRewardItem, FloroRanchMilestoneData>((UUILayoutBase)(object)GetHorizontalLayout(1), ProgressItemProxyCreate);
		ProgressBarWidth = ((UUIItem)GetSprite(4)).GetWidth();
	}

	private FloroRanchMilestoneRewardItem ProgressItemProxyCreate()
	{
		return new FloroRanchMilestoneRewardItem
		{
			OnClickToGet = OnClickToGet
		};
	}

	[AsyncStateMachine(typeof(_003CRefreshProgressItem_003Ed__8))]
	public UniTask RefreshProgressItem(float currentProgress, List<FloroRanchMilestoneData> dataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshProgressItem_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.currentProgress = currentProgress;
		obj.dataList = dataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshProgressItem_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
