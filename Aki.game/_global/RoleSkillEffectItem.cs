using System;
using System.Collections.Generic;
using System.Text;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleSkillEffectItem : UiPanelBase
{
	private enum ERoleSkillEffectItemDefine
	{
		EffectText,
		EffectCurrentValue,
		EffectNextValue
	}

	public RoleSkillEffectItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public void UpdateItem(OneSkillEffect currentValue, OneSkillEffect nextValue)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleSkillDescriptionConfigById = RoleSkillConfig.Instance.GetRoleSkillDescriptionConfigById(currentValue.Id);
		if (roleSkillDescriptionConfigById.HasValue)
		{
			SkillDescription value = roleSkillDescriptionConfigById.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.AttributeName, (string)null);
			GetText(0).SetText(localTextNew ?? "", true);
			GetText(1).SetText(GetAttrValueStr(roleSkillDescriptionConfigById.Value, currentValue), true);
			GetText(2).SetText(GetAttrValueStr(roleSkillDescriptionConfigById.Value, nextValue), true);
		}
	}

	public string GetAttrValueStr(SkillDescription skillDescription, OneSkillEffect value)
	{
		string text = "";
		if (!string.IsNullOrEmpty(skillDescription.Description))
		{
			string format = ConfigMultiTextLang.GetLocalTextNew(skillDescription.Description, (string)null) ?? "";
			object[] args = value.Desc.ToArray();
			return string.Format(format, args);
		}
		StringBuilder stringBuilder = new StringBuilder();
		int count = value.Desc.Count;
		for (int i = 0; i < count; i++)
		{
			stringBuilder.Append(value.Desc[i]);
		}
		return stringBuilder.ToString();
	}
}
