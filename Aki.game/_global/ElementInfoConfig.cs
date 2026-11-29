using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class ElementInfoConfig : ConfigBase
{
	private static ElementInfoConfig? _Instance;

	public static ElementInfoConfig Instance => _Instance;

	public List<ElementInfo> GetConfigList(int[] idList)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		List<ElementInfo> list = new List<ElementInfo>();
		for (int i = 0; i < idList.Length; i++)
		{
			Nullable config = ConfigElementInfoById.GetConfig(idList[i], true);
			if (config.HasValue)
			{
				list.Add(config.Value);
			}
		}
		list.Sort((ElementInfo a, ElementInfo b) => a.Id.CompareTo(b.Id));
		return list;
	}

	public Nullable GetElementInfo(int elementId)
	{
		return ConfigElementInfoById.GetConfig(elementId, true);
	}

	public string? GetElementInfoValueByParam(int elementId, string? param, string tag)
	{
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0403: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Unknown result type (might be due to invalid IL or missing references)
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		Nullable elementInfo = GetElementInfo(elementId);
		if (!elementInfo.HasValue || param == null)
		{
			return null;
		}
		ElementInfo value;
		switch (param)
		{
		case "Describe":
			value = elementInfo.Value;
			return value.Describe;
		case "Name":
			value = elementInfo.Value;
			return value.Name;
		case "Icon":
			value = elementInfo.Value;
			return value.Icon;
		case "Icon2":
			value = elementInfo.Value;
			return value.Icon2;
		case "Icon3":
			value = elementInfo.Value;
			return value.Icon3;
		case "Icon4":
			value = elementInfo.Value;
			return value.Icon4;
		case "Icon4Pure":
			value = elementInfo.Value;
			return value.Icon4Pure;
		case "Icon5":
			value = elementInfo.Value;
			return value.Icon5;
		case "Icon6":
			value = elementInfo.Value;
			return value.Icon6;
		case "Icon7":
			value = elementInfo.Value;
			return value.Icon7;
		case "ElementChangeTexture":
			value = elementInfo.Value;
			return value.ElementChangeTexture;
		case "ElementEffectColor":
			value = elementInfo.Value;
			return value.ElementEffectColor;
		case "ElementColor":
			value = elementInfo.Value;
			return value.ElementColor;
		case "SkillTreeEffectColor":
			value = elementInfo.Value;
			return value.SkillTreeEffectColor;
		case "SkillTreeIconColor":
			value = elementInfo.Value;
			return value.SkillTreeIconColor;
		case "SkillTreeLineColor":
			value = elementInfo.Value;
			return value.SkillTreeLineColor;
		case "Effect":
			value = elementInfo.Value;
			return value.Effect;
		case "EffectTexturePath":
			value = elementInfo.Value;
			return value.EffectTexturePath;
		case "GachaElementBgSpritePath":
			value = elementInfo.Value;
			return value.GachaElementBgSpritePath;
		case "GachaSpritePath":
			value = elementInfo.Value;
			return value.GachaSpritePath;
		case "UltimateSkillColor":
			value = elementInfo.Value;
			return value.UltimateSkillColor;
		case "SkillEffectColor":
			value = elementInfo.Value;
			return value.SkillEffectColor;
		case "SkillButtonEffectPath":
			value = elementInfo.Value;
			return value.SkillButtonEffectPath;
		case "ElementBallEffectPath":
			value = elementInfo.Value;
			return value.ElementBallEffectPath;
		case "SpriteIcon1":
			value = elementInfo.Value;
			return value.SpriteIcon1;
		case "AudioEvent":
			value = elementInfo.Value;
			return value.AudioEvent;
		default:
			Log.Instance.Error((ELogModule)209, (ELogAuthor)10, "配置的表格字段查询到的资源路径不是字符串类型", new ReadOnlySpan<(string, object)>(("配置的表格字段", (object)tag)));
			return null;
		}
	}

	public string GetElementInfoLocalName(string name)
	{
		return ConfigMultiTextLang.GetLocalTextNew(name, (string)null);
	}

	public string GetElementInfoNameByElementId(int elementId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		ElementInfo value = GetElementInfo(elementId).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
	}

	public static ElementInfoConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ElementInfoConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ElementInfoConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
