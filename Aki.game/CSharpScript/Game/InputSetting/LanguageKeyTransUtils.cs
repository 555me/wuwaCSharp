using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.InputSetting;

public class LanguageKeyTransUtils : IStaticVariableResetter
{
	private static Dictionary<EKeyboardPrimaryLangId, LanguageKeyTransBase> KeyTransMap;

	static LanguageKeyTransUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	private static void CreateKeyTransMap()
	{
		KeyTransMap[EKeyboardPrimaryLangId.Default] = new DefaultLanguageKeyTrans();
		KeyTransMap[EKeyboardPrimaryLangId.French] = new FrenchLanguageKeyTrans();
		KeyTransMap[EKeyboardPrimaryLangId.Thai] = new ThaiLanguageKeyTrans();
	}

	private static void InitPcKeysByConfig()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PcKey> pcKeyConfigList = InputSettingsConfig.Instance.GetPcKeyConfigList();
		if (pcKeyConfigList == null)
		{
			return;
		}
		for (int i = 0; i < pcKeyConfigList.Count; i++)
		{
			PcKey config = pcKeyConfigList[i];
			foreach (LanguageKeyTransBase value in KeyTransMap.Values)
			{
				value.InitPcKeysByConfig(config);
			}
		}
	}

	public static void Initialize()
	{
		CreateKeyTransMap();
		InitPcKeysByConfig();
	}

	public static LanguageKeyTransBase GetKeyTrans(EKeyboardPrimaryLangId langId)
	{
		if (KeyTransMap.TryGetValue(langId, out LanguageKeyTransBase value))
		{
			return value;
		}
		return KeyTransMap[EKeyboardPrimaryLangId.Default];
	}

	public static void CreateStaticDefaultValue()
	{
		KeyTransMap = new Dictionary<EKeyboardPrimaryLangId, LanguageKeyTransBase>();
	}

	public static void ResetStaticDefaultValue()
	{
		KeyTransMap = null;
	}
}
