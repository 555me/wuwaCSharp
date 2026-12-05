using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.InputSetting;

public class FrenchLanguageKeyTrans : LanguageKeyTransBase
{
	protected override string GetOtherPcKey(PcKey config)
	{
		return config.FrenchKeyName;
	}

	public override string[] GetActionPcKeys(ActionMapping actionMappingConfig)
	{
		return actionMappingConfig.FrancePcKeys();
	}

	public override Dictionary<string, float> GetAxisPcKeys(AxisMapping axisMappingConfig)
	{
		return axisMappingConfig.FrancePcKeys();
	}

	public override Dictionary<string, string> GetCombinationActionPcKeys(CombinationAction combinationActionMappingConfig)
	{
		return combinationActionMappingConfig.FrancePcKeys();
	}

	public override string GetPcKeyIconPath(PcKey config)
	{
		if (!StringUtils.IsBlank(config.FrenchKeyIconPath))
		{
			return config.FrenchKeyIconPath;
		}
		return config.KeyIconPath;
	}
}
