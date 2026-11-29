using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SkillButtonCompose : UiPanelBase
{
	private enum ESkillDefine
	{
		EquipSkillIconTexture,
		EquipSkillButton
	}

	private int Id;

	private readonly Action ClickFunction;

	public SkillButtonCompose(UUIItem uiItem, Action onFunction)
	{
		ClickFunction = onFunction;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIButtonComponent)),
			(0, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClick)) };
	}

	public void Update(int id)
	{
		Id = id;
		if (Id == 0 || !PhantomBattleController.Instance.CheckIsMain(Id))
		{
			SetActive(visibility: false);
			return;
		}
		SetActive(visibility: true);
		RefreshTexture();
	}

	public void RefreshTexture()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		PhantomBattleData phantomItemDataByUniqueId = PhantomBattleController.Instance.GetPhantomItemDataByUniqueId(Id);
		if (phantomItemDataByUniqueId == null)
		{
			return;
		}
		PhantomBattleInstance phantomInstanceByItemId = PhantomBattleModel.Instance.GetPhantomInstanceByItemId(phantomItemDataByUniqueId.GetConfigId());
		if (phantomInstanceByItemId != null)
		{
			Nullable phantomSkillInfoByLevel = phantomInstanceByItemId.GetPhantomSkillInfoByLevel();
			if (phantomSkillInfoByLevel.HasValue)
			{
				PhantomSkill value = phantomSkillInfoByLevel.Value;
				SetTextureByPath(value.BattleViewIcon, GetTexture(0));
			}
		}
	}

	private void OnClick()
	{
		if (ClickFunction != null)
		{
			ClickFunction();
		}
	}
}
