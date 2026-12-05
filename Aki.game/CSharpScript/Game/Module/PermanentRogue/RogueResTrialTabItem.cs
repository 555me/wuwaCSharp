using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResTrialTabItem : GridProxyAbstract<ERogueResTrialType>
{
	public int SeasonId;

	private GenericLayout<RogueResTrialRoleItem, int>? Layout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIGridLayout)),
			(3, typeof(UUIItem)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<RogueResTrialRoleItem, int>((UUILayoutBase)(object)GetGridLayout(2), InitRoleGrid);
	}

	public override void Refresh(ERogueResTrialType data, bool isSelected, int gridIndex)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		List<int> trailRole = ActivityPermanentRogueModel.Instance.GetTrailRole(SeasonId, data);
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		List<int> list = new List<int>();
		foreach (int item2 in trailRole)
		{
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(item2);
			if (!RoleModel.Instance.IsMainRole(baseRoleId))
			{
				list.Add(item2);
				continue;
			}
			MainRoleConfig value = RoleConfig.Instance.GetMainRoleById(baseRoleId).Value;
			if (value.Gender == (int)playerGender)
			{
				list.Add(item2);
			}
		}
		Layout?.RefreshByData(list);
		FColor color = FColor.FromHex(_003CRogueResTrialPopView_003EFDADFB2A9BC14ABAED9384706B037305D07C2C04A563EB30B9F601FAE7EC4A498__TabColorMap.GetColor(data));
		UUISprite? sprite = GetSprite(4);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(color);
		}
		FColor color2 = FColor.FromHex(_003CRogueResTrialPopView_003EFDADFB2A9BC14ABAED9384706B037305D07C2C04A563EB30B9F601FAE7EC4A498__TxtColorMap.GetColor(data));
		((UUIItem)GetText(1)).SetColor(color2);
		UUIItem? item = GetItem(6);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIText? text = GetText(5);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		if (data == ERogueResTrialType.Dynamic)
		{
			string trailRemainTime = ActivityPermanentRogueModel.Instance.GetTrailRemainTime(SeasonId);
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.SetText(trailRemainTime, true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(1), _003CRogueResTrialPopView_003EFDADFB2A9BC14ABAED9384706B037305D07C2C04A563EB30B9F601FAE7EC4A498__TabTextMap.GetText(data));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), _003CRogueResTrialPopView_003EFDADFB2A9BC14ABAED9384706B037305D07C2C04A563EB30B9F601FAE7EC4A498__TabTextMap.GetText(data));
		}
	}

	private RogueResTrialRoleItem InitRoleGrid()
	{
		return new RogueResTrialRoleItem();
	}
}
