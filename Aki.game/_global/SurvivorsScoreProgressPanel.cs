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

public class SurvivorsScoreProgressPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshProgressItem_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SurvivorsScoreProgressPanel _003C_003E4__this;

		public int currentProgress;

		public IReadOnlyList<SurvivorsMilestoneData> dataList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_017d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SurvivorsScoreProgressPanel survivorsScoreProgressPanel = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					survivorsScoreProgressPanel.GetText(0).SetText(currentProgress.ToString(), true);
					UUISprite sprite = survivorsScoreProgressPanel.GetSprite(3);
					bool flag = currentProgress > 0;
					Nullable val = ((UUIItem)sprite).changeColor;
					((UUIItem)sprite).SetChangeColor(flag, ref val);
					float num2 = 0f;
					float num3 = 0f;
					int count = dataList.Count;
					for (int i = 0; i < count; i++)
					{
						if (dataList[i].IsAchieved(currentProgress))
						{
							num2 += 1f / (float)count;
							continue;
						}
						int num4 = ((i > 0) ? dataList[i - 1].Goal : 0);
						if (currentProgress > num4)
						{
							int goal = dataList[i].Goal;
							float num5 = survivorsScoreProgressPanel.ProgressBarWidth / (float)count - 108f;
							float num6 = (float)(currentProgress - num4) / (float)(goal - num4);
							num3 = num5 * num6 / survivorsScoreProgressPanel.ProgressBarWidth;
						}
					}
					survivorsScoreProgressPanel.GetSprite(4).SetFillAmount(num2 + num3);
					UniTask val2 = survivorsScoreProgressPanel.ProgressLayout.RefreshByDataAsync(dataList);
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

	protected GenericLayout<SurvivorsScoreProgressItem, SurvivorsMilestoneData> ProgressLayout;

	protected float ProgressBarWidth;

	public Action? OnClickToGet;

	private const float REWARD_ITEM_WIDTH = 108f;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		ProgressLayout = new GenericLayout<SurvivorsScoreProgressItem, SurvivorsMilestoneData>((UUILayoutBase)(object)GetHorizontalLayout(1), ProgressItemProxyCreate);
		ProgressBarWidth = ((UUIItem)GetSprite(4)).GetWidth();
	}

	private SurvivorsScoreProgressItem ProgressItemProxyCreate()
	{
		return new SurvivorsScoreProgressItem
		{
			OnClickToGet = OnClickToGet
		};
	}

	[AsyncStateMachine(typeof(_003CRefreshProgressItem_003Ed__7))]
	public UniTask RefreshProgressItem(int currentProgress, IReadOnlyList<SurvivorsMilestoneData> dataList)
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
