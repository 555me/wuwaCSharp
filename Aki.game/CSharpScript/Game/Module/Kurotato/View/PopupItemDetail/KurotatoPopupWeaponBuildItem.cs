using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Kurotato.View.PopupItemDetail;

public class KurotatoPopupWeaponBuildItem : GridProxyAbstract<IKurotatoWeaponBuildInfoPanel>
{
	private enum EChildComp
	{
		TextName,
		PanelVerticalLayout,
		TextDesc
	}

	private GenericLayout<InfoItem, IInfoItemData>? BuildInfoLayout;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		BuildInfoLayout = new GenericLayout<InfoItem, IInfoItemData>((UUILayoutBase)(object)GetVerticalLayout(1), () => new InfoItem());
	}

	public override void Refresh(IKurotatoWeaponBuildInfoPanel data, bool isSelected, int gridIndex)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int weaponBuildLevelByBuildId = KurotatoModel.Instance.GetWeaponBuildLevelByBuildId(data.BuildId);
		KurotatoWeaponBuild value = KurotatoConfig.Instance.GetWeaponBuildById(data.BuildId).Value;
		GetText(0).ShowTextNew(value.Name);
		List<IReadOnlyList<int>> list = new List<IReadOnlyList<int>>
		{
			value.GetOneEffectsArray() ?? Array.Empty<int>(),
			value.GetTwoEffectsArray() ?? Array.Empty<int>(),
			value.GetThreeEffectArray() ?? Array.Empty<int>(),
			value.GetFourEffectArray() ?? Array.Empty<int>(),
			value.GetFiveEffectArray() ?? Array.Empty<int>(),
			value.GetSixEffectArray() ?? Array.Empty<int>()
		};
		List<IInfoItemData> list2 = new List<IInfoItemData>();
		for (int i = 0; i < list.Count; i++)
		{
			List<IKurotatoAttrDisplay> itemAttrDisplayList = KurotatoUtil.GetItemAttrDisplayList(list[i], colorCompare: true);
			List<string> list3 = new List<string>();
			foreach (IKurotatoAttrDisplay item in itemAttrDisplayList)
			{
				list3.Add(item.Text);
			}
			string description = string.Join(",", list3);
			InfoItemData infoItemData = new InfoItemData
			{
				Level = i + 1,
				Description = description,
				BuildLevel = weaponBuildLevelByBuildId,
				IsArrowLevel = false
			};
			if (!StringUtils.IsEmpty(infoItemData.Description))
			{
				list2.Add(infoItemData);
			}
		}
		int num = -1;
		for (int num2 = list2.Count - 1; num2 >= 0; num2--)
		{
			if (list2[num2].Level <= weaponBuildLevelByBuildId)
			{
				num = num2;
				break;
			}
		}
		if (num >= 0)
		{
			list2[num].IsArrowLevel = true;
		}
		BuildInfoLayout.RefreshByData(list2);
	}
}
