using System;
using Aki.Config;
using CSharpScript.Game.Module.Dango.DangoLogic;

public class DangoData
{
	public int Id;

	public string NameKey = string.Empty;

	public int DiceId;

	public int SkillId;

	public int ModelId;

	public string Icon = string.Empty;

	public string IconDamage = string.Empty;

	public string IconDamageLarge = string.Empty;

	public string IconAttack = string.Empty;

	public string IconAttackLarge = string.Empty;

	public string DangoSay = string.Empty;

	public string DangoVoice = string.Empty;

	public int ModelHeight;

	public Nullable DangoConfig;

	private DangoData(int id)
	{
		Id = id;
	}

	public static DangoData Create(int id)
	{
		DangoData dangoData = new DangoData(id);
		dangoData.Init();
		return dangoData;
	}

	private void Init()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoById = CSharpScript.Game.Module.Dango.DangoLogic.DangoConfig.Instance.GetDangoById(Id);
		if (dangoById.HasValue)
		{
			DangoConfig = dangoById.Value;
			Dango value = dangoById.Value;
			NameKey = value.Name;
			value = dangoById.Value;
			DiceId = value.DiceId;
			value = dangoById.Value;
			SkillId = value.SkillId;
			value = dangoById.Value;
			ModelId = value.ModelId;
			value = dangoById.Value;
			Icon = value.Icon;
			value = dangoById.Value;
			IconDamage = value.IconDamage;
			value = dangoById.Value;
			IconDamageLarge = value.IconDamageLarge;
			value = dangoById.Value;
			IconAttack = value.IconAttack;
			value = dangoById.Value;
			IconAttackLarge = value.IconAttackLarge;
			value = dangoById.Value;
			DangoSay = value.Dialog;
			value = dangoById.Value;
			DangoVoice = value.Audio;
			value = dangoById.Value;
			ModelHeight = value.ModelHeight;
		}
	}

	public Nullable GetDiceConfig()
	{
		return CSharpScript.Game.Module.Dango.DangoLogic.DangoConfig.Instance.GetDiceById(DiceId);
	}

	public Nullable GetSkillConfig()
	{
		return CSharpScript.Game.Module.Dango.DangoLogic.DangoConfig.Instance.GetDangoSkillById(SkillId);
	}

	public Nullable GetSkillEffectConfig()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillConfig = GetSkillConfig();
		if (!skillConfig.HasValue)
		{
			return null;
		}
		DangoConfig instance = CSharpScript.Game.Module.Dango.DangoLogic.DangoConfig.Instance;
		DangoSkill value = skillConfig.Value;
		return instance.GetDangoSkillEffectById(value.SkillEffect);
	}

	public string GetDangoActiveSkillDesc()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillConfig = GetSkillConfig();
		TextConfig instance = TextConfig.Instance;
		DangoSkill value = skillConfig.Value;
		string multiTextByKey = instance.GetMultiTextByKey(value.Name);
		TextConfig instance2 = TextConfig.Instance;
		value = skillConfig.Value;
		string multiTextByKey2 = instance2.GetMultiTextByKey(value.ActivateDesc);
		return TextConfig.Instance.GetMultiText("Dango_InGame_SkillActivated", multiTextByKey, multiTextByKey2);
	}
}
