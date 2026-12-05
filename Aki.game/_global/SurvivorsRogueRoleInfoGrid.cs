using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsRogueRoleInfoGrid : UiPanelBase
{
	private const string SURVIVORS_LV_KEY = "SurvivorsCombat_Lv";

	private const string SEQ_PRE_SELECT = "PreArm";

	private const string SEQ_LEVEL_UP = "LevelUp";

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnRoleClick)) };
	}

	private void OnBtnRoleClick()
	{
		SurvivorsTabMainViewData param = new SurvivorsTabMainViewData
		{
			SkipTabType = ETabType.Role
		};
		UiManager.Instance.OpenView(EUiViewName.SurvivorsTabMainView, param);
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		SetSelectOn(bUp: false);
	}

	public void Refresh(int roleId, int lv)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(roleId);
		if (survivorsRole.HasValue)
		{
			RoleModel instance = RoleModel.Instance;
			SurvivorsRole value = survivorsRole.Value;
			Nullable val = instance.GetRoleDataById(value.TrialRoleId)?.GetRoleConfig();
			if (val.HasValue)
			{
				RoleInfo value2 = val.Value;
				SetRoleIcon(value2.RoleHeadIconCircle, GetTexture(1), roleId);
				LguiUtil.Instance.SetLocalTextNew(GetText(3), "SurvivorsCombat_Lv", new _003C_003Ez__ReadOnlySingleElementList<object>(lv));
				((UUIItem)GetText(3)).SetUIActive(true);
			}
		}
	}

	public void SetSelectOn(bool bUp)
	{
		GetItem(2).SetUIActive(bUp);
		if (bUp)
		{
			LevelSequencePlayer.PlayOrReplaySequenceByName("PreArm");
		}
		else
		{
			LevelSequencePlayer.StopSequenceByKey("PreArm", needEvent: false, toLastFrame: true);
		}
	}

	public void SetLevelUp()
	{
		LevelSequencePlayer.StopSequenceByKey("PreArm", needEvent: false, toLastFrame: true);
		LevelSequencePlayer.PlayOrReplaySequenceByName("LevelUp");
	}
}
