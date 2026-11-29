using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.InputSetting;

public class ThaiLanguageKeyTrans : LanguageKeyTransBase
{
	protected override string GetOtherPcKey(PcKey config)
	{
		return config.ThaiKeyName;
	}

	public override string[] GetActionPcKeys(ActionMapping actionMappingConfig)
	{
		return actionMappingConfig.ThaiPcKeys();
	}

	public override Dictionary<string, float> GetAxisPcKeys(AxisMapping axisMappingConfig)
	{
		return axisMappingConfig.ThaiPcKeys();
	}

	public override Dictionary<string, string> GetCombinationActionPcKeys(CombinationAction combinationActionMappingConfig)
	{
		return combinationActionMappingConfig.ThaiPcKeys();
	}

	public override string GetPcKeyIconPath(PcKey config)
	{
		if (!StringUtils.IsBlank(config.ThaiKeyIconPath))
		{
			return config.ThaiKeyIconPath;
		}
		return config.KeyIconPath;
	}
}
