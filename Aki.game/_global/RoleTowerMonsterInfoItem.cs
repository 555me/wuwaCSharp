using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerMonsterInfoItem : GridProxyAbstract<RoleTowerMonsterInfoData>
{
	private static class EChildType
	{
		public const int NameText = 0;

		public const int LevelText = 1;

		public const int IconTexture = 2;

		public const int ElementLayout = 3;
	}

	private GenericLayout<TowerElementItem, int>? ElementList;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIHorizontalLayout))
		};
	}

	protected override void OnStart()
	{
		ElementList = new GenericLayout<TowerElementItem, int>((UUILayoutBase)(object)GetHorizontalLayout(3), () => new TowerElementItem());
	}

	public override void Refresh(RoleTowerMonsterInfoData data, bool isSelected, int gridIndex)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		int monsterInfoId = data.MonsterInfoId;
		Nullable monsterInfoConfig = MonsterInfoConfig.Instance.GetMonsterInfoConfig(monsterInfoId);
		if (!monsterInfoConfig.HasValue)
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText("", true);
			}
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText("", true);
			}
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(false);
			}
			ElementList?.RefreshByData(new List<int>());
			Log.Instance.Info((ELogModule)4, (ELogAuthor)5, "RoleTower.MonsterInfo 无怪物信息配置", new ReadOnlySpan<(string, object)>(("monsterId", (object)monsterInfoId)));
			return;
		}
		MonsterInfo value = monsterInfoConfig.Value;
		UUIText? text3 = GetText(0);
		if (text3 != null)
		{
			text3.SetText(MonsterInfoConfig.Instance.GetMonsterName(monsterInfoId), true);
		}
		UUITexture? texture2 = GetTexture(2);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(true);
		}
		SetTextureByPath(MonsterInfoConfig.Instance.GetMonsterIcon(monsterInfoId), GetTexture(2));
		int[] array = value.ElementIdArray();
		ElementList?.RefreshByData((array != null) ? new List<int>(array) : new List<int>());
		UUIText? text4 = GetText(1);
		if (text4 != null)
		{
			text4.SetText($"Lv.{RoleTowerModel.Instance.GetCurLevelEntityLevel().GetValueOrDefault()}", true);
		}
	}

	public override object GetKey(RoleTowerMonsterInfoData data, int displayIndex)
	{
		return displayIndex;
	}
}
