using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.InputSetting;

public class DefaultLanguageKeyTrans : LanguageKeyTransBase
{
	protected override string GetOtherPcKey(PcKey config)
	{
		return config.KeyName;
	}

	public override string[] GetActionPcKeys(ActionMapping actionMappingConfig)
	{
		return actionMappingConfig.PcKeys();
	}

	public override Dictionary<string, float> GetAxisPcKeys(AxisMapping axisMappingConfig)
	{
		return axisMappingConfig.PcKeys();
	}

	public override Dictionary<string, string> GetCombinationActionPcKeys(CombinationAction combinationActionMappingConfig)
	{
		return combinationActionMappingConfig.PcKeys();
	}

	public override string GetPcKeyIconPath(PcKey config)
	{
		return config.KeyIconPath;
	}
}
