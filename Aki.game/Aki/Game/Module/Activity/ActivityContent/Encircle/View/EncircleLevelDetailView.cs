using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle.View;

public class EncircleLevelDetailView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public EncircleLevelDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			EncircleLevelDetailView encircleLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UUIItem item = encircleLevelDetailView.GetItem(6);
					encircleLevelDetailView.RewardListComponent = new ActivityRewardList<CommonItemSmallItemGrid, TItem>();
					UniTask val = UniTask.WhenAll(new UniTask[1] { encircleLevelDetailView.RewardListComponent.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()) });
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				encircleLevelDetailView.RewardListComponent.SetTitleByTextId("CollectActivity_reward");
				encircleLevelDetailView.RewardListComponent.InitGridLayout(encircleLevelDetailView.InitGridItem);
				encircleLevelDetailView.ViewSequencePlayer = new LevelSequencePlayer(encircleLevelDetailView.RootItem);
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

	private const int HELP_ID = 507;

	private IDetailArgs? Param;

	private PopupCaptionItem? CaptionItem;

	private ActivityRewardList<CommonItemSmallItemGrid, TItem>? RewardListComponent;

	private GenericLayout<EncircleLevelDetailGridView, int> DifficultyScroll;

	private int DifficultyIndex;

	private int GroupId;

	private int[]? Levels;

	private LevelSequencePlayer? ViewSequencePlayer;

	private readonly List<EncircleLevelDetailGridView> GridViews = new List<EncircleLevelDetailGridView>();

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIArtText));
		num2++;
		span[num2] = (2, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickedEnterButton));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		CaptionItem = new PopupCaptionItem(GetItem(0));
		CaptionItem.SetCloseCallBack(OnClickedCloseButton);
		CaptionItem.SetHelpCallBack(OnClickHelpBtn);
		Param = OpenParam as IDetailArgs;
		int activityId = ActivityEncircleController.Instance.ActivityId;
		GroupId = Param.GroupId;
		Levels = ActivityEncircleConfig.Instance.GetEncircleChallenges(activityId, Param.GroupId);
		DifficultyScroll = new GenericLayout<EncircleLevelDetailGridView, int>((UUILayoutBase)(object)GetVerticalLayout(2), UpdateItem);
		RefreshScroller();
	}

	private void GetCurrentDifficulty()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (Levels == null)
		{
			return;
		}
		ActivityEncircleData encircleData = ActivityEncircleController.Instance.GetEncircleData();
		if (encircleData == null)
		{
			return;
		}
		for (int i = 0; i < Levels.Length; i++)
		{
			Nullable encircleChallengeConfig = ActivityEncircleConfig.Instance.GetEncircleChallengeConfig(Levels[i]);
			EncircleChallenge value = encircleChallengeConfig.Value;
			if (value.PreId != 0)
			{
				value = encircleChallengeConfig.Value;
				if (!encircleData.CheckChallengeComplete(value.PreId))
				{
					continue;
				}
			}
			DifficultyIndex = i;
		}
	}

	protected override void OnBeforeShow()
	{
		GetCurrentDifficulty();
		Refresh();
	}

	public void Refresh(bool isSwitch = false)
	{
		RefreshDesc(isSwitch);
		RefreshReward();
		RefreshNewUnlock();
		RefreshGridHighLight();
	}

	protected override void OnBeforeDestroy()
	{
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
	}

	private void RefreshGridHighLight()
	{
		foreach (EncircleLevelDetailGridView gridView in GridViews)
		{
			int? challengeDifficulty = gridView.GetChallengeDifficulty();
			if (challengeDifficulty.HasValue && challengeDifficulty == DifficultyIndex)
			{
				gridView.SetToggleActive();
			}
		}
	}

	private void RefreshNewUnlock()
	{
		ActivityEncircleData encircleData = ActivityEncircleController.Instance.GetEncircleData();
		if (encircleData == null)
		{
			return;
		}
		int[] levels = Levels;
		foreach (int challengeId in levels)
		{
			if (encircleData != null && encircleData.CheckChallengeNewUnlock(challengeId))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Encirle_LevelUnlockTips_Text");
				encircleData.MarkChallengeNewUnlock(challengeId);
			}
		}
	}

	private void RefreshDesc(bool isSwitch = false)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		int challengeId = Levels[DifficultyIndex];
		Nullable encircleChallengeConfig = ActivityEncircleConfig.Instance.GetEncircleChallengeConfig(challengeId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(4);
		EncircleChallenge value = encircleChallengeConfig.Value;
		instance.SetLocalTextNew(text, value.LevelTitle);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(5);
		value = encircleChallengeConfig.Value;
		instance2.SetLocalTextNew(text2, value.LevelDesc);
		value = encircleChallengeConfig.Value;
		SetSpriteByPath(value.LevelIcon, GetSprite(12), setSize: false);
		UUIArtText? artText = GetArtText(1);
		if (artText != null)
		{
			artText.SetText((GroupId >= 10) ? GroupId.ToString() : ("0" + GroupId));
		}
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(DifficultyIndex == 0);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(DifficultyIndex == 1);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(DifficultyIndex == 1);
		}
		UUIItem? item4 = GetItem(12);
		if (item4 != null)
		{
			item4.SetUIActive(DifficultyIndex == 0);
		}
		if (isSwitch)
		{
			ViewSequencePlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			ViewSequencePlayer.PlayLevelSequenceByName((DifficultyIndex == 1) ? "Switch" : "Switch02");
		}
	}

	private void RefreshReward()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int challengeId = Levels[DifficultyIndex];
		EncircleChallenge value = ActivityEncircleConfig.Instance.GetEncircleChallengeConfig(challengeId).Value;
		int rewardId = value.RewardId;
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(rewardId);
		RewardListComponent.RefreshItemLayout(dropPackagePreviewItemList.ToArray());
	}

	private void RefreshScroller()
	{
		DifficultyScroll.RefreshByData(Levels);
	}

	public CommonItemSmallItemGrid InitGridItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) =>
			{
				ActivityEncircleData? encircleData = ActivityEncircleController.Instance.GetEncircleData();
				int challengeId = Levels[DifficultyIndex];
				return encircleData.CheckChallengeComplete(challengeId);
			}
		};
	}

	private EncircleLevelDetailGridView UpdateItem()
	{
		EncircleLevelDetailGridView encircleLevelDetailGridView = new EncircleLevelDetailGridView();
		GridViews.Add(encircleLevelDetailGridView);
		return encircleLevelDetailGridView;
	}

	private void OnClickedEnterButton()
	{
		if (!ActivityEncircleController.Instance.GetEncircleData().CheckPreChallengeComplete(Levels[DifficultyIndex]))
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Encirle_DifficultyLockTips_Text");
		}
		else
		{
			EncirclePlayLevelController.Instance.EnterPlay(Param.GroupId, Levels[DifficultyIndex]);
		}
	}

	private void OnClickedCloseButton()
	{
		UiManager.Instance.CloseView(EUiViewName.EncircleLevelDetailView);
	}

	public void ChangeDifficultyIndex(int value)
	{
		DifficultyIndex = value;
		Refresh(isSwitch: true);
	}

	private void OnClickHelpBtn()
	{
		HelpController.Instance.OpenHelpById(507);
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		if (closeActivities.Contains(ActivityEncircleController.Instance.ActivityId))
		{
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		}
	}
}
