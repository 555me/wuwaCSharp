using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonSkillIconItem : UiPanelBase
{
	private enum ECommonSkillItem
	{
		SkillIcon
	}

	public CommonSkillIconItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUITexture)) };
	}

	public void UpdateItem(string path)
	{
		UUITexture texture = GetTexture(0);
		if (!string.IsNullOrEmpty(path))
		{
			SetTextureByPath(path, texture);
			SetActive(visibility: true);
		}
		else
		{
			SetActive(visibility: false);
		}
	}
}
