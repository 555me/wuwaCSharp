using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Menu.DropDownLogic;

public class LanguageLogic : DropDownLogicBase
{
	private readonly Dictionary<int, int> LanguageDefineTypeIndexMap = new Dictionary<int, int>();

	public override IReadOnlyList<object> GetDropDownDataList()
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		List<LanguageDefine> list = new List<LanguageDefine>();
		LanguageDefineTypeIndexMap.Clear();
		Dictionary<int, int> languageSortIdMap = new Dictionary<int, int>();
		int targetConfig = MenuController.Instance.GetTargetConfig(EFunction.TEXTLANGUAGE);
		foreach (LanguageDefine languageDefineDatum in MenuTool.GetLanguageDefineData())
		{
			int languageType = languageDefineDatum.LanguageType;
			Nullable languageDefineById = LanguageConfig.Instance.GetLanguageDefineById(languageType);
			if (!languageDefineById.HasValue)
			{
				Log.Instance.Error((ELogModule)205, (ELogAuthor)38, "设置系统语言定义不存在,请检查s.设置系统 LanguageDefine", new ReadOnlySpan<(string, object)>(("语言类型Id", (object)languageType)));
				continue;
			}
			LanguageDefine value;
			if (languageType != targetConfig)
			{
				value = languageDefineById.Value;
				if (!value.IsShow)
				{
					continue;
				}
			}
			list.Add(languageDefineDatum);
			Dictionary<int, int> dictionary = languageSortIdMap;
			value = languageDefineById.Value;
			dictionary[languageType] = value.SortId;
		}
		list.Sort((LanguageDefine a, LanguageDefine b) =>
		{
			if (!languageSortIdMap.TryGetValue(a.LanguageType, out var value2))
			{
				value2 = 0;
			}
			if (!languageSortIdMap.TryGetValue(b.LanguageType, out var value3))
			{
				value3 = 0;
			}
			return value2 - value3;
		});
		for (int num = 0; num < list.Count; num++)
		{
			LanguageDefineTypeIndexMap[list[num].LanguageType] = num;
		}
		List<object> list2 = new List<object>(list.Count);
		foreach (LanguageDefine item in list)
		{
			list2.Add(item);
		}
		return list2;
	}

	public override TableTextArgNew GetDataTextId(object data, MenuData menuData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		LanguageDefine val = (LanguageDefine)data;
		return new TableTextArgNew(menuData.OptionsNameList[val.LanguageType]);
	}

	public override void TriggerSelectChange(object data, MenuData menuData)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		int targetConfig = MenuController.Instance.GetTargetConfig(menuData.FunctionId);
		LanguageDefine val = (LanguageDefine)data;
		if (targetConfig != val.LanguageType)
		{
			GameSettingsManager.Instance.HandleValueChange(menuData.FunctionId, val.LanguageType, EGameSettingsApplyReason.WhenUi);
			MenuModel.Instance.IsEdited = true;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("选择语言", GameSettingsManager.Instance.GetLanguageCodeById(val.LanguageType));
			buffer[1] = ("实际语言", LanguageSystem.Instance.PackageLanguage);
			instance.Info((ELogModule)205, (ELogAuthor)10, "设置语言", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public override int GetDefaultIndex(MenuData menuData)
	{
		int targetConfig = MenuController.Instance.GetTargetConfig(menuData.FunctionId);
		if (!LanguageDefineTypeIndexMap.TryGetValue(targetConfig, out var value))
		{
			return 0;
		}
		return value;
	}
}
