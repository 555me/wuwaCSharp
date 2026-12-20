using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf.Collections;
using UnrealEngine;

public class WheelTowerPrepareView : UiViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WheelTowerPrepareView _003C_003E4__this;

		private bool _003CisEndless_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_0275: Unknown result type (might be due to invalid IL or missing references)
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0324: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_0380: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WheelTowerPrepareView wheelTowerPrepareView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					WheelTowerModel instance = WheelTowerModel.Instance;
					if (instance.SelectedRound < 0)
					{
						instance.UpdateSelectRound(instance.GetMaxChallengeRound());
					}
					wheelTowerPrepareView.InitSkillBranch();
					_003CisEndless_003E5__2 = WheelTowerModel.Instance.EndlessMode;
					wheelTowerPrepareView.CaptionItem = new PopupCaptionItem(wheelTowerPrepareView.GetItem(0));
					wheelTowerPrepareView.CaptionItem.SetCloseCallBack(wheelTowerPrepareView.OnCloseBtnClick);
					wheelTowerPrepareView.BossScrollView = new GenericScrollViewNew<WheelTowerSmallBossItem, IBossItemData>(wheelTowerPrepareView.GetScrollViewWithScrollbar(8), wheelTowerPrepareView.CreateBossItem);
					wheelTowerPrepareView.BossBuffLayout = new GenericLayout<WheelTowerBossBuffSmallItem, int>(wheelTowerPrepareView.GetLayoutBase(10), () => new WheelTowerBossBuffSmallItem());
					wheelTowerPrepareView.TeamFeatureLayout = new GenericLayout<WheelTowerTeamFeatureItem, int>((UUILayoutBase)(object)wheelTowerPrepareView.GetVerticalLayout(11), () => new WheelTowerTeamFeatureItem());
					List<UniTask> list = new List<UniTask>();
					WheelTowerTitleItem wheelTowerTitleItem = new WheelTowerTitleItem();
					list.Add(wheelTowerTitleItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerPrepareView.GetItem(2)).GetOwner(), _003CisEndless_003E5__2));
					wheelTowerPrepareView.AttrItem = new WheelTowerBossAttrItem();
					list.Add(wheelTowerPrepareView.AttrItem.CreateThenShowByActorAsync(((UActorComponent)wheelTowerPrepareView.GetItem(9)).GetOwner()));
					wheelTowerPrepareView.TeamInfoPanel = new WheelTowerTeamInfoPanel
					{
						ClickCallback = wheelTowerPrepareView.OnClickTeamItem
					};
					list.Add(wheelTowerPrepareView.TeamInfoPanel.CreateThenShowByActorAsync(((UActorComponent)wheelTowerPrepareView.GetItem(12)).GetOwner()));
					wheelTowerPrepareView.BossHandBookButtonItem = new WheelTowerBossHandBookButtonItem();
					list.Add(wheelTowerPrepareView.BossHandBookButtonItem.CreateThenShowByActorAsync(((UActorComponent)((ULGUIBehaviour)wheelTowerPrepareView.GetButton(14)).RootUIComp.Get()).GetOwner()));
					int selectedRound = WheelTowerModel.Instance.SelectedRound;
					List<IBossInfo> roundBossInfo = WheelTowerModel.Instance.GetRoundBossInfo(selectedRound);
					List<IBossInfo> prevRoundBossInfo = WheelTowerModel.Instance.GetPrevRoundBossInfo(selectedRound);
					List<IBossItemData> list2 = new List<IBossItemData>();
					for (int num2 = 0; num2 < roundBossInfo.Count; num2++)
					{
						list2.Add(new BossItemData
						{
							BossInfo = roundBossInfo[num2],
							StartPercent = (float)prevRoundBossInfo[num2].HpPercentage
						});
					}
					list.Add(wheelTowerPrepareView.BossScrollView.RefreshByDataAsync(list2, playGridAnim: true));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				wheelTowerPrepareView.AddHomeBtnExtraCallback();
				UUIItem? item = wheelTowerPrepareView.GetItem(20);
				if (item != null)
				{
					item.SetUIActive(_003CisEndless_003E5__2);
				}
				UUIItem? item2 = wheelTowerPrepareView.GetItem(21);
				if (item2 != null)
				{
					item2.SetUIActive(!_003CisEndless_003E5__2);
				}
				UUITexture texture = wheelTowerPrepareView.GetTexture(24);
				if (texture != null)
				{
					bool flag = _003CisEndless_003E5__2;
					Nullable val3 = ((UUIItem)texture).changeColor;
					((UUIItem)texture).SetChangeColor(flag, ref val3);
				}
				string path = (_003CisEndless_003E5__2 ? "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/MowingTower/LevelMode/Endless/T_LevelModeEndlessTeamBgLight.T_LevelModeEndlessTeamBgLight" : "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/MowingTower/LevelMode/Normal/T_LevelModeNormalTeamBgLight.T_LevelModeNormalTeamBgLight");
				wheelTowerPrepareView.SetTextureByPath(path, wheelTowerPrepareView.GetTexture(25));
				UUISprite sprite = wheelTowerPrepareView.GetSprite(26);
				if (sprite != null)
				{
					bool flag2 = _003CisEndless_003E5__2;
					Nullable val3 = ((UUIItem)sprite).changeColor;
					((UUIItem)sprite).SetChangeColor(flag2, ref val3);
				}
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

	private const string NormalTeamBgLightPath = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/MowingTower/LevelMode/Normal/T_LevelModeNormalTeamBgLight.T_LevelModeNormalTeamBgLight";

	private const string EndlessTeamBgLightPath = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity32/MowingTower/LevelMode/Endless/T_LevelModeEndlessTeamBgLight.T_LevelModeEndlessTeamBgLight";

	private const string TEXT_SCORE_MULTI_DESC = "NewTower_Scorept";

	private PopupCaptionItem? CaptionItem;

	private WheelTowerBossAttrItem? AttrItem;

	private WheelTowerTeamInfoPanel? TeamInfoPanel;

	private GenericScrollViewNew<WheelTowerSmallBossItem, IBossItemData>? BossScrollView;

	private WheelTowerBossHandBookButtonItem? BossHandBookButtonItem;

	private GenericLayout<WheelTowerBossBuffSmallItem, int>? BossBuffLayout;

	private GenericLayout<WheelTowerTeamFeatureItem, int>? TeamFeatureLayout;

	public WheelTowerPrepareView(UiViewInfo viewInfo)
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
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUILayoutBase));
		num2++;
		span[num2] = (11, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUITexture));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUITexture));
		num2++;
		span[num2] = (25, typeof(UUITexture));
		num2++;
		span[num2] = (23, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (26, typeof(UUISprite));
		num2++;
		span[num2] = (29, typeof(UUIItem));
		num2++;
		span[num2] = (27, typeof(UUIItem));
		num2++;
		span[num2] = (28, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (13, new Action(OnStartBtnClick));
		num++;
		span2[num] = (23, new Action(OnBtnSkillBranchPopClick));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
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

	protected override void OnBeforeShow()
	{
		BossHandBookButtonItem?.RefreshRedDot();
		RefreshView();
		WheelTowerController.Instance.TryOpenOverridePopupView(() =>
		{
			WheelTowerModel instance = WheelTowerModel.Instance;
			instance.UpdateSelectRound(instance.SelectedRound, force: true);
			RefreshView();
		});
	}

	private void InitSkillBranch()
	{
		RoleModel.Instance.StartGamePlayRoleEdit(ESkillBranchCacheType.WheelTower);
		WheelTowerModel instance = WheelTowerModel.Instance;
		int selectedRound = instance.SelectedRound;
		RepeatedField<TeamChallengeInfo> teamChallengeInfos = instance.GetCurrentLevelRecord().TeamChallengeInfos;
		if (selectedRound < 0 || selectedRound >= teamChallengeInfos.Count)
		{
			return;
		}
		foreach (RoleSaveInfo roleSaveInfo in teamChallengeInfos[selectedRound].RoleSaveInfos)
		{
			if (roleSaveInfo.SkillBranchId > 0)
			{
				RoleController.Instance.ModifyRoleSkillBranchInCurrentGamePlay(roleSaveInfo.RoleId, roleSaveInfo.SkillBranchId, needTips: false);
			}
		}
	}

	private void RefreshView()
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		int totalScore = instance.GetTotalScore();
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.SetText(totalScore.ToString(), true);
		}
		RefreshScoreLevel((int)instance.GetTotalScoreLevel(totalScore));
		int selectedRound = instance.SelectedRound;
		int roundScore = instance.GetRoundScore(selectedRound);
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			text2.SetText(roundScore.ToString(), true);
		}
		bool endlessMode = instance.EndlessMode;
		UUIText? text3 = GetText(6);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(endlessMode);
		}
		int roundBossRound = instance.GetRoundBossRound(selectedRound);
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "WheelTower_Endless_CurProgress", new _003C_003Ez__ReadOnlySingleElementList<object>(roundBossRound));
		string textStringId = (endlessMode ? "WheelTower_BossListTitle_Endless" : "WheelTower_BossListTitle_Normal");
		LguiUtil.Instance.SetLocalTextNew(GetText(7), textStringId);
		RefreshSelectData();
		RefreshBossList();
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
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreLevelConfigById = WheelTowerConfig.Instance.GetScoreLevelConfigById(scoreLevel);
		if (scoreLevelConfigById.HasValue)
		{
			NewTowerScoreLevel value = scoreLevelConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(3));
			UUITexture? texture = GetTexture(15);
			if (texture != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture).SetColor(FColor.FromHex(value.CircleColor));
			}
			UUITexture? texture2 = GetTexture(16);
			if (texture2 != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture2).SetColor(FColor.FromHex(value.CircleColor));
			}
			UUITexture? texture3 = GetTexture(17);
			if (texture3 != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture3).SetColor(FColor.FromHex(value.BgColor));
			}
			UUITexture? texture4 = GetTexture(18);
			if (texture4 != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture4).SetColor(FColor.FromHex(value.BgLightColor));
			}
			bool flag = scoreLevel == 7;
			UUITexture? texture5 = GetTexture(18);
			if (texture5 != null)
			{
				((UUIItem)texture5).SetUIActive(!flag);
			}
			UUITexture? texture6 = GetTexture(19);
			if (texture6 != null)
			{
				((UUIItem)texture6).SetUIActive(flag);
			}
			UUIText? text = GetText(4);
			if (text != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)text).SetColor(FColor.FromHex(value.TextColor));
			}
		}
	}

	private void RefreshSelectData()
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		List<int> selectedRoleList = WheelTowerModel.Instance.SelectedRoleList;
		List<RoleDataWithBranch> list = new List<RoleDataWithBranch>();
		for (int i = 0; i < WheelTowerModel.Instance.GetTeamMaxRoleCount(); i++)
		{
			list.Add(new RoleDataWithBranch(0, 0));
		}
		for (int j = 0; j < selectedRoleList.Count; j++)
		{
			int roleId = selectedRoleList[j];
			int roleSkillBranchIdInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(roleId);
			list[j] = new RoleDataWithBranch(roleId, roleSkillBranchIdInCurrentGamePlay);
		}
		TeamInfoPanel?.RefreshRoleList(list);
		TeamInfoPanel?.RefreshBuff(WheelTowerModel.Instance.SelectedBuff);
		UpdateSkillBranchBtn();
		bool flag = WheelTowerModel.Instance.CheckSelectTeamIsFull();
		bool flag2 = WheelTowerModel.Instance.CheckSelectedIsConflict();
		UUIButtonComponent? button = GetButton(13);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(flag && !flag2);
		}
		int num;
		if (selectedRoleList.Count <= 0)
		{
			NewTowerParam towerConfig = WheelTowerModel.Instance.GetTowerConfig();
			num = towerConfig.DefaultCostEnergy;
		}
		else
		{
			num = WheelTowerModel.Instance.GetRoleCost(selectedRoleList[0]);
		}
		int num2 = num;
		UUIText? text = GetText(22);
		if (text != null)
		{
			text.SetText(num2.ToString(), true);
		}
	}

	private void RefreshBossList()
	{
		int selectedRound = WheelTowerModel.Instance.SelectedRound;
		List<IBossInfo> bossList = WheelTowerModel.Instance.GetRoundBossInfo(selectedRound);
		List<IBossInfo> prevRoundBossInfo = WheelTowerModel.Instance.GetPrevRoundBossInfo(selectedRound);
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
			if (currentChallengeIndex >= 0 && currentChallengeIndex < bossList.Count)
			{
				BossToggleClick(currentChallengeIndex, bossList[currentChallengeIndex].WaveConfigId);
			}
		});
	}

	private void RefreshBossInfo(int bossId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		WheelTowerModel.Instance.SelectedBossId = bossId;
		Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(bossId);
		if (waveConfigById.HasValue)
		{
			NewTowerWave value = waveConfigById.Value;
			SetTextureByPath(value.MonsterPortrait, GetTexture(1));
			WheelTowerBossAttrItem? attrItem = AttrItem;
			if (attrItem != null)
			{
				WheelTowerBossAttrData wheelTowerBossAttrData = new WheelTowerBossAttrData();
				value = waveConfigById.Value;
				wheelTowerBossAttrData.AttrName = value.Name;
				value = waveConfigById.Value;
				wheelTowerBossAttrData.AttrLevel = value.MonsterLevel;
				value = waveConfigById.Value;
				wheelTowerBossAttrData.ElementId = value.ElementId;
				value = waveConfigById.Value;
				wheelTowerBossAttrData.TagIdList = new List<int>(value.GetTagIdListArray() ?? Array.Empty<int>());
				attrItem.Refresh(wheelTowerBossAttrData);
			}
			GenericLayout<WheelTowerBossBuffSmallItem, int>? bossBuffLayout = BossBuffLayout;
			if (bossBuffLayout != null)
			{
				value = waveConfigById.Value;
				bossBuffLayout.RefreshByData(new List<int>(value.GetShowBuffIdsArray() ?? Array.Empty<int>()));
			}
			GenericLayout<WheelTowerTeamFeatureItem, int>? teamFeatureLayout = TeamFeatureLayout;
			if (teamFeatureLayout != null)
			{
				value = waveConfigById.Value;
				teamFeatureLayout.RefreshByData(new List<int>(value.GetRecommendTeamFeatureArray() ?? Array.Empty<int>()));
			}
			UpdateMultiDesc();
		}
	}

	private void UpdateMultiDesc()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		int selectedBossId = WheelTowerModel.Instance.SelectedBossId;
		if (selectedBossId <= 0)
		{
			UUIItem? item = GetItem(27);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(selectedBossId);
		if (!waveConfigById.HasValue)
		{
			UUIItem? item2 = GetItem(27);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		NewTowerWave value = waveConfigById.Value;
		float damegaRateShow = value.DamegaRateShow;
		bool flag = damegaRateShow > 0f;
		UUIItem? item3 = GetItem(27);
		if (item3 != null)
		{
			item3.SetUIActive(flag);
		}
		if (flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(28), "NewTower_Scorept", new _003C_003Ez__ReadOnlySingleElementList<object>(damegaRateShow.ToString("F2")));
		}
	}

	private void OnCloseBtnClick()
	{
		if (GameModeController.Instance.IsInInstance() && !UiManager.Instance.IsViewHide(EUiViewName.WheelTowerModeDetailView))
		{
			UiManager.Instance.CloseAndOpenView(ViewInfo.Name, EUiViewName.WheelTowerModeDetailView);
		}
		else
		{
			CloseMe();
		}
	}

	private void OnStartBtnClick()
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		if (instance.CheckSelectedRoleUsedBySpecialBuff())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("NewTower_SPBUFFRoleUsed");
		}
		else if (!instance.CheckSelectedRoleEnergyEnough())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("WheelBattleTips_NoFatiguevalue");
		}
		else if (!instance.CheckBuffIsSelected())
		{
			ConfirmBoxController.Instance.ShowConfirmBoxNew(new ConfirmBoxDataNew(EConfirmBoxConfigId.WheelTowerTeamBuffNotSelectTips));
		}
		else if (instance.CheckSelectedIsConflict())
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.WheelTowerSelectConflictConfirm);
			confirmBoxDataNew.FunctionMap[2] = RequestChallenge;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			RequestChallenge();
		}
	}

	private void RequestChallenge()
	{
		RoleModel.Instance.ClearGamePlayRoleEdit(ESkillBranchCacheType.WheeTowerLoading);
		foreach (int selectedRole in WheelTowerModel.Instance.SelectedRoleList)
		{
			int roleSkillBranchIdInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(selectedRole);
			RoleModel.Instance.SetRoleSkillBranchGamePlayCache(selectedRole, roleSkillBranchIdInCurrentGamePlay, ESkillBranchCacheType.WheeTowerLoading);
		}
		WheelTowerController.Instance.RequestSelectedRoundChallenge();
	}

	private void BossToggleClick(int index, int bossId)
	{
		BossScrollView?.SelectGridProxy(index);
		RefreshBossInfo(bossId);
		WheelTowerModel instance = WheelTowerModel.Instance;
		BossHandBookButtonItem?.SetJumpInfo(bossId, instance.SelectedRound, instance.EndlessMode);
	}

	private void OnClickTeamItem()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerTeamSelectView, null, (bool isSuccess, int viewId) =>
		{
			if (isSuccess)
			{
				AddChildViewById(viewId);
			}
		});
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		if (viewName == EUiViewName.WheelTowerTeamSelectView || viewName == EUiViewName.WheelTowerRecommendView || viewName == EUiViewName.RoleSkillBranchPopView)
		{
			RefreshSelectData();
		}
	}

	private WheelTowerSmallBossItem CreateBossItem()
	{
		WheelTowerSmallBossItem wheelTowerSmallBossItem = new WheelTowerSmallBossItem();
		wheelTowerSmallBossItem.SetClickCallback(BossToggleClick);
		return wheelTowerSmallBossItem;
	}

	private void AddHomeBtnExtraCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__30_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__30_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExtraCallback_003Eb__30_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	private void OnBtnSkillBranchPopClick()
	{
		RoleSkillBranchPopViewParams param = BuildSkillBranchPopViewParams();
		UiManager.Instance.OpenView(EUiViewName.RoleSkillBranchPopView, param);
	}

	private RoleSkillBranchPopViewParams BuildSkillBranchPopViewParams()
	{
		RoleSkillBranchPopViewParams roleSkillBranchPopViewParams = new RoleSkillBranchPopViewParams();
		roleSkillBranchPopViewParams.Load(new int[1][] { WheelTowerModel.Instance.SelectedRoleList.ToArray() });
		return roleSkillBranchPopViewParams;
	}

	private bool CheckHasSkillBranchInRoleEdit()
	{
		return WheelTowerModel.Instance.SelectedRoleList.Exists((int roleId) => RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(roleId) > -1);
	}

	private void UpdateSkillBranchBtn()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ((ULGUIBehaviour)GetButton(23)).RootUIComp.Get();
		if (val != null)
		{
			val.SetUIActive(CheckHasSkillBranchInRoleEdit());
		}
	}
}
