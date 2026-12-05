using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.SkillButtonUi;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSetSkillButtonEffect : LevelEventBase
{
	public LevelEventSetSkillButtonEffect(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected I4, but got Unknown
		if (inParams == null)
		{
			return;
		}
		SetSkillBtnEffect val = (SetSkillBtnEffect)(object)((inParams is SetSkillBtnEffect) ? inParams : null);
		IMusicBattleBtnEffect skillBtnEffectData = val.SkillBtnEffectData;
		ESkillButtonExtraEffect eSkillButtonExtraEffect = ESkillButtonExtraEffect.None;
		if ((int)((ISkillBtnEffectBase)skillBtnEffectData).Type == 0)
		{
			eSkillButtonExtraEffect = ESkillButtonExtraEffect.Rhythm;
		}
		if (eSkillButtonExtraEffect != ESkillButtonExtraEffect.None)
		{
			if ((int)val.SkillBtnType == 1001)
			{
				BattleUiControl.Instance.PlayConcertoExtraEffect(eSkillButtonExtraEffect, val.Time);
			}
			else
			{
				SkillButtonUiController.Instance.PlayExtraEffect((ESkillButtonType)val.SkillBtnType, eSkillButtonExtraEffect, val.Time);
			}
		}
	}
}
