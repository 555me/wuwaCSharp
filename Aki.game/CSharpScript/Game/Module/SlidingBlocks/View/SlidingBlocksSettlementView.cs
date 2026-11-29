using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SlidingBlocks.View;

public class SlidingBlocksSettlementView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EChildType
	{
		TitleItem = 0,
		TitleText = 1,
		TitleTexture = 2,
		ContentItem = 3,
		ButtonHorizontalItem = 4,
		ButtonItem = 5,
		ToggleItem = 6,
		DoubleTip = 18,
		DoubleTipTxt = 19,
		Content = 20,
		FriendItem = 21,
		FriendGrid = 22,
		ItemTeam = 23
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CNewCubeResult_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SlidingBlocksSettlementView _003C_003E4__this;

		public int historyScore;

		public List<TItem> rewardList;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Invalid comparison between Unknown and I4
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SlidingBlocksSettlementView slidingBlocksSettlementView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c6;
				}
				SlidingBlocksGameData gameData = SlidingBlocksModel.Instance.GameData;
				if ((int)gameData.PlayMode != 2)
				{
					UUIItem item = slidingBlocksSettlementView.GetItem(20);
					slidingBlocksSettlementView.CubeResultItem = new CubeResultItem((int)Math.Floor(gameData.Score), gameData.Score > (double)historyScore, rewardList);
					UniTask val2 = slidingBlocksSettlementView.CubeResultItem.CreateThenShowByResourceIdAsync("UiItem_CubeResult", item);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CNewCubeResult_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_00c6;
				}
				goto end_IL_000e;
				IL_00c6:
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SlidingBlocksSettlementView _003C_003E4__this;

		private SlidingBlocksGameServerData _003CserverData_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SlidingBlocksSettlementView slidingBlocksSettlementView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0124;
					}
					val2 = ((UiPanelBase)slidingBlocksSettlementView).OnBeforeStartAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				slidingBlocksSettlementView.GetItem(5).SetUIActive(false);
				slidingBlocksSettlementView.GetText(1).ShowTextNew("GenericPromptTypes_3_GeneralText");
				_003CserverData_003E5__2 = SlidingBlocksModel.Instance.GameData.ServerData;
				slidingBlocksSettlementView.IsSuccess = _003CserverData_003E5__2.IsWin;
				val2 = slidingBlocksSettlementView.NewCubeResult(_003CserverData_003E5__2.HistoryScore, _003CserverData_003E5__2.RewardList);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0124;
				IL_0124:
				val.GetResult();
				slidingBlocksSettlementView.InitButtons(_003CserverData_003E5__2.InstanceId);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CserverData_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CserverData_003E5__2 = null;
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

	private CubeResultItem? CubeResultItem;

	private readonly List<RewardExploreConfirmButton> ButtonList = new List<RewardExploreConfirmButton>();

	private bool IsSuccess;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIText)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIVerticalLayout)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CNewCubeResult_003Ed__7))]
	private UniTask NewCubeResult(int historyScore, List<TItem> rewardList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CNewCubeResult_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.historyScore = historyScore;
		obj.rewardList = rewardList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CNewCubeResult_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitButtons(int instanceId)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		List<IRewardExploreConfirmButton> list = new List<IRewardExploreConfirmButton>();
		RewardExploreConfirmButtonData rewardExploreConfirmButtonData = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_ButtonTextExit_Text",
			DescriptionTextId = "GenericPromptTypes_2_GeneralText",
			DescriptionArgs = null
		};
		InstanceDungeon value = config.Value;
		rewardExploreConfirmButtonData.TimeDown = value.AutoLeaveTime * TimeUtil.Instance.InverseMillisecond;
		rewardExploreConfirmButtonData.IsTimeDownCloseView = true;
		rewardExploreConfirmButtonData.OnTimeDownOnCallback = () =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.Forget<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon());
		};
		rewardExploreConfirmButtonData.IsClickedCloseView = false;
		rewardExploreConfirmButtonData.OnClickedCallback = (int index) =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtension.Finally<bool>(InstanceDungeonEntranceController.Instance.LeaveInstanceDungeon(), (Action)(() =>
			{
				CloseMe();
			}));
		};
		RewardExploreConfirmButtonData item = rewardExploreConfirmButtonData;
		list.Add(item);
		RewardExploreConfirmButtonData item2 = new RewardExploreConfirmButtonData
		{
			ButtonTextId = "Text_ChallengeAgain_Text",
			DescriptionTextId = null,
			DescriptionArgs = null,
			IsTimeDownCloseView = false,
			IsClickedCloseView = false,
			OnClickedCallback = (int index) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				UniTaskExtension.Finally<bool>(InstanceDungeonEntranceController.Instance.RestartInstanceDungeon(), (Action)(() =>
				{
					CloseMe();
				}));
			}
		};
		list.Add(item2);
		if (list == null || list == null || list.Count <= 0)
		{
			return;
		}
		int num = 0;
		foreach (IRewardExploreConfirmButton item3 in list)
		{
			NewButton(item3, num);
			num++;
		}
	}

	private RewardExploreConfirmButton NewButton(IRewardExploreConfirmButton buttonData, int buttonIndex)
	{
		UUIItem item = GetItem(5);
		UUIItem item2 = GetItem(4);
		RewardExploreConfirmButton rewardExploreConfirmButton = new RewardExploreConfirmButton(LguiUtil.Instance.DuplicateActor(((UActorComponent)item).GetOwner(), (USceneComponent?)(object)item2), buttonIndex);
		rewardExploreConfirmButton.Refresh(buttonData);
		rewardExploreConfirmButton.SetActive(visibility: true);
		ButtonList.Add(rewardExploreConfirmButton);
		return rewardExploreConfirmButton;
	}

	protected override void OnAfterShow()
	{
	}

	protected override void OnAfterPlayStartSequence()
	{
		UiViewSequence.PlaySequence(IsSuccess ? "Success" : "Fail", blockClick: true);
	}

	protected override void OnBeforeDestroy()
	{
	}
}
