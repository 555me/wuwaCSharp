using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

public class CollectBadgeSkillItem : GridProxyAbstract<BadgeGroupSkillData>
{
	private static class EComponents
	{
		public const int SpriteAll = 0;

		public const int TextName = 1;

		public const int TextDesc = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
	}

	public override void Refresh(BadgeGroupSkillData data, bool isSelected, int gridIndex)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		int groupId = data.GroupId;
		int skillId = data.SkillId;
		BadgeGroupCollectCountData badgeCollectCountByGroupId = PhantomArenaModel.Instance.GetBadgeCollectCountByGroupId(groupId);
		bool flag = badgeCollectCountByGroupId.Now >= badgeCollectCountByGroupId.Need;
		PhantomBattleSkill phantomBattleSkillConfig = PhantomArenaConfig.Instance.GetPhantomBattleSkillConfig(skillId);
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), phantomBattleSkillConfig.Name);
		bool flag2 = !flag;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
		UUIText text2 = GetText(2);
		bool flag3 = !flag;
		val = ((UUIItem)text).changeColor;
		((UUIItem)text2).SetChangeColor(flag3, ref val);
		LguiUtil.Instance.SetLocalTextNew(text2, phantomBattleSkillConfig.Desc, phantomBattleSkillConfig.DescParams());
		((UUIItem)GetSprite(0)).SetUIActive(flag);
	}

	public override void OnSelected(bool fireEvent)
	{
	}

	public override void OnDeselected(bool fireEvent)
	{
	}
}
