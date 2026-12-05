using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Aki.Config;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisLevelDetailView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TetrisLevelDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			TetrisLevelDetailView tetrisLevelDetailView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					tetrisLevelDetailView.LockBtnItem = new LockBtnPanel();
					tetrisLevelDetailView.DetailIconItem = new TetrisDetailIconPanel();
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						tetrisLevelDetailView.LockBtnItem.CreateThenShowByActorAsync(((UActorComponent)tetrisLevelDetailView.GetItem(13)).GetOwner()),
						tetrisLevelDetailView.DetailIconItem.CreateThenShowByActorAsync(((UActorComponent)tetrisLevelDetailView.GetItem(1)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__16>(ref val2, ref this);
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

	private TetrisSelectGroupData? Param;

	private PopupCaptionItem? CaptionItem;

	private TetrisDetailIconPanel? DetailIconItem;

	private GenericLayout<CommonItemSmallItemGrid, TItem>? RewardListScroll;

	private GenericLayout<TetrisLevelDetailGridView, Tetris> DifficultyScroll;

	private GenericLayout<TetrisTargetItemPanel, TetrisTargetData> TargetListScroll;

	private int DifficultyIndex;

	private IReadOnlyList<Tetris>? Levels;

	private LevelSequencePlayer? ViewSequencePlayer;

	private readonly List<TetrisLevelDetailGridView> GridViews = new List<TetrisLevelDetailGridView>();

	private LockBtnPanel? LockBtnItem;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (12, typeof(UUIArtText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnClickedEnterButton));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
		EventSystem.Instance.Add(EEventName.OnTetrisChallengeStateUpdate, (Delegate)new Action<int>(OnTetrisChallengeStateUpdate));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
		EventSystem.Instance.Remove(EEventName.OnTetrisChallengeStateUpdate, (Delegate)new Action<int>(OnTetrisChallengeStateUpdate));
	}

	private void OnTetrisChallengeStateUpdate(int challengeId)
	{
		GetCurrentDifficulty();
		RefreshAllGridToggleState();
		Refresh();
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__16))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		ViewSequencePlayer = new LevelSequencePlayer(RootItem);
		CaptionItem = new PopupCaptionItem(GetItem(0));
		ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
		if (tetrisData != null)
		{
			CaptionItem.SetTitleLocalText(tetrisData.GetTitleTextId());
		}
		CaptionItem.SetCloseCallBack(OnClickedCloseButton);
		CaptionItem.SetHelpCallBack(OnClickHelpBtn);
		Param = OpenParam as TetrisSelectGroupData;
		int activityId = ActivityTetrisController.Instance.ActivityId;
		Levels = ActivityTetrisConfig.Instance.GetGroupLevels(activityId, Param.GroupId);
		DifficultyScroll = new GenericLayout<TetrisLevelDetailGridView, Tetris>((UUILayoutBase)(object)GetVerticalLayout(8), InitDifficultyItem);
		RewardListScroll = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetHorizontalLayout(11), InitRewardItem);
		TargetListScroll = new GenericLayout<TetrisTargetItemPanel, TetrisTargetData>((UUILayoutBase)(object)GetVerticalLayout(4), InitTargetItem);
		Tetris val = Levels[DifficultyIndex];
		if (val.Mode != 3)
		{
			return;
		}
		Nullable val2 = val.TargetResults(0);
		if (!val2.HasValue)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			IntIntMap value = val2.Value;
			if (num2 < value.MapIntIntLength)
			{
				value = val2.Value;
				DicIntInt value2 = value.MapIntInt(num).Value;
				if (value2.Key == 0 && value2.Value > 0)
				{
					LguiUtil.Instance.SetLocalTextNew(GetText(14), "Tetris2UIText_005", new _003C_003Ez__ReadOnlySingleElementList<object>(value2.Value));
					break;
				}
				num++;
				continue;
			}
			break;
		}
	}

	private void GetCurrentDifficulty()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (Levels == null)
		{
			return;
		}
		ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
		if (tetrisData == null)
		{
			return;
		}
		for (int i = 0; i < Levels.Count; i++)
		{
			Tetris val = Levels[i];
			if (val.UnlockId != 0)
			{
				val = Levels[i];
				if (!tetrisData.CheckChallengeComplete(val.UnlockId))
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
		RefreshScroller();
	}

	public void Refresh(bool isSwitch = false)
	{
		RefreshDesc(isSwitch);
		RefreshReward();
		RefreshTarget();
		RefreshLockBtn();
		DetailIconItem.Refresh(Param);
		RefreshHighestScore();
	}

	protected override void OnBeforeDestroy()
	{
		ViewSequencePlayer?.Clear();
		ViewSequencePlayer = null;
	}

	private void RefreshAllGridToggleState()
	{
		foreach (TetrisLevelDetailGridView gridView in GridViews)
		{
			gridView.SetToggleActive(gridView.GetChallengeDifficulty() == DifficultyIndex);
		}
	}

	private void RefreshDesc(bool isSwitch = false)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		Tetris levelConfig = ActivityTetrisConfig.Instance.GetLevelConfig(Param.ChallengeIds[DifficultyIndex]);
		instance.SetLocalTextNew(text, levelConfig.LevelName);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(3);
		levelConfig = ActivityTetrisConfig.Instance.GetLevelConfig(Param.ChallengeIds[DifficultyIndex]);
		instance2.SetLocalTextNew(text2, levelConfig.LevelDes);
		GetArtText(12).SetText(Param.GroupId.ToString());
	}

	private void RefreshReward()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Tetris val = Levels[DifficultyIndex];
		int dropId = val.DropId;
		List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(dropId);
		RewardListScroll.RefreshByData(dropPackagePreviewItemList);
	}

	private void RefreshTarget()
	{
		TargetListScroll.RefreshByData(GenTargetData());
	}

	private void RefreshLockBtn()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
		if (tetrisData == null)
		{
			return;
		}
		Tetris val = Levels[DifficultyIndex];
		bool flag = tetrisData.CheckPreChallengeComplete(val.Id);
		GetItem(13).SetUIActive(!flag);
		UUIButtonComponent? button = GetButton(7);
		if (button != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag);
			}
		}
	}

	private void RefreshScroller()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (TetrisUtils.IsActivityEggLevel(ActivityTetrisConfig.Instance.GetLevelConfig(Param.ChallengeIds[DifficultyIndex])))
		{
			ClearEggLevelRedDot();
		}
		else
		{
			DifficultyScroll.RefreshByData(Levels, RefreshAllGridToggleState);
		}
	}

	private void RefreshHighestScore()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		int num = Param.ChallengeIds[DifficultyIndex];
		Tetris levelConfig = ActivityTetrisConfig.Instance.GetLevelConfig(num);
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(levelConfig.NeedRecord);
		}
		if (levelConfig.NeedRecord)
		{
			int? num2 = ActivityTetrisController.Instance.GetTetrisData()?.GetChallengeRecord(num, 0);
			if (num2.HasValue)
			{
				UUIText? text = GetText(16);
				string text2 = new StringBuilder(ConfigMultiTextLang.GetLocalTextNew("Tetris2UIText_001", (string)null)).Append(ConfigMultiTextLang.GetLocalTextNew("Tetris2UIText_002", (string)null)).ToString();
				text.SetText(StringUtils.FormatStaticBuilder(text2, new object[1] { (num2.Value > 0) ? num2.Value.ToString() : ConfigMultiTextLang.GetLocalTextNew("Tetris2UIText_008", (string)null) }), true);
			}
		}
	}

	private void ClearEggLevelRedDot()
	{
		int activityId = ActivityTetrisController.Instance.ActivityId;
		int key = Param.ChallengeIds[DifficultyIndex];
		ActivityModel.Instance.SaveActivityData(activityId, 10001, key, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
	}

	private List<TetrisTargetData> GenTargetData()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		List<TetrisTargetData> list = new List<TetrisTargetData>();
		Tetris val = Levels[DifficultyIndex];
		if (val.Mode == 3)
		{
			list.Add(new TetrisTargetData
			{
				Icon = "",
				Num = 0,
				Tip = "Tetris2UIText_004"
			});
		}
		else
		{
			IntIntMap value = val.TargetResults(0).Value;
			int mapIntIntLength = value.MapIntIntLength;
			for (int i = 0; i < mapIntIntLength; i++)
			{
				DicIntInt value2 = value.MapIntInt(i).Value;
				TetrisTargetData tetrisTargetData = new TetrisTargetData();
				TetrisGem value3 = ActivityTetrisConfig.Instance.GetGemConfig(value2.Key).Value;
				tetrisTargetData.Icon = value3.TargetIconPath;
				tetrisTargetData.Num = value2.Value;
				tetrisTargetData.Tip = ((value2.Key == 0) ? "Tetristext_09" : "Tetristext_10");
				list.Add(tetrisTargetData);
			}
		}
		return list;
	}

	private TetrisTargetItemPanel InitTargetItem()
	{
		return new TetrisTargetItemPanel();
	}

	public CommonItemSmallItemGrid InitRewardItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) =>
			{
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				//IL_001b: Unknown result type (might be due to invalid IL or missing references)
				ActivityTetrisData? tetrisData = ActivityTetrisController.Instance.GetTetrisData();
				Tetris val = Levels[DifficultyIndex];
				return tetrisData.CheckChallengeComplete(val.Id);
			}
		};
	}

	private TetrisLevelDetailGridView InitDifficultyItem()
	{
		TetrisLevelDetailGridView tetrisLevelDetailGridView = new TetrisLevelDetailGridView();
		GridViews.Add(tetrisLevelDetailGridView);
		return tetrisLevelDetailGridView;
	}

	private void OnClickedEnterButton()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		TetrisController instance = TetrisController.Instance;
		Tetris val = Levels[DifficultyIndex];
		instance.OpenActivityTetris(val.Id);
	}

	private void OnClickedCloseButton()
	{
		UiManager.Instance.CloseView(EUiViewName.TetrisLevelDetailView);
	}

	public void ChangeDifficultyIndex(int value)
	{
		DifficultyIndex = value;
		RefreshAllGridToggleState();
		Refresh(isSwitch: true);
	}

	private void OnClickHelpBtn()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		ActivityTetrisData tetrisData = ActivityTetrisController.Instance.GetTetrisData();
		if (tetrisData != null)
		{
			Nullable localConfig = tetrisData.LocalConfig;
			if (localConfig.HasValue)
			{
				Activity valueOrDefault = localConfig.GetValueOrDefault();
				HelpController.Instance.OpenHelpById(valueOrDefault.HelpId);
			}
		}
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		if (closeActivities.Contains(ActivityTetrisController.Instance.ActivityId))
		{
			ActivityController.Instance.ShowActivityRefreshAndBackToBattleView();
		}
	}
}
