using System;

public class FeatureRestrictionTemplate : IStaticVariableResetter
{
	private int ClientFeatureMasks;

	private readonly int ServerFeatureMasks;

	private readonly EFeatureParseMode ParseMode = EFeatureParseMode.All;

	private readonly EForceMode ForceMode;

	private static FeatureRestrictionTemplate? TemplateForPioneerClientCore;

	public static FeatureRestrictionTemplate TemplateForPioneerClient
	{
		get
		{
			if (TemplateForPioneerClientCore != null)
			{
				return TemplateForPioneerClientCore;
			}
			FeatureRestrictionTemplate featureRestrictionTemplate = new FeatureRestrictionTemplate(EFeatureParseMode.ClientOnly);
			featureRestrictionTemplate.AddClientMask(EClientFeature.Pioneer);
			TemplateForPioneerClientCore = featureRestrictionTemplate;
			return featureRestrictionTemplate;
		}
	}

	static FeatureRestrictionTemplate()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private FeatureRestrictionTemplate(EFeatureParseMode parseMode, EForceMode forceMode = EForceMode.None)
	{
		ParseMode = parseMode;
		ForceMode = forceMode;
	}

	private void AddClientMask(EClientFeature mask)
	{
		ClientFeatureMasks |= (int)mask;
	}

	private bool CheckByMask(int current, int mask)
	{
		return (current & mask) == mask;
	}

	private int ParseCurrentClient()
	{
		int num = 0;
		CommonConfig instance = CommonConfig.Instance;
		if (instance != null && instance.GetPioneerFlag() == true)
		{
			num |= 8;
		}
		return num;
	}

	private int ParseCurrentServer()
	{
		return 0 | 0;
	}

	public bool Check()
	{
		switch (ForceMode)
		{
		case EForceMode.White:
			return true;
		case EForceMode.Black:
			return false;
		default:
			switch (ParseMode)
			{
			case EFeatureParseMode.ClientOnly:
				return CheckByMask(ParseCurrentClient(), ClientFeatureMasks);
			case EFeatureParseMode.ServerOnly:
				return CheckByMask(ParseCurrentServer(), ServerFeatureMasks);
			case EFeatureParseMode.All:
				if (CheckByMask(ParseCurrentClient(), ClientFeatureMasks))
				{
					return CheckByMask(ParseCurrentServer(), ServerFeatureMasks);
				}
				return false;
			default:
				return false;
			}
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		TemplateForPioneerClientCore = null;
	}
}
