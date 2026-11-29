using Aki.Config;

namespace CSharpScript.Game.Module.PhantomArena.Battle.Model;

public class PhantomArenaFieldData
{
	public PhantomCardData CardData;

	private int SealRemainRoundInternal;

	public int CardConfigId => CardData?.ConfigId ?? 0;

	public bool IsOwn
	{
		get
		{
			if (CardData == null)
			{
				return false;
			}
			return !CardData.IsNpcCard;
		}
	}

	public int ClickActiveSkillId => CardData?.ClickActiveSkillId ?? 0;

	public int CurrentCd => CardData?.SkillCd ?? 0;

	public int MaxCd => CardData?.SkillCdMax ?? 0;

	public int CurEffectCount => CardData?.CurEffectCount ?? 0;

	public int MaxEffectCount => CardData?.MaxEffectCount ?? 0;

	public bool HasClickActiveSkill => ClickActiveSkillId > 0;

	public bool HasCountSkill => CardData?.HasCountSkill ?? false;

	public bool IsCanInteractive
	{
		get
		{
			if (!HasClickActiveSkill)
			{
				return false;
			}
			if (IsInSkillCd)
			{
				return false;
			}
			return true;
		}
	}

	public string FieldName
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				return phantomBattleCardConfig.Name;
			}
			return "";
		}
	}

	public string FieldEffectResource
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardElement phantomBattleElementConfig = PhantomArenaConfig.Instance.GetPhantomBattleElementConfig(phantomBattleCardConfig.Element);
				return phantomBattleElementConfig.FieldActivateUi;
			}
			return "";
		}
	}

	public string FieldActivateMaterial
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardElement phantomBattleElementConfig = PhantomArenaConfig.Instance.GetPhantomBattleElementConfig(phantomBattleCardConfig.Element);
				return phantomBattleElementConfig.FieldActivateMaterial;
			}
			return "";
		}
	}

	public string FieldBg
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				return phantomBattleCardConfig.FieldBg;
			}
			return "";
		}
	}

	public string FieldElementNiagara
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardElement phantomBattleElementConfig = PhantomArenaConfig.Instance.GetPhantomBattleElementConfig(phantomBattleCardConfig.Element);
				return phantomBattleElementConfig.FieldElementNiagara;
			}
			return "";
		}
	}

	public string FieldActivateElementNiagara
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardElement phantomBattleElementConfig = PhantomArenaConfig.Instance.GetPhantomBattleElementConfig(phantomBattleCardConfig.Element);
				return phantomBattleElementConfig.FieldActivateElementNiagara;
			}
			return "";
		}
	}

	public string FieldAudio
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardElement phantomBattleElementConfig = PhantomArenaConfig.Instance.GetPhantomBattleElementConfig(phantomBattleCardConfig.Element);
				return phantomBattleElementConfig.FieldAudio;
			}
			return "";
		}
	}

	public string BaseColor
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.BaseColor;
			}
			return "";
		}
	}

	public string BackGroundColor
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.BackGroundColor;
			}
			return "";
		}
	}

	public string FieldIcon
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldIcon;
			}
			return "";
		}
	}

	public string FieldRing
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldRing;
			}
			return "";
		}
	}

	public string FieldActivateIcon
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldActivateIcon;
			}
			return "";
		}
	}

	public string FieldActivateRing
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldActivateRing;
			}
			return "";
		}
	}

	public string FieldButtonColor
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldButtonColor;
			}
			return "";
		}
	}

	public string FieldNorColor
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldNorColor;
			}
			return "";
		}
	}

	public string FieldActivateColor
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldActivateColor;
			}
			return "";
		}
	}

	public string FieldLightColor
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldLightColor;
			}
			return "";
		}
	}

	public string FieldReleaseColor
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldReleaseColor;
			}
			return "";
		}
	}

	public string FieldSkillTexRelease
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldSkillTexRelease;
			}
			return "";
		}
	}

	public string FieldSkillTexBg
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldSkillTexBg;
			}
			return "";
		}
	}

	public string FieldSkillTexIcon
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldSkillTexIcon;
			}
			return "";
		}
	}

	public string FieldTexSmokeColor
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (CardData != null)
			{
				PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(CardData.ConfigId);
				PhantomBattleCardEffect phantomBattleEffectConfig = PhantomArenaConfig.Instance.GetPhantomBattleEffectConfig(phantomBattleCardConfig.EffectId);
				return phantomBattleEffectConfig.FieldTexSmokeColor;
			}
			return "";
		}
	}

	public bool IsInSkillCd => CurrentCd > 0;

	public int SealRemainRound => SealRemainRoundInternal;

	public bool IsInSeal => SealRemainRoundInternal > 0;

	public void SetSealRemainRound(int remainRound)
	{
		if (CardData != null)
		{
			SealRemainRoundInternal = remainRound;
		}
	}

	public void SetCardData(PhantomCardData cardData)
	{
		CardData = cardData;
	}
}
