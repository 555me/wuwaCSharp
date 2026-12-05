using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class HonamiStoryEquipItemInfoItem : GridProxyAbstract<IHonamiStoryTipsBuffInfo>
{
	internal enum EHonamiStoryEquipItemInfoItemComponent
	{
		TitleText,
		DescText,
		ActiveSprite,
		NonActiveSprite,
		TipSprite,
		SuitActiveItem,
		SuitNumText
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText))
		};
	}

	public override void Refresh(IHonamiStoryTipsBuffInfo buffInfo, bool isSelected, int gridIndex)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = true;
		Nullable honamiStoryBuffTemp = HonamiStoryConfig.Instance.GetHonamiStoryBuffTemp(buffInfo.BuffId);
		if (honamiStoryBuffTemp.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			HonamiStoryBuffTemp value = honamiStoryBuffTemp.Value;
			instance.SetLocalTextNew(text, "HonamiStory_EquipEffect", new _003C_003Ez__ReadOnlySingleElementList<object>(new TableTextArgNew(value.Name)));
			UUIText text2 = GetText(0);
			if (text2 != null)
			{
				bool flag2 = flag;
				Nullable val = ((UUIItem)text2).changeColor;
				((UUIItem)text2).SetChangeColor(flag2, ref val);
			}
			bool flag3 = false;
			flag3 = ((!buffInfo.FromTeamView) ? LocalStorage.GetPlayer(ELocalStoragePlayerKey.HonamiStorySkillDescMode, defaultValue: false) : RoleModel.Instance.IsShowSkillResume);
			string text3;
			if (flag3)
			{
				value = honamiStoryBuffTemp.Value;
				text3 = value.DescSimple;
			}
			else
			{
				value = honamiStoryBuffTemp.Value;
				text3 = value.Desc;
			}
			string textStringId = text3;
			string[] array;
			if (flag3)
			{
				value = honamiStoryBuffTemp.Value;
				array = value.DescSimpleArgs();
			}
			else
			{
				value = honamiStoryBuffTemp.Value;
				array = value.DescArgs();
			}
			string[] array2 = array;
			if (array2 != null && array2.Length != 0)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId, array2);
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId);
			}
			UUIText text4 = GetText(1);
			if (text4 != null)
			{
				bool flag4 = flag;
				Nullable val = ((UUIItem)text4).changeColor;
				((UUIItem)text4).SetChangeColor(flag4, ref val);
			}
			((UUIItem)GetSprite(2)).SetUIActive(flag);
			((UUIItem)GetSprite(3)).SetUIActive(!flag);
			GetItem(5).SetUIActive(false);
			((UUIItem)GetText(6)).SetUIActive(false);
		}
	}
}
