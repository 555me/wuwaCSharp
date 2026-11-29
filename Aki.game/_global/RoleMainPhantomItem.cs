using System;
using System.Collections.Generic;
using UnrealEngine;

public class RoleMainPhantomItem : RolePhantomItem
{
	private enum EPhantomItemDefine
	{
		ItemButton,
		PhantomIconTexture,
		QualitySprite,
		EquipSkillItem,
		LevelItem,
		LevelText
	}

	private SkillButtonCompose? SkillButtonCompose;

	public RoleMainPhantomItem(UUIItem uiItem, Action<int> onFunction, EPhantomItemIndex index)
		: base(uiItem, onFunction, index)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClick)) };
	}

	protected override void OnStart()
	{
		SkillButtonCompose = new SkillButtonCompose(GetItem(3), OnClickSkillButton);
	}

	public override void UpdateItem(int id)
	{
		base.UpdateItem(id);
		SkillButtonCompose.Update(id);
	}
}
