using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpView : ActivitySubViewBase
{
	private class ENode
	{
		public const int ItemReward0 = 0;

		public const int ItemReward1 = 1;

		public const int ItemReward2 = 2;

		public const int ItemReward3 = 3;

		public const int ItemReward4 = 4;

		public const int ItemReward5 = 5;

		public const int ItemReward6 = 6;

		public const int ItemReward7 = 7;

		public const int ItemRewardIsolate = 8;

		public const int ItemTitlePanel = 9;

		public const int ItemProgressPanel = 10;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUpView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUpView totalTopUpView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					int[] rewardNodes = RewardNodes;
					foreach (int name in rewardNodes)
					{
						TotalTopUpPageRewardItem totalTopUpPageRewardItem = new TotalTopUpPageRewardItem();
						totalTopUpView.RewardPanels.Add(totalTopUpPageRewardItem);
						UUIItem? item = totalTopUpView.GetItem(name);
						AActor actor = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
						UniTask item2 = totalTopUpPageRewardItem.CreateByActorAsync(actor);
						list.Add(item2);
					}
					totalTopUpView.ProgressPanel = new TotalTopUpPageProgressPanel();
					UniTask item3 = totalTopUpView.ProgressPanel.CreateByActorAsync(((UActorComponent)totalTopUpView.GetItem(10)).GetOwner());
					list.Add(item3);
					totalTopUpView.TitlePanel = new TotalTopUpPageTitlePanel();
					UniTask item4 = totalTopUpView.TitlePanel.CreateByActorAsync(((UActorComponent)totalTopUpView.GetItem(9)).GetOwner());
					list.Add(item4);
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val2, ref this);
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
				List<TotalTopUpPageRewardItem>.Enumerator enumerator = totalTopUpView.RewardPanels.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.SetUiActive(visibility: true);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				totalTopUpView.ProgressPanel.SetUiActive(visibility: true);
				totalTopUpView.TitlePanel.SetUiActive(visibility: true);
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

	private readonly List<TotalTopUpPageRewardItem> RewardPanels = new List<TotalTopUpPageRewardItem>();

	private TotalTopUpPageProgressPanel? ProgressPanel;

	private TotalTopUpPageTitlePanel? TitlePanel;

	[StaticVariableRuleIgnore]
	private static readonly int[] RewardNodes = new int[9] { 8, 0, 1, 2, 3, 4, 5, 6, 7 };

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		if (ActivityBaseData is TotalTopUpData data)
		{
			Refresh(data);
		}
	}

	private void Refresh(TotalTopUpData data)
	{
		TotalTopUpPageViewModel pageViewModel = data.PageViewModel;
		for (int i = 0; i < RewardPanels.Count; i++)
		{
			TotalTopUpPageRewardItem totalTopUpPageRewardItem = RewardPanels[i];
			if (i < pageViewModel.RewardViewModels.Count)
			{
				TotalTopUpPageRewardViewModel totalTopUpPageRewardViewModel = pageViewModel.RewardViewModels[i];
				if (totalTopUpPageRewardViewModel != null)
				{
					totalTopUpPageRewardItem.Refresh(totalTopUpPageRewardViewModel);
				}
			}
		}
		ProgressPanel?.Refresh(pageViewModel);
	}

	protected override void OnRefreshView()
	{
		TotalTopUpUtil.Debug("TotalTopUpView刷新", default(ReadOnlySpan<(string, object)>));
		if (ActivityBaseData is TotalTopUpData data)
		{
			Refresh(data);
		}
	}

	protected override void OnTimer(float deltaTime)
	{
		if (ActivityBaseData is TotalTopUpData totalTopUpData)
		{
			double serverTime = TimeUtil.Instance.GetServerTime();
			double num = (double)totalTopUpData.EndOpenTime - serverTime;
			TitlePanel?.RefreshTime((long)num);
		}
	}
}
