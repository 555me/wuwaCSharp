using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.InputSetting;

public abstract class LanguageKeyTransBase
{
	private readonly Dictionary<string, string> NormalToOtherPcKeysMap = new Dictionary<string, string>();

	private readonly Dictionary<string, string> OtherToNormalPcKeysMap = new Dictionary<string, string>();

	public void InitPcKeysByConfig(PcKey config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		string otherPcKey = GetOtherPcKey(config);
		if (!StringUtils.IsBlank(otherPcKey))
		{
			NormalToOtherPcKeysMap[config.KeyName] = otherPcKey;
			OtherToNormalPcKeysMap[otherPcKey] = config.KeyName;
		}
	}

	protected abstract string GetOtherPcKey(PcKey config);

	public abstract string[] GetActionPcKeys(ActionMapping actionMappingConfig);

	public abstract Dictionary<string, float> GetAxisPcKeys(AxisMapping axisMappingConfig);

	public abstract Dictionary<string, string> GetCombinationActionPcKeys(CombinationAction combinationActionMappingConfig);

	public abstract string GetPcKeyIconPath(PcKey config);

	public string GetNormalToOtherPcKeysMap(string keyName)
	{
		if (NormalToOtherPcKeysMap.TryGetValue(keyName, out string value))
		{
			return value;
		}
		return keyName;
	}

	public string GetOtherToNormalPcKeysMap(string keyName)
	{
		if (OtherToNormalPcKeysMap.TryGetValue(keyName, out string value))
		{
			return value;
		}
		return keyName;
	}
}
