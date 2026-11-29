using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class WheelTowerModeDetailView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerModeDetailView _003C_003E4__this;

		private bool _003CisEndless_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0234: Unknown result type (might be due to invalid IL or missing references)
			//IL_0294: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerModeDetailView CS_0024_003C_003E8__locals31 = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					CS_0024_003C_003E8__locals31.CaptionItem = new PopupCaptionItem(CS_0024_003C_003E8__locals31.GetItem(0));
					CS_0024_003C_003E8__locals31.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals31.OnCloseBtnClick);
					CS_0024_003C_003E8__locals31.BossScrollView = new GenericScrollViewNew<WheelTowerSmallBossItem, IBossItemData>(CS_0024_003C_003E8__locals31.GetScrollViewWithScrollbar(9), CS_0024_003C_003E8__locals31.CreateBossItem);
					CS_0024_003C_003E8__locals31.TeamScrollView = new GenericScrollViewNew<WheelTowerNewTeamItem, TeamChallengeInfo>(CS_0024_003C_003E8__locals31.GetScrollViewWithScrollbar(11), CS_0024_003C_003E8__locals31.CreateTeamItem);
					List<UniTask> list = new List<UniTask>();
					WheelTowerTitleItem wheelTowerTitleItem = new WheelTowerTitleItem();
					_003CisEndless_003E5__2 = WheelTowerModel.Instance.EndlessMode;
					list.Add(wheelTowerTitleItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(1)).GetOwner(), _003CisEndless_003E5__2));
					CS_0024_003C_003E8__locals31.GoButton = new ButtonItem();
					CS_0024_003C_003E8__locals31.GoButton.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals31.OnContinueBtnClick();
					});
					list.Add(CS_0024_003C_003E8__locals31.GoButton.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(16)).GetOwner()));
					List<TeamChallengeInfo> teamList = CS_0024_003C_003E8__locals31.GetTeamList();
					list.Add(CS_0024_003C_003E8__locals31.TeamScrollView.RefreshByDataAsync(teamList, playGridAnim: true));
					CS_0024_003C_003E8__locals31.BossHandBookButtonItem = new WheelTowerBossHandBookButtonItem();
					list.Add(CS_0024_003C_003E8__locals31.BossHandBookButtonItem.CreateThenShowByActorAsync(((UActorComponent)((ULGUIBehaviour)CS_0024_003C_003E8__locals31.GetButton(23)).RootUIComp.Get()).GetOwner()));
					CS_0024_003C_003E8__locals31.ShareBtnItem = new ShareBtnItem();
					list.Add(CS_0024_003C_003E8__locals31.ShareBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals31.GetItem(29)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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
				CS_0024_003C_003E8__locals31.AddHomeBtnExtraCallback();
				UUIItem? item = CS_0024_003C_003E8__locals31.GetItem(24);
				if (item != null)
				{
					item.SetUIActive(_003CisEndless_003E5__2);
				}
				UUIItem? item2 = CS_0024_003C_003E8__locals31.GetItem(25);
				if (item2 != null)
				{
					item2.SetUIActive(!_003CisEndless_003E5__2);
				}
				UUISprite sprite = CS_0024_003C_003E8__locals31.GetSprite(7);
				if (sprite != null)
				{
					bool flag = _003CisEndless_003E5__2;
					Nullable val3 = ((UUIItem)sprite).changeColor;
					((UUIItem)sprite).SetChangeColor(flag, ref val3);
				}
				UUISprite? sprite2 = CS_0024_003C_003E8__locals31.GetSprite(26);
				if (sprite2 != null)
				{
					((UUIItem)sprite2).SetUIActive(_003CisEndless_003E5__2);
				}
				UUISprite? sprite3 = CS_0024_003C_003E8__locals31.GetSprite(27);
				if (sprite3 != null)
				{
					((UUIItem)sprite3).SetUIActive(!_003CisEndless_003E5__2);
				}
				UUITexture texture = CS_0024_003C_003E8__locals31.GetTexture(28);
				if (texture != null)
				{
					bool flag2 = _003CisEndless_003E5__2;
					Nullable val3 = ((UUIItem)texture).changeColor;
					((UUIItem)texture).SetChangeColor(flag2, ref val3);
				}
				WheelTowerModel.Instance.ActivityData.ReadRedDot();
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

	private const int NormalModeTeamMaxNum = 3;

	private PopupCaptionItem? CaptionItem;

	private GenericScrollViewNew<WheelTowerSmallBossItem, IBossItemData>? BossScrollView;

	private GenericScrollViewNew<WheelTowerNewTeamItem, TeamChallengeInfo?>? TeamScrollView;

	private ButtonItem? GoButton;

	private WheelTowerBossHandBookButtonItem? BossHandBookButtonItem;

	private ShareBtnItem? ShareBtnItem;

	public WheelTowerModeDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 30;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUITexture));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		num2++;
		span[num2] = (22, typeof(UUITexture));
		num2++;
		span[num2] = (23, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (24, typeof(UUIItem));
		num2++;
		span[num2] = (25, typeof(UUIItem));
		num2++;
		span[num2] = (26, typeof(UUISprite));
		num2++;
		span[num2] = (27, typeof(UUISprite));
		num2++;
		span[num2] = (28, typeof(UUITexture));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (10, new Action(OnRecordBtnClick));
		num++;
		span2[num] = (5, new Action(OnRankLevelRuleBtnClick));
		num++;
		span2[num] = (15, new Action(OnResetBtnClick));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		BossHandBookButtonItem?.RefreshRedDot();
		RefreshDefaultRound();
	}

	private List<TeamChallengeInfo?> GetTeamList()
	{
		List<TeamChallengeInfo> list = new List<TeamChallengeInfo>();
		foreach (TeamChallengeInfo teamChallengeInfo in WheelTowerModel.Instance.GetCurrentLevelRecord().TeamChallengeInfos)
		{
			list.Add(teamChallengeInfo);
		}
		if (WheelTowerModel.Instance.EndlessMode)
		{
			list.Add(null);
			return list;
		}
		while (list.Count < 3)
		{
			list.Add(null);
		}
		return list;
	}

	private void UpdateShareBtnItem()
	{
		if (ShareBtnItem == null)
		{
			return;
		}
		bool flag = WheelTowerModel.Instance.GetTotalScore() != 0 && WheelTowerModel.Instance.EndlessMode;
		ShareBtnItem?.SetUiActive(flag);
		if (flag)
		{
			ShareBtnItem.SetShareActionId(EShareActionId.WheelTowerTotalScore);
			ShareBtnItem.SetClickCallBack(() =>
			{
				PhotoSaveViewParam param = new PhotoSaveViewParam
				{
					ScreenShot = false,
					IsHiddenBattleView = false,
					ShareId = 11
				};
				UiManager.Instance.OpenView(EUiViewName.PhotoSaveView, param);
			});
		}
	}

	private void RefreshDefaultRound()
	{
		int maxChallengeRound = WheelTowerModel.Instance.GetMaxChallengeRound();
		int round = maxChallengeRound;
		if (OpenParam is int value)
		{
			round = Math.Clamp(value, 0, maxChallengeRound);
		}
		RefreshRound(round);
	}

	private void RefreshRound(int round, bool force = true)
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		if (!force && round == instance.SelectedRound)
		{
			return;
		}
		instance.UpdateSelectRound(round, force);
		List<TeamChallengeInfo> teamList = GetTeamList();
		TeamScrollView?.SelectGridProxy();
		TeamScrollView?.RefreshByData(teamList, () =>
		{
			TeamScrollView?.SelectGridProxy(round);
			UUIItem val = TeamScrollView?.GetItemByIndex(round);
			if (val != null)
			{
				TeamScrollView?.LateScrollTo(val);
			}
		});
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "WheelTower_RoundSelect_ScoreTitle", new _003C_003Ez__ReadOnlySingleElementList<object>(round + 1));
		int roundTotalScore = instance.GetRoundTotalScore(round);
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(roundTotalScore.ToString(), true);
		}
		EScoreLevel totalScoreLevel = instance.GetTotalScoreLevel(roundTotalScore);
		RefreshScoreLevel((int)totalScoreLevel);
		(int, int) scoreRange = instance.GetScoreRange(roundTotalScore);
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			text2.SetText(scoreRange.Item2.ToString(), true);
		}
		float fillAmount = ((scoreRange.Item2 == scoreRange.Item1) ? 1f : ((float)(roundTotalScore - scoreRange.Item1) / (float)(scoreRange.Item2 - scoreRange.Item1)));
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			sprite.SetFillAmount(fillAmount);
		}
		RefreshBossList(round);
		RefreshButton(round);
		UpdateShareBtnItem();
	}

	private void RefreshScoreLevel(int scoreLevel)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreLevelConfigById = WheelTowerConfig.Instance.GetScoreLevelConfigById(scoreLevel);
		if (scoreLevelConfigById.HasValue)
		{
			NewTowerScoreLevel value = scoreLevelConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(2));
			UUITexture? texture = GetTexture(17);
			if (texture != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture).SetColor(FColor.FromHex(value.GridColor));
			}
			UUITexture? texture2 = GetTexture(18);
			if (texture2 != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture2).SetColor(FColor.FromHex(value.CircleColor));
			}
			UUITexture? texture3 = GetTexture(19);
			if (texture3 != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture3).SetColor(FColor.FromHex(value.CircleColor));
			}
			UUITexture? texture4 = GetTexture(20);
			if (texture4 != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture4).SetColor(FColor.FromHex(value.BgColor));
			}
			UUITexture? texture5 = GetTexture(21);
			if (texture5 != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture5).SetColor(FColor.FromHex(value.BgLightColor));
			}
			bool flag = scoreLevel == 7;
			UUITexture? texture6 = GetTexture(21);
			if (texture6 != null)
			{
				((UUIItem)texture6).SetUIActive(!flag);
			}
			UUITexture? texture7 = GetTexture(22);
			if (texture7 != null)
			{
				((UUIItem)texture7).SetUIActive(flag);
			}
		}
	}

	private void RefreshBossList(int round)
	{
		WheelTowerModel model = WheelTowerModel.Instance;
		List<IBossInfo> bossList = model.GetRoundBossInfo(round);
		(int, int) bossProgress = model.GetBossProgress(round);
		if (model.EndlessMode)
		{
			MonsterInfoPreview bossInfoByRound = model.GetBossInfoByRound(round);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "WheelTower_Endless_CurProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[3] { bossInfoByRound.Round, bossProgress.Item1, bossProgress.Item2 }));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "WheelTower_BossProgress_Normal", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { bossProgress.Item1, bossProgress.Item2 }));
		}
		List<IBossInfo> prevRoundBossInfo = model.GetPrevRoundBossInfo(round);
		List<IBossItemData> list = new List<IBossItemData>();
		for (int i = 0; i < bossList.Count; i++)
		{
			list.Add(new BossItemData
			{
				BossInfo = bossList[i],
				StartPercent = (float)prevRoundBossInfo[i].HpPercentage
			});
		}
		int currentChallengeIndex = bossList.FindIndex((IBossInfo info) => info.HpPercentage > 0.0);
		if (currentChallengeIndex < 0)
		{
			currentChallengeIndex = bossList.Count - 1;
		}
		BossScrollView?.SelectGridProxy();
		BossScrollView?.RefreshByData(list, () =>
		{
			BossScrollView?.SelectGridProxy(currentChallengeIndex);
			if (currentChallengeIndex >= 0 && currentChallengeIndex < bossList.Count)
			{
				BossHandBookButtonItem?.SetJumpInfo(bossList[currentChallengeIndex].WaveConfigId, model.SelectedRound, model.EndlessMode);
			}
		});
	}

	private void RefreshButton(int round)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		WheelTowerModel instance = WheelTowerModel.Instance;
		bool uIActive = instance.HasChallengeAnyRound();
		UUIItem val = ((ULGUIBehaviour)GetButton(15)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(uIActive);
		}
		bool flag = instance.IsRoundChallenged(round);
		GoButton?.SetLocalTextNew(flag ? "WheelTower_RoundSelect_Retry" : "WheelTower_RoundSelect_Start");
		bool enableClick = instance.IsTeamRoundCanChallenge(round);
		GoButton?.SetEnableClick(enableClick);
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
	}

	private void BossToggleClick(int index, int bossId)
	{
		BossScrollView?.SelectGridProxy(index);
	}

	private void TeamToggleClick(int round)
	{
		PlayOrReplaySequence("Switch");
		RefreshRound(round);
	}

	private void OnCloseBtnClick()
	{
		if (GameModeController.Instance.IsInInstance() && !UiManager.Instance.IsViewHide(EUiViewName.WheelTowerMainView))
		{
			UiManager.Instance.CloseAndOpenView(ViewInfo.Name, EUiViewName.WheelTowerMainView);
		}
		else
		{
			CloseMe();
		}
	}

	private void OnRecordBtnClick()
	{
		if (WheelTowerModel.Instance.GetTotalScore() == 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("WheelTower_NoRecord");
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.WheelTowerRecordView);
		}
	}

	private void OnRankLevelRuleBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerScoreLevelRuleView);
	}

	private void OnResetBtnClick()
	{
		if (WheelTowerModel.Instance.HasChallengeAnyRound())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WheelTowerRoundResetAllConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				NewTowerClimbingLevelRecord currentLevelRecord = WheelTowerModel.Instance.GetCurrentLevelRecord();
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(WheelTowerController.Instance.RequestResetLevelRecord(currentLevelRecord.LevelId), (Action)RefreshDefaultRound));
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	private void OnContinueBtnClick()
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		if (instance.IsRoundChallenged(instance.SelectedRound))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WheelTowerReChallengeConfirm);
			confirmBoxDataNew.FunctionMap[2] = () =>
			{
				UiManager.Instance.OpenView(EUiViewName.WheelTowerPrepareView);
			};
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.WheelTowerPrepareView);
		}
	}

	private WheelTowerSmallBossItem CreateBossItem()
	{
		WheelTowerSmallBossItem wheelTowerSmallBossItem = new WheelTowerSmallBossItem();
		wheelTowerSmallBossItem.IsSmall = true;
		wheelTowerSmallBossItem.SetClickCallback(BossToggleClick);
		return wheelTowerSmallBossItem;
	}

	private WheelTowerNewTeamItem CreateTeamItem()
	{
		return new WheelTowerNewTeamItem
		{
			OnToggleCallback = TeamToggleClick
		};
	}

	private void AddHomeBtnExtraCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__27_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__27_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__27_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}
}
