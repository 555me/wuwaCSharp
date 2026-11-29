using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseResultOrganUnlockItem : GridProxyAbstract<ITrapDefenseResultUnlockInfo>
{
	protected ITrapDefenseResultUnlockInfo Data;

	protected TrapDefenseBuildingDevelopItemData OrganData;

	protected LevelSequencePlayer LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClicked));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetItem(3));
	}

	public override void Refresh(ITrapDefenseResultUnlockInfo data, bool isSelected, int gridIndex)
	{
		Data = data;
		if (data.Type == ETrapDefenseResultUnlockType.Organ || data.Type == ETrapDefenseResultUnlockType.OrganShare)
		{
			if (OrganData == null || OrganData.Id != data.Id)
			{
				ITrapDefenseMachineIdInfo trapDefenseMachineIdInfo = TrapDefenseModel.Instance.DecomposeMachineId(data.Id);
				OrganData = TrapDefenseBuildingDevelopItemData.Create(data.Id, trapDefenseMachineIdInfo.MachineType);
			}
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(data.IsFinish == true);
			}
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(data.IsNewUnlock == true);
			}
			SetTextureByPath(OrganData.GetIconPath(), GetTexture(1));
			Data.IsNewUnlock = null;
		}
	}

	private void OnClicked()
	{
		if (Data.Type == ETrapDefenseResultUnlockType.Organ)
		{
			UiManager.Instance.OpenView(EUiViewName.TrapDefenseBuildingMachineInfoView, OrganData);
		}
	}

	public void PlayUnlockAnim()
	{
		if (Data.Type == ETrapDefenseResultUnlockType.Organ)
		{
			LevelSequencePlayer.PlayOrReplaySequenceByName("Unlock");
		}
	}
}
