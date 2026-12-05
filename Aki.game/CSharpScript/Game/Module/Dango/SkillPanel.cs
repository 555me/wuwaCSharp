using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Dango;

internal class SkillPanel : UiPanelBase
{
	public ESkillShowType SkillType;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public void Refresh(AbyssDangoRoleData data)
	{
		if (SkillType == ESkillShowType.Skill)
		{
			string skillDesc = data.GetSkillDesc();
			string[] skillDescAddition = data.GetSkillDescAddition();
			LguiUtil.Instance.SetLocalTextNew(GetText(1), skillDesc, skillDescAddition);
			SetActive(visibility: true);
			return;
		}
		string[] effectPassiveSkillDescList = data.GetEffectPassiveSkillDescList();
		string text = string.Empty;
		int num = effectPassiveSkillDescList.Length;
		for (int i = 0; i < num; i++)
		{
			text = text + effectPassiveSkillDescList[i] + ((i != num - 1) ? "\n\n" : string.Empty);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		SetActive(effectPassiveSkillDescList.Length != 0);
	}
}
