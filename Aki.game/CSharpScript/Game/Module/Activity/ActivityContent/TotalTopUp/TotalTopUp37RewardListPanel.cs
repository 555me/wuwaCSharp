using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUp37RewardListPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TotalTopUp37RewardListPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TotalTopUp37RewardListPanel totalTopUp37RewardListPanel = _003C_003E4__this;
			try
			{
				Awaiter val3;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					for (int i = 0; i < 9; i++)
					{
						UUIItem? item = totalTopUp37RewardListPanel.GetItem(i);
						AActor val = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
						if (val != null)
						{
							TotalTopUp37RewardItem totalTopUp37RewardItem = new TotalTopUp37RewardItem();
							totalTopUp37RewardListPanel.RewardItems.Add(totalTopUp37RewardItem);
							list.Add(totalTopUp37RewardItem.CreateByActorAsync(val));
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val3, ref this);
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

	private const int ITEM_COUNT = 9;

	private readonly List<TotalTopUp37RewardItem> RewardItems = new List<TotalTopUp37RewardItem>();

	protected override void OnRegisterComponent()
	{
		List<(int, Type)> list = new List<(int, Type)>();
		for (int i = 0; i < 9; i++)
		{
			list.Add((i, typeof(UUIItem)));
		}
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

	public void Refresh(TotalTopUpPageViewModel viewModel)
	{
		List<TotalTopUpPageRewardViewModel> rewardViewModels = viewModel.RewardViewModels;
		for (int i = 0; i < RewardItems.Count; i++)
		{
			TotalTopUp37RewardItem totalTopUp37RewardItem = RewardItems[i];
			TotalTopUpPageRewardViewModel totalTopUpPageRewardViewModel = ((i + 1 < rewardViewModels.Count) ? rewardViewModels[i + 1] : null);
			if (totalTopUpPageRewardViewModel != null)
			{
				totalTopUp37RewardItem.SetUiActive(visibility: true);
				totalTopUp37RewardItem.Refresh(totalTopUpPageRewardViewModel);
			}
			else
			{
				totalTopUp37RewardItem.SetUiActive(visibility: false);
			}
		}
	}

	public void MarkPreview(int rewardId)
	{
		foreach (TotalTopUp37RewardItem rewardItem in RewardItems)
		{
			rewardItem.SetPreviewMark(rewardItem.RewardConfigId == rewardId);
		}
	}
}
