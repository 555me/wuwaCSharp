using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LordMonsterItem : UiPanelBase
{
	private class EChildType
	{
		public const int NameText = 0;

		public const int LevelText = 1;

		public const int MonsterTexture = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture))
		};
	}

	public void SetMonsterInfo(int monsterId, int level)
	{
		string monsterIcon = MonsterInfoConfig.Instance.GetMonsterIcon(monsterId);
		SetTextureByPath(monsterIcon, GetTexture(2));
		string monsterName = MonsterInfoConfig.Instance.GetMonsterName(monsterId);
		GetText(0).SetText(monsterName, true);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_InstanceDungeonRecommendLevel_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
	}
}
