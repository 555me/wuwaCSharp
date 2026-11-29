using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseResultUnlockTab : GridProxyAbstract<ITrapDefenseResultUnlockTab>
{
	internal class EUnlockTab
	{
		public const int Title = 0;

		public const int OrganLayout = 1;

		public const int OrganItem = 2;

		public const int BdLayout = 3;

		public const int BdItem = 4;
	}

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<ETrapDefenseResultUnlockType, string> tabTypeTxtMap = new Dictionary<ETrapDefenseResultUnlockType, string>
	{
		{
			ETrapDefenseResultUnlockType.Organ,
			"TowerDefense_Ending_GainBuilding_Text"
		},
		{
			ETrapDefenseResultUnlockType.OrganShare,
			"TowerDefense_Ending_GainBuildingShare_Text"
		},
		{
			ETrapDefenseResultUnlockType.Bd,
			"TowerDefense_Ending_GainSchool_Text"
		},
		{
			ETrapDefenseResultUnlockType.BdShare,
			"TowerDefense_Ending_GainSchoolShare_Text"
		}
	};

	protected GenericLayout<TrapDefenseResultOrganUnlockItem, ITrapDefenseResultUnlockInfo> OrganLayout;

	protected GenericLayout<TrapDefenseResultBdUnlockItem, ITrapDefenseResultUnlockInfo> BdLayout;

	public bool IsShared;

	private bool IsUnlockAnim;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIGridLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIGridLayout? gridLayout = GetGridLayout(1);
		Func<TrapDefenseResultOrganUnlockItem> gridProxyCreateFunction = CreateOrganItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		OrganLayout = new GenericLayout<TrapDefenseResultOrganUnlockItem, ITrapDefenseResultUnlockInfo>((UUILayoutBase)(object)gridLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIGridLayout? gridLayout2 = GetGridLayout(3);
		Func<TrapDefenseResultBdUnlockItem> gridProxyCreateFunction2 = CreateBdItem;
		AActor owner2 = ((UActorComponent)GetItem(4)).GetOwner();
		BdLayout = new GenericLayout<TrapDefenseResultBdUnlockItem, ITrapDefenseResultUnlockInfo>((UUILayoutBase)(object)gridLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
	}

	public override void Refresh(ITrapDefenseResultUnlockTab data, bool isSelected, int gridIndex)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		ETrapDefenseResultUnlockType type = data.Type;
		string textStringId = tabTypeTxtMap[type];
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textStringId);
		bool flag = type == ETrapDefenseResultUnlockType.Organ || type == ETrapDefenseResultUnlockType.OrganShare;
		IsUnlockAnim = type == ETrapDefenseResultUnlockType.Organ || type == ETrapDefenseResultUnlockType.Bd;
		((ULGUIBehaviour)GetGridLayout(1)).RootUIComp.Get().SetUIActive(flag);
		((ULGUIBehaviour)GetGridLayout(3)).RootUIComp.Get().SetUIActive(!flag);
		IsShared = type == ETrapDefenseResultUnlockType.OrganShare || type == ETrapDefenseResultUnlockType.BdShare;
		if (flag)
		{
			OrganLayout.RefreshByData(data.DataList, null, playGridAnim: true);
		}
		else
		{
			BdLayout.RefreshByData(data.DataList, null, playGridAnim: true);
		}
	}

	public void PlayUnlockAnim()
	{
		if (!IsUnlockAnim)
		{
			return;
		}
		foreach (TrapDefenseResultOrganUnlockItem layoutItem in OrganLayout.GetLayoutItemList())
		{
			layoutItem.PlayUnlockAnim();
		}
		foreach (TrapDefenseResultBdUnlockItem layoutItem2 in BdLayout.GetLayoutItemList())
		{
			layoutItem2.PlayUnlockAnim();
		}
	}

	private TrapDefenseResultOrganUnlockItem CreateOrganItem()
	{
		return new TrapDefenseResultOrganUnlockItem();
	}

	private TrapDefenseResultBdUnlockItem CreateBdItem()
	{
		return new TrapDefenseResultBdUnlockItem();
	}
}
