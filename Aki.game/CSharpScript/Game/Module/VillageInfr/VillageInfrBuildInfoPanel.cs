using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrBuildInfoPanel : UiPanelBase
{
	private int SelectId;

	private EVillageInfrSelectType SelectType;

	private GenericLayout<VillageInfrMissionListItem, IVillageInfrBuildQuestParam>? MissionList;

	private GenericLayout<VillageInfrBuildInfoDescItem, string>? DescList;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIVerticalLayout)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIVerticalLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIVerticalLayout)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText))
		};
	}

	private InfrV2TreeBuild GetTreeConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return VillageInfrConfig.Instance.GetInfrTreeBuild(SelectId).Value;
	}

	private InfrV2Level GetVillageConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return VillageInfrConfig.Instance.GetInfrLevel(SelectId).Value;
	}

	private string GetDescription()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (SelectType == EVillageInfrSelectType.Tree)
		{
			InfrV2TreeBuild treeConfig = GetTreeConfig();
			return treeConfig.Description;
		}
		if (SelectType == EVillageInfrSelectType.Village)
		{
			InfrV2Level villageConfig = GetVillageConfig();
			return villageConfig.Description;
		}
		return "";
	}

	private string GetMapTexturePath()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (SelectType == EVillageInfrSelectType.Tree)
		{
			InfrV2TreeBuild treeConfig = GetTreeConfig();
			return treeConfig.InfoPicturePath;
		}
		if (SelectType == EVillageInfrSelectType.Village)
		{
			InfrV2Level villageConfig = GetVillageConfig();
			return villageConfig.InfoPicturePath;
		}
		return "";
	}

	private bool GetIsLock()
	{
		if (SelectType == EVillageInfrSelectType.Tree)
		{
			return !VillageInfrModel.Instance.GetTreeIsUnlock(SelectId);
		}
		return false;
	}

	private void SetOpenParam()
	{
		IVillageInfrBuildInfoParam villageInfrBuildInfoParam = OpenParam as IVillageInfrBuildInfoParam;
		SelectType = villageInfrBuildInfoParam.SelectType;
		SelectId = villageInfrBuildInfoParam.SelectId;
	}

	private void CreateMissionList()
	{
		MissionList = new GenericLayout<VillageInfrMissionListItem, IVillageInfrBuildQuestParam>((UUILayoutBase)(object)GetVerticalLayout(5), () => new VillageInfrMissionListItem());
	}

	private void CreateDescList()
	{
		DescList = new GenericLayout<VillageInfrBuildInfoDescItem, string>((UUILayoutBase)(object)GetVerticalLayout(9), () => new VillageInfrBuildInfoDescItem());
	}

	protected override void OnStart()
	{
		SetOpenParam();
		CreateMissionList();
		CreateDescList();
		Refresh();
	}

	public void Refresh(IVillageInfrBuildInfoParam? param = null)
	{
		if (param != null)
		{
			OpenParam = param;
			SetOpenParam();
		}
		RefreshEmpty();
		RefreshTitle();
		RefreshMap();
		RefreshDesc();
		RefreshMissionList();
	}

	private void RefreshEmpty()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		GetItem(0).SetUIActive(GetIsLock());
		if (GetIsLock())
		{
			InfrV2TreeBuild treeConfig = GetTreeConfig();
			int lockJumpId = treeConfig.LockJumpId;
			AccessPath value = SkipInterfaceConfig.Instance.GetAccessPathConfig(lockJumpId).Value;
			int questId = int.Parse(value.Val1);
			string questName = QuestNewModel.Instance.GetQuestName(questId);
			LguiUtil.Instance.SetLocalTextNew(GetText(13), "VillageInfr_Tree_LockingTips", new _003C_003Ez__ReadOnlySingleElementList<object>(questName));
		}
	}

	private void RefreshTitle()
	{
		if (GetIsLock())
		{
			GetItem(3).SetUIActive(false);
			return;
		}
		GetItem(3).SetUIActive(true);
		GetText(4).ShowTextNew(GetDescription());
	}

	private void RefreshMap()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (GetIsLock())
		{
			((ULGUIBehaviour)GetVerticalLayout(1)).RootUIComp.Get().SetUIActive(false);
			return;
		}
		((ULGUIBehaviour)GetVerticalLayout(1)).RootUIComp.Get().SetUIActive(true);
		SetTextureByPath(GetMapTexturePath(), GetTexture(2));
	}

	private void RefreshMissionList()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (GetIsLock() || SelectType == EVillageInfrSelectType.Village)
		{
			MissionList.SetActive(bActive: false);
			return;
		}
		MissionList.SetActive(bActive: true);
		List<IVillageInfrBuildQuestParam> list = new List<IVillageInfrBuildQuestParam>();
		InfrV2TreeBuild treeConfig = GetTreeConfig();
		int[] array = treeConfig.QuestAccessPath();
		foreach (int id in array)
		{
			list.Add(new VillageInfrBuildQuestParam
			{
				Id = id,
				SelectId = SelectId
			});
		}
		MissionList.RefreshByData(list);
	}

	private void RefreshDesc()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (GetIsLock() || SelectType == EVillageInfrSelectType.Tree)
		{
			GetItem(7).SetUIActive(false);
			GetItem(11).SetUIActive(false);
			return;
		}
		VillageInfrConfig instance = VillageInfrConfig.Instance;
		List<IVillageInfrTreeData> allTreeData = VillageInfrModel.Instance.GetAllTreeData();
		List<IVillageInfrTreeData> list = new List<IVillageInfrTreeData>();
		foreach (IVillageInfrTreeData item in allTreeData)
		{
			if ((int)item.Status != 2)
			{
				list.Add(item);
			}
		}
		list.Sort((IVillageInfrTreeData a, IVillageInfrTreeData b) => a.Id - b.Id);
		if (list.Count > 0)
		{
			GetItem(7).SetUIActive(true);
			GetItem(11).SetUIActive(false);
			List<string> list2 = new List<string>();
			foreach (IVillageInfrTreeData item2 in list)
			{
				InfrV2TreeBuild value = instance.GetInfrTreeBuild(item2.Id).Value;
				list2.Add(value.Name);
			}
			DescList.RefreshByData(list2);
		}
		else
		{
			GetItem(7).SetUIActive(false);
			GetItem(11).SetUIActive(true);
		}
	}
}
