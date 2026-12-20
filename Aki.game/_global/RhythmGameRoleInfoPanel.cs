using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RhythmGameRoleInfoPanel : UiPanelBase
{
	private enum EComponent
	{
		IconRole,
		InfoItem,
		RoleSkillText
	}

	private readonly int RhythmGameRoleFeverAudioDelayTime = 4000;

	private string RoleSkillAudio = "";

	private int roleId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText))
		};
	}

	protected override void OnBeforeShow()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		int? num = OpenParam as int?;
		if (!num.HasValue)
		{
			Log.Instance.Error((ELogModule)328, (ELogAuthor)59, "RhythmGameRoleInfoPanel OpenParam is undefined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		roleId = num.Value;
		Nullable rhythmRoleById = RhythmShipConfig.Instance.GetRhythmRoleById(roleId);
		if (rhythmRoleById.HasValue)
		{
			RhythmRole value = rhythmRoleById.Value;
			RoleSkillAudio = value.RoleSkillMusic;
			value = rhythmRoleById.Value;
			SetTextureShowUntilLoaded(value.RoleHeadTexture2, GetTexture(0));
			GetItem(1).SetUIActive(false);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(2);
			value = rhythmRoleById.Value;
			instance.SetLocalTextNew(text, value.RoleSkillText);
		}
	}

	protected override void OnAfterShow()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(roleId != 0);
		}
	}

	public void ShowRoleFeverInfo()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		GetItem(1).SetUIActive(true);
		if (RoleSkillAudio != "")
		{
			RhythmGameController.Instance.PlayRoleFeverAudio(RoleSkillAudio);
		}
		TimerSystemInstance? rhythmGameTimerSystem = RhythmGameController.Instance.RhythmGameTimerSystem;
		if (rhythmGameTimerSystem != null)
		{
			rhythmGameTimerSystem.Delay((TTimerAction)((float _) =>
			{
				GetItem(1).SetUIActive(false);
			}), (float)RhythmGameRoleFeverAudioDelayTime, (Stat)null, (string)null, true, 1f);
		}
	}
}
