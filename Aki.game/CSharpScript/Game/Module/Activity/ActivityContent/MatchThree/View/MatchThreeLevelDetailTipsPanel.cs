using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;

public class MatchThreeLevelDetailTipsPanel : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeLevelDetailTipsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeLevelDetailTipsPanel matchThreeLevelDetailTipsPanel = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = matchThreeLevelDetailTipsPanel.GetScrollViewWithScrollbar(7);
					Func<CommonItemSmallItemGrid> gridProxyCreateFunction = matchThreeLevelDetailTipsPanel.CreateRewardItem;
					UUIItem? item = matchThreeLevelDetailTipsPanel.GetItem(8);
					AActor obj = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					matchThreeLevelDetailTipsPanel.RewardScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null));
					val = UniTask.CompletedTask.GetAwaiter();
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

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScroll;

	private Action? ConfirmCallback;

	private Action? LevelDetailCallback;

	private ActivityMatchThreeData? ActivityData;

	private int CurrentLevelId;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(OnClickConfirm));
		num++;
		span2[num] = (6, new Action(OnClickLevelDetail));
		BtnBindInfo = list2;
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

	public void SetConfirmCallback(Action callback)
	{
		ConfirmCallback = callback;
	}

	public void SetLevelDetailCallback(Action callback)
	{
		LevelDetailCallback = callback;
	}

	public void Refresh(MatchThreeLevelDetailViewModel viewModel, ActivityMatchThreeData activityData)
	{
		ActivityData = activityData;
		CurrentLevelId = viewModel.CurrentLevelId;
		Nullable levelConfig = activityData.GetLevelConfig(CurrentLevelId);
		bool isEndless = viewModel.ChapterData.IsEndless;
		RefreshTitleBg(isEndless);
		RefreshLevelInfo(levelConfig, CurrentLevelId);
		RefreshReward(levelConfig);
		RefreshChallengeButton(viewModel, activityData, isEndless);
	}

	private void RefreshLevelInfo(Nullable levelConfig, int levelId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		ActivityMatchThreeConfig instance = ActivityMatchThreeConfig.Instance;
		string content = (levelConfig.HasValue ? instance.BuildLevelDetailTitle(levelConfig.Value) : string.Empty);
		SetInfoText(GetText(0), content);
		RefreshLevelDesc(levelConfig);
		RefreshTargetText(levelConfig, levelId);
		RefreshEnvironmentText(levelId);
		UUIButtonComponent? button = GetButton(6);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(ActivityMatchThreeConfig.Instance.HasLevelEnvironments(levelId));
			}
		}
	}

	private void RefreshLevelDesc(Nullable levelConfig)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(11);
		if (text != null)
		{
			object obj;
			if (!levelConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				MatchThreeLevel valueOrDefault = levelConfig.GetValueOrDefault();
				obj = valueOrDefault.Description;
			}
			string text2 = (string)obj;
			if (string.IsNullOrEmpty(text2))
			{
				((UUIItem)text).SetUIActive(true);
			}
			else
			{
				LguiUtil.Instance.TrySetLocalTextNew(text, text2);
			}
		}
	}

	private void RefreshTargetText(Nullable levelConfig, int levelId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(4);
		if (text == null)
		{
			return;
		}
		if (levelConfig.HasValue)
		{
			MatchThreeLevel valueOrDefault = levelConfig.GetValueOrDefault();
			if (valueOrDefault.EndLess)
			{
				((UUIItem)text).SetUIActive(true);
				LguiUtil.Instance.TrySetLocalTextNew(text, "MatchThree_StageGoal_Endless");
				return;
			}
		}
		Nullable gameplayConfig = ActivityMatchThreeConfig.Instance.GetGameplayConfig(levelId);
		if (gameplayConfig.HasValue)
		{
			MatchThreeGameplay value = gameplayConfig.Value;
			if (value.GoalLength > 0)
			{
				ActivityMatchThreeConfig instance = ActivityMatchThreeConfig.Instance;
				value = gameplayConfig.Value;
				Nullable goalConfig = instance.GetGoalConfig(value.Goal(0));
				if (!goalConfig.HasValue)
				{
					((UUIItem)text).SetUIActive(false);
					return;
				}
				MatchThreeGoal value2 = goalConfig.Value;
				string condDesc = value2.CondDesc;
				if (string.IsNullOrEmpty(condDesc) || value2.ParamsLength <= 0)
				{
					((UUIItem)text).SetUIActive(false);
					return;
				}
				((UUIItem)text).SetUIActive(true);
				EGoalCondType condType = (EGoalCondType)value2.CondType;
				if ((uint)(condType - 2) <= 1u)
				{
					LguiUtil.Instance.TrySetLocalTextNew(text, condDesc, new _003C_003Ez__ReadOnlyArray<object>(new object[2]
					{
						value2.Params(0),
						ActivityMatchThreeConfig.Instance.GetGoalPieceDisplayName(value2)
					}));
				}
				else
				{
					LguiUtil.Instance.TrySetLocalTextNew(text, condDesc, new _003C_003Ez__ReadOnlySingleElementList<object>(value2.Params(0)));
				}
				return;
			}
		}
		((UUIItem)text).SetUIActive(false);
	}

	private void RefreshEnvironmentText(int levelId)
	{
		UUIText text = GetText(5);
		if (text != null)
		{
			string levelEnvironmentDescTextId = ActivityMatchThreeConfig.Instance.GetLevelEnvironmentDescTextId(levelId);
			if (string.IsNullOrEmpty(levelEnvironmentDescTextId))
			{
				LguiUtil.Instance.TrySetLocalTextNew(text, "Weather_NoEffect");
			}
			else
			{
				LguiUtil.Instance.TrySetLocalTextNew(text, levelEnvironmentDescTextId);
			}
		}
	}

	private static void SetInfoText(UUIText? text, string content)
	{
		if (text != null)
		{
			bool flag = !string.IsNullOrEmpty(content);
			((UUIItem)text).SetUIActive(flag);
			if (flag)
			{
				text.SetText(content, true);
			}
		}
	}

	private void RefreshReward(Nullable levelConfig)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		int num;
		if (!levelConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			MatchThreeLevel valueOrDefault = levelConfig.GetValueOrDefault();
			num = valueOrDefault.RewardDrop;
		}
		int num2 = num;
		List<TItem> list = ((num2 > 0) ? RewardConfig.Instance.GetDropPackagePreviewItemList(num2) : new List<TItem>());
		RewardScroll?.RefreshByData(list);
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(7);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(list.Count > 0);
			}
		}
	}

	private void RefreshChallengeButton(MatchThreeLevelDetailViewModel viewModel, ActivityMatchThreeData activityData, bool isEndless)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !isEndless && viewModel.DifficultyIndex > 0 && !activityData.CheckChallengeComplete(viewModel.ChapterData.NormalLevelId);
		UUIButtonComponent? button = GetButton(9);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!flag);
			}
		}
		UUIItem item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			RefreshHardLockTipText(item);
		}
	}

	private static void RefreshHardLockTipText(UUIItem? lockPanel)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (lockPanel == null)
		{
			return;
		}
		AActor owner = ((UActorComponent)lockPanel).GetOwner();
		if (owner == null)
		{
			return;
		}
		TArray<UActorComponent> componentsInChildren = ULGUIBPLibrary.GetComponentsInChildren(owner, TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()), true);
		for (int i = 0; i < componentsInChildren.Num(); i++)
		{
			UActorComponent val = componentsInChildren.Get(i);
			UUIText val2 = (UUIText)(object)((val is UUIText) ? val : null);
			if (val2 != null)
			{
				LguiUtil.Instance.TrySetLocalTextNew(val2, "Tetristext_14");
			}
		}
	}

	private void RefreshTitleBg(bool isEndless)
	{
		string path = (isEndless ? "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity37/Match3Game/LevelDetail/SP_InfoTitleBg2.SP_InfoTitleBg2" : "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity37/Match3Game/LevelDetail/SP_InfoTitleBg1.SP_InfoTitleBg1");
		UUISprite sprite = GetSprite(2);
		if (sprite != null)
		{
			SetSpriteByPath(path, sprite, setSize: false);
		}
		UUISprite sprite2 = GetSprite(3);
		if (sprite2 != null)
		{
			SetSpriteByPath(path, sprite2, setSize: false);
		}
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = OnShowRewardReceived
		};
	}

	private bool OnShowRewardReceived(TItem _)
	{
		if (ActivityData != null && CurrentLevelId > 0)
		{
			return ActivityData.CheckChallengeComplete(CurrentLevelId);
		}
		return false;
	}

	private void OnClickConfirm()
	{
		ConfirmCallback?.Invoke();
	}

	private void OnClickLevelDetail()
	{
		LevelDetailCallback?.Invoke();
	}
}
