using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Vision.View;

public class AttributePhantomItem : UiPanelBase
{
	private enum EAttributePhantomItem
	{
		EmptySprite,
		Texture,
		BgSprite,
		EquipSprite,
		Button
	}

	private Nullable CurrentFetter;

	public AttributePhantomItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(ClickButton));
		BtnBindInfo = list2;
	}

	private void ClickButton()
	{
		UiManager.Instance.OpenView(EUiViewName.PhantomBattleFettersObtainView, CurrentFetter);
	}

	public void Update(int monsterId, PhantomFetter fetterConfig)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		CurrentFetter = fetterConfig;
		if (PhantomBattleModel.Instance.GetIfHasMonsterInInventory(monsterId))
		{
			((UUIItem)GetTexture(1)).SetUIActive(true);
			Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(monsterId);
			MonsterInfoConfig instance = MonsterInfoConfig.Instance;
			CalabashDevelopReward value = calabashDevelopRewardByMonsterId.Value;
			string monsterIcon = instance.GetMonsterIcon(value.MonsterInfoId);
			SetTextureByPath(monsterIcon, GetTexture(1), EUiViewName.VisionEquipmentView);
			RoleInstance curSelectMainRoleInstance = RoleModel.Instance.GetCurSelectMainRoleInstance();
			((UUIItem)GetSprite(2)).useChangeColor = false;
			((UUIItem)GetSprite(3)).SetUIActive(PhantomBattleController.Instance.CheckIsEquipByMonsterId(monsterId, curSelectMainRoleInstance.GetRoleId()));
		}
		else
		{
			((UUIItem)GetTexture(1)).SetUIActive(false);
			((UUIItem)GetSprite(2)).useChangeColor = true;
		}
	}
}
