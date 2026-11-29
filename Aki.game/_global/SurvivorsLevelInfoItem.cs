using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class SurvivorsLevelInfoItem : GridProxyAbstract<ISurvivorsLevelInfo>
{
	private const string SPRITE_STATE_EASY = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_SurvivorLvItemBlur.SP_SurvivorLvItemBlur";

	private const string SPRITE_STATE_NORMAL = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_SurvivorLvItemPurple.SP_SurvivorLvItemPurple";

	private const string SPRITE_STATE_CHALLENGE = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_SurvivorLvItemRed.SP_SurvivorLvItemRed";

	private const string SPRITE_STATE_ICON_LOCK = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_IconSurvivorLvItemLock.SP_IconSurvivorLvItemLock";

	private const string SPRITE_STATE_ICON_NORMAL = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_IconSurvivorLvItemLv.SP_IconSurvivorLvItemLv";

	private const string SPRITE_STATE_ICON_ENDLESS = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_IconSurvivorLvItemBoss.SP_IconSurvivorLvItemBoss";

	private const string INFO_FINISHED = "SurvivorsLevelSelection_CustomsClearanceTips";

	private const string INFO_ENDLESS_OPEN = "SurvivorsLevelSelection_EndlessTips";

	private const string INFO_WAVE = "SurvivorsLevelSelection_ProgressTips";

	private const string INFO_LOCK_TIME = "SurvivorsLevelSelection_UnlockTimeTips";

	private const string INFO_KILL_COUNT = "SurvivorsLevelSelection_KillNumberTips";

	protected ISurvivorsLevelInfo? LevelInfo;

	protected LevelSequencePlayer? LevelSequencePlayer;

	private bool IsTimeUnlock;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		GetItem(7).SetUIActive(false);
	}

	public override void Refresh(ISurvivorsLevelInfo data, bool isSelected, int gridIndex)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		LevelInfo = data;
		Nullable survivorsLevel = SurvivorsRogueConfig.Instance.GetSurvivorsLevel(data.LevelId);
		if (survivorsLevel.HasValue)
		{
			if (data.IsEndlessMode)
			{
				RefreshEndlessMode(survivorsLevel.Value);
			}
			else
			{
				RefreshNormalMode(survivorsLevel.Value);
			}
			string text = ((gridIndex < 10) ? $"0{gridIndex}" : gridIndex.ToString());
			GetText(6).SetText(text, true);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text2 = GetText(2);
			SurvivorsLevel value = survivorsLevel.Value;
			instance.SetLocalTextNew(text2, value.Name);
			RefreshSpriteDiff(survivorsLevel.Value);
		}
	}

	private void RefreshEndlessMode(SurvivorsLevel levelConfig)
	{
		ModeInfo info = LevelInfo.Info;
		IsTimeUnlock = SurvivorsRogueModel.Instance.ActivityData.GetLevelTimeUnlockState(LevelInfo.LevelId);
		bool levelUnlockState = SurvivorsRogueModel.Instance.ActivityData.GetLevelUnlockState(LevelInfo.LevelId, isInfinite: true);
		bool flag = info.KillMonsterCount > 0;
		UUISprite sprite = GetSprite(1);
		UUIItem? item = GetItem(3);
		UUIItem item2 = GetItem(4);
		item.SetUIActive(levelUnlockState & flag);
		item2.SetUIActive(false);
		if (levelUnlockState)
		{
			List<string> list = new List<string>();
			string empty = string.Empty;
			if (!flag)
			{
				empty = "SurvivorsLevelSelection_EndlessTips";
			}
			else
			{
				empty = "SurvivorsLevelSelection_KillNumberTips";
				list.Add(info.KillMonsterCount.ToString());
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(5), empty, list.ToArray());
		}
		else
		{
			RefreshLockState();
		}
		SetSpriteByPath(levelUnlockState ? "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_IconSurvivorLvItemBoss.SP_IconSurvivorLvItemBoss" : "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_IconSurvivorLvItemLock.SP_IconSurvivorLvItemLock", sprite, setSize: false);
	}

	private void RefreshNormalMode(SurvivorsLevel levelConfig)
	{
		ModeInfo info = LevelInfo.Info;
		IsTimeUnlock = SurvivorsRogueModel.Instance.ActivityData.GetLevelTimeUnlockState(LevelInfo.LevelId);
		bool levelUnlockState = SurvivorsRogueModel.Instance.ActivityData.GetLevelUnlockState(LevelInfo.LevelId, isInfinite: false);
		bool isFinish = info.IsFinish;
		UUISprite sprite = GetSprite(1);
		UUIItem item = GetItem(3);
		UUIItem? item2 = GetItem(4);
		item.SetUIActive(false);
		item2.SetUIActive(levelUnlockState & isFinish);
		if (levelUnlockState)
		{
			List<string> list = new List<string>();
			string empty = string.Empty;
			if (isFinish)
			{
				empty = "SurvivorsLevelSelection_CustomsClearanceTips";
			}
			else
			{
				int maxWaveNumByLevelId = SurvivorsRogueConfig.Instance.GetMaxWaveNumByLevelId(LevelInfo.LevelId);
				empty = "SurvivorsLevelSelection_ProgressTips";
				list.Add(info.WaveId.ToString());
				list.Add(maxWaveNumByLevelId.ToString());
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(5), empty, list.ToArray());
		}
		else
		{
			RefreshLockState();
		}
		SetSpriteByPath(levelUnlockState ? "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_IconSurvivorLvItemLv.SP_IconSurvivorLvItemLv" : "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_IconSurvivorLvItemLock.SP_IconSurvivorLvItemLock", sprite, setSize: false);
	}

	private void RefreshSpriteDiff(SurvivorsLevel levelConfig)
	{
		string path = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_SurvivorLvItemBlur.SP_SurvivorLvItemBlur";
		switch ((ESurvivorsLevelDiff)levelConfig.Diff)
		{
		case ESurvivorsLevelDiff.Easy:
			path = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_SurvivorLvItemBlur.SP_SurvivorLvItemBlur";
			break;
		case ESurvivorsLevelDiff.Normal:
			path = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_SurvivorLvItemPurple.SP_SurvivorLvItemPurple";
			break;
		case ESurvivorsLevelDiff.Challenge:
			path = "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity27/Survivor/Level1/SP_SurvivorLvItemRed.SP_SurvivorLvItemRed";
			break;
		}
		SetSpriteByPath(path, GetSprite(0), setSize: false);
	}

	private void RefreshLockState(bool isInit = true)
	{
		int levelId = LevelInfo.LevelId;
		string levelUnlockRemainTime = SurvivorsRogueModel.Instance.ActivityData.GetLevelUnlockRemainTime(levelId);
		if (levelUnlockRemainTime != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "SurvivorsLevelSelection_UnlockTimeTips", new _003C_003Ez__ReadOnlySingleElementList<object>(levelUnlockRemainTime));
		}
		else if (isInit)
		{
			string textStringId = LevelGeneralCommons.GetConditionGroupHintText(LevelInfo.Info.ConditionGroupId) ?? string.Empty;
			LguiUtil.Instance.SetLocalTextNew(GetText(5), textStringId);
		}
	}

	public void SetSaveFile(SurvivorsActivityDefine.SurvivorsLevelInfo saveFile)
	{
		if (saveFile.LevelId == LevelInfo.LevelId)
		{
			GetItem(7).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(8), "SurvivorsExitPopup_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				saveFile.Batch.ToString(),
				saveFile.MaxBatch.ToString()
			}));
		}
		else
		{
			GetItem(7).SetUIActive(false);
		}
	}

	public void OnTick(float deltaTime)
	{
		if (LevelInfo != null && !IsTimeUnlock)
		{
			RefreshLockState(isInit: false);
		}
	}

	public void PlaySequenceByName(ESurvivorsLevelInfoSeqName seqName)
	{
		LevelSequencePlayer.PlayLevelSequenceByName(seqName.ToString(), blockClick: true);
	}

	public override object GetKey(ISurvivorsLevelInfo data, int displayIndex)
	{
		return data.LevelId;
	}
}
