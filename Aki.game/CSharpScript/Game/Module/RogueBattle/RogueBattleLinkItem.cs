using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleLinkItem : UiPanelBase
{
	private LevelSequencePlayer? LevelSequencePlayer;

	public Action? OnClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnSelf)) };
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	private void OnBtnSelf()
	{
		OnClickCallBack?.Invoke();
	}

	private bool IsAnyBondLinkCanActivate()
	{
		foreach (RoleBondInfo allOwnedRoleBondDatum in RogueBattleModel.Instance.GetAllOwnedRoleBondData())
		{
			if (RogueBattleModel.Instance.IsBondLinkCanActivate(allOwnedRoleBondDatum.ConfigId))
			{
				return true;
			}
		}
		return false;
	}

	public void RefreshLinkInfo(int formationIndex)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		RogueResFormation formationDataByIndex = RogueBattleModel.Instance.GetFormationDataByIndex(formationIndex);
		if (formationDataByIndex == null)
		{
			return;
		}
		int linkId = formationDataByIndex.LinkId;
		if (linkId == 0)
		{
			bool flag = IsAnyBondLinkCanActivate();
			string textStringId = (flag ? "RogueRes_LinkActHint_Desc" : "RogueBattle_TeamEdit_LinkLock");
			LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_TeamRoleSkillNone");
			SetTextureShowUntilLoaded(resourcePath, GetTexture(2));
			GetItem(3).SetUIActive(flag);
			GetItem(4).SetUIActive(flag);
			if (flag)
			{
				if (LevelSequencePlayer.GetCurrentSequence() == "Loop")
				{
					LevelSequencePlayer.ReplaySequenceByKey("Loop");
				}
				else
				{
					LevelSequencePlayer.StopPlayingSequence();
					LevelSequencePlayer.PlayLevelSequenceByName("Loop");
				}
			}
			else
			{
				LevelSequencePlayer?.StopSequenceByKey("Loop", needEvent: false, toLastFrame: true);
			}
		}
		else
		{
			Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(linkId);
			RogueResBond value = rogueResBond.Value;
			SetTextureShowUntilLoaded(value.Icon, GetTexture(2));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			TextConfig instance2 = TextConfig.Instance;
			value = rogueResBond.Value;
			instance.SetLocalTextNew(text, "RogueBattle_TeamEdit_LinkUnlock", new _003C_003Ez__ReadOnlySingleElementList<object>(instance2.GetMultiText(value.Name)));
			GetItem(3).SetUIActive(true);
			GetItem(4).SetUIActive(true);
			LevelSequencePlayer?.StopSequenceByKey("Loop", needEvent: false, toLastFrame: true);
		}
		EventSystem.Instance.Emit(EEventName.RogueTeamEditViewLinkBtnRefresh, linkId != 0);
	}
}
