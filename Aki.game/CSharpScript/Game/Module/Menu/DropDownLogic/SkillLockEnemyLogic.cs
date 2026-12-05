using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Menu.DropDownLogic;

public class SkillLockEnemyLogic : DropDownLogicBase
{
	public override IReadOnlyList<object> GetDropDownDataList()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		List<SkillLockEnemyDropDownData> list = new List<SkillLockEnemyDropDownData>();
		Nullable menuConfigByFunctionId = MenuBaseConfig.Instance.GetMenuConfigByFunctionId(133);
		if (!menuConfigByFunctionId.HasValue)
		{
			return list;
		}
		MenuConfig value = menuConfigByFunctionId.Value;
		string[] array = value.OptionsName();
		for (int i = 0; i < array.Length; i++)
		{
			string textId = array[i];
			SkillLockEnemyDropDownData item = new SkillLockEnemyDropDownData(i, textId);
			list.Add(item);
		}
		return list;
	}

	public override TableTextArgNew GetDataTextId(object data, MenuData menuData)
	{
		return new TableTextArgNew(((SkillLockEnemyDropDownData)data).TextId);
	}

	public override void TriggerSelectChange(object data, MenuData menuData)
	{
		int targetConfig = MenuController.Instance.GetTargetConfig(menuData.FunctionId);
		int index = ((SkillLockEnemyDropDownData)data).Index;
		if (targetConfig != index)
		{
			GameSettingsManager.Instance.HandleValueChange(menuData.FunctionId, index, EGameSettingsApplyReason.WhenUi);
			MenuModel.Instance.IsEdited = true;
		}
	}

	public override int GetDefaultIndex(MenuData menuData)
	{
		return MenuController.Instance.GetTargetConfig(menuData.FunctionId);
	}
}
