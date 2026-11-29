using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleMechaLinkEnergyButton : FormationExtraButton
{
	private enum EChildType
	{
		LinkButton,
		ScoreNiagara,
		PointItem,
		TexIcon,
		NiaReady,
		TexIconMale,
		TexIconFemale,
		TexIconMaleInActive,
		TexIconFemaleInActive
	}

	protected enum ELinkButtonState
	{
		Normal,
		Full,
		Burst,
		Forbid,
		Lock
	}

	private const int LINK_BURST_TRIGGER_INTERVAL = 1000;

	protected UUIButtonComponent? LinkButton;

	protected UUINiagara? ScoreNiagara;

	protected UUIItem? PointItem;

	protected UUITexture? TexIcon;

	protected UUINiagara? NiaReady;

	protected bool HasValidConfig;

	protected readonly List<int> ScoreIds = new List<int>();

	protected readonly Dictionary<int, int> ScoreMap = new Dictionary<int, int>();

	protected readonly Dictionary<int, BattleScoreLevelConf> MaxScoreLevelConfigMap = new Dictionary<int, BattleScoreLevelConf>();

	protected int NewLinkId;

	private long BurstTriggerCd;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUINiagara));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUINiagara));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		CacheComponents();
		BindButton();
		BindEvents();
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUITexture? texture2 = GetTexture(5);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(flag);
		}
		UUITexture? texture3 = GetTexture(6);
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(!flag);
		}
		UpdateLinkConfig();
		RefreshLinkButton(BattleLinkModel.Instance.GetNewLinkStatus());
	}

	protected override void OnBeforeDestroy()
	{
		UnbindEvents();
		UnbindButton();
		base.OnBeforeDestroy();
	}

	protected virtual void CacheComponents()
	{
		LinkButton = GetButton(0);
		ScoreNiagara = GetUiNiagara(1);
		PointItem = GetItem(2);
		TexIcon = GetTexture(3);
		NiaReady = GetUiNiagara(4);
		OnComponentsCached();
	}

	protected virtual void OnComponentsCached()
	{
	}

	protected virtual void BindButton()
	{
		UUIButtonComponent? linkButton = LinkButton;
		if (linkButton != null)
		{
			((UActorComponent)linkButton).SetActive(true, false);
		}
		UUIButtonComponent? linkButton2 = LinkButton;
		if (linkButton2 != null)
		{
			linkButton2.OnPointDownCallBack.Bind((Action)OnPressLinkButton);
		}
	}

	protected virtual void UnbindButton()
	{
		UUIButtonComponent? linkButton = LinkButton;
		if (linkButton != null)
		{
			((FScriptDelegate)linkButton.OnPointDownCallBack).Unbind();
		}
	}

	protected virtual void BindEvents()
	{
		EventSystem.Instance.Add<int, int>(EEventName.BattleScoreChanged, OnBattleScoreChanged);
		EventSystem.Instance.Add<ENewLinkStatus>(EEventName.OnNewLinkStatusChanged, OnNewLinkStatusChanged);
		InputDistributeController.Instance.BindAction("切换角色2", OnInputLinkAction);
	}

	protected virtual void UnbindEvents()
	{
		EventSystem.Instance.Remove(EEventName.BattleScoreChanged, (Delegate)new Action<int, int>(OnBattleScoreChanged));
		EventSystem.Instance.Remove(EEventName.OnNewLinkStatusChanged, (Delegate)new Action<ENewLinkStatus>(OnNewLinkStatusChanged));
		InputDistributeController.Instance.UnBindAction("切换角色2", OnInputLinkAction);
	}

	private void OnInputLinkAction(string actionName, InputDistributeDefine.EActionType actionType, InputIdentification inputIdentification)
	{
		if (IsUiActiveInHierarchy() && actionType == InputDistributeDefine.EActionType.Press)
		{
			LinkAction();
		}
	}

	private void OnPressLinkButton()
	{
		LinkAction();
	}

	protected virtual void LinkAction()
	{
		if (!CameraController.Instance.IsSequenceCameraInCinematic())
		{
			if (!CheckAliveRoles())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Link_CannotCast_Tips");
			}
			else if (BattleLinkModel.Instance.GetNewLinkStatus() != ENewLinkStatus.Ready || !CheckAllScoreReachMaxLevel())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("MechaSync_CannotRelink");
			}
			else if (DateTimeOffset.Now.ToUnixTimeMilliseconds() - BurstTriggerCd >= 1000)
			{
				BurstTriggerCd = DateTimeOffset.Now.ToUnixTimeMilliseconds();
				BattleLinkController.Instance.RequestNewLinkBurst();
			}
		}
	}

	protected virtual void OnBattleScoreChanged(int scoreId, int score)
	{
		if (IsValidScore(scoreId) && MaxScoreLevelConfigMap.ContainsKey(scoreId))
		{
			ScoreMap[scoreId] = score;
			RefreshLinkButton(BattleLinkModel.Instance.GetNewLinkStatus());
		}
	}

	protected virtual void OnNewLinkStatusChanged(ENewLinkStatus state)
	{
		UpdateLinkConfig();
		RefreshLinkButton(state);
		if (BattleLinkModel.Instance.IsNewLinkGmTest())
		{
			SetVisible(visibility: true);
		}
	}

	protected virtual void UpdateLinkConfig()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Nullable linkConfig = BattleLinkModel.Instance.GetLinkConfig();
		if (linkConfig.HasValue)
		{
			LinkData valueOrDefault = linkConfig.GetValueOrDefault();
			if (valueOrDefault.Id == NewLinkId)
			{
				return;
			}
			NewLinkId = valueOrDefault.Id;
			ClearScoreConfig();
			InitScoreIds(valueOrDefault);
			foreach (int scoreId in ScoreIds)
			{
				InitScoreConfig(scoreId);
				int score = BattleScoreModel.Instance.GetScore(scoreId);
				OnBattleScoreChanged(scoreId, score);
			}
			RefreshLinkButton(BattleLinkModel.Instance.GetNewLinkStatus());
		}
		else
		{
			NewLinkId = 0;
			ClearScoreConfig();
		}
	}

	protected virtual void ClearScoreConfig()
	{
		ScoreIds.Clear();
		ScoreMap.Clear();
		MaxScoreLevelConfigMap.Clear();
		HasValidConfig = false;
	}

	protected virtual void InitScoreIds(LinkData linkConfig)
	{
		if (linkConfig.BattleScoreIdsLength > 0)
		{
			for (int i = 0; i < linkConfig.BattleScoreIdsLength; i++)
			{
				int num = linkConfig.BattleScoreIds(i);
				if (num != 0 && !ScoreIds.Contains(num))
				{
					ScoreIds.Add(num);
				}
			}
		}
		else if (linkConfig.BattleScoreId != 0)
		{
			ScoreIds.Add(linkConfig.BattleScoreId);
		}
	}

	protected virtual void InitScoreConfig(int scoreId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Nullable battleScoreConfig = BattleScoreConfig.Instance.GetBattleScoreConfig(scoreId);
		if (!battleScoreConfig.HasValue)
		{
			return;
		}
		BattleScoreConf valueOrDefault = battleScoreConfig.GetValueOrDefault();
		IReadOnlyList<BattleScoreLevelConf> battleScoreActionConfigByGroupId = BattleScoreConfig.Instance.GetBattleScoreActionConfigByGroupId(valueOrDefault.LevelGroupId);
		if (battleScoreActionConfigByGroupId == null)
		{
			return;
		}
		int num = 0;
		Nullable val = null;
		foreach (BattleScoreLevelConf item in battleScoreActionConfigByGroupId)
		{
			BattleScoreLevelConf current = item;
			int level = current.Level;
			if (num < level)
			{
				num = level;
				val = current;
			}
		}
		if (val.HasValue)
		{
			MaxScoreLevelConfigMap[scoreId] = val.Value;
			HasValidConfig = ScoreIds.Count > 0 && ScoreIds.TrueForAll((int id) => MaxScoreLevelConfigMap.ContainsKey(id));
		}
	}

	protected virtual bool CheckAllScoreReachMaxLevel()
	{
		if (!HasValidConfig || ScoreIds.Count == 0)
		{
			return false;
		}
		foreach (int scoreId in ScoreIds)
		{
			if (!MaxScoreLevelConfigMap.TryGetValue(scoreId, out var value))
			{
				return false;
			}
			if (BattleScoreModel.Instance.GetScoreLevel(scoreId) < value.Level)
			{
				return false;
			}
		}
		return true;
	}

	protected virtual bool IsValidScore(int scoreId)
	{
		if (!ScoreIds.Contains(scoreId))
		{
			return false;
		}
		return BattleScoreModel.Instance.GetScoreConfig(scoreId, cache: true).HasValue;
	}

	protected virtual bool CheckAliveRoles()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable linkConfig = BattleLinkModel.Instance.GetLinkConfig();
		if (linkConfig.HasValue)
		{
			LinkData value = linkConfig.Value;
			if (value.IsEnableOneRoleBurst != 0)
			{
				return true;
			}
		}
		int num = 0;
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
		{
			if (!teamItem.IsDead())
			{
				num++;
			}
		}
		return num > 1;
	}

	protected virtual void RefreshLinkButton(ENewLinkStatus state)
	{
		if (state == ENewLinkStatus.None || state == ENewLinkStatus.Lock || state == ENewLinkStatus.Burst)
		{
			SetLinkButtonState((state == ENewLinkStatus.Burst) ? ELinkButtonState.Burst : ELinkButtonState.Forbid);
			SetVisible(visibility: false);
			return;
		}
		SetVisible(visibility: true);
		if (!CheckAliveRoles())
		{
			SetLinkButtonState(ELinkButtonState.Forbid);
			return;
		}
		switch (state)
		{
		case ENewLinkStatus.Active:
			SetLinkButtonState(ELinkButtonState.Normal);
			break;
		case ENewLinkStatus.Ready:
			SetLinkButtonState(ELinkButtonState.Full);
			break;
		}
	}

	protected void SetLinkButtonState(ELinkButtonState state)
	{
		bool flag = PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		bool flag2 = state == ELinkButtonState.Full;
		UUITexture? texture = GetTexture(5);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag & flag2);
		}
		UUITexture? texture2 = GetTexture(6);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(!flag & flag2);
		}
		UUITexture? texture3 = GetTexture(7);
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(flag && !flag2);
		}
		UUITexture? texture4 = GetTexture(8);
		if (texture4 != null)
		{
			((UUIItem)texture4).SetUIActive(!flag && !flag2);
		}
		UUINiagara? uiNiagara = GetUiNiagara(4);
		if (uiNiagara != null)
		{
			((UUIItem)uiNiagara).SetUIActive(flag2);
		}
	}
}
