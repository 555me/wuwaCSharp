using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerMonsterDetailView : UiViewBase
{
	private static class EChildType
	{
		public const int MonsterScroll = 0;

		public const int PnlMonsterGroup = 1;
	}

	private GenericScrollViewNew<RoleTowerMonsterGroupItem, RoleTowerMonsterFloorData>? GroupList;

	private new RoleTowerMonsterDetailViewParams? OpenParam => base.OpenParam as RoleTowerMonsterDetailViewParams;

	public RoleTowerMonsterDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		GroupList = new GenericScrollViewNew<RoleTowerMonsterGroupItem, RoleTowerMonsterFloorData>(GetScrollViewWithScrollbar(0), () => new RoleTowerMonsterGroupItem());
	}

	protected override void OnBeforeShow()
	{
		RefreshGroupList();
	}

	private void RefreshGroupList()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		int num = OpenParam?.StageId ?? 0;
		if (num <= 0)
		{
			Log.Instance.Info((ELogModule)4, (ELogAuthor)5, "RoleTower.MonsterDetail 打开参数缺少 StageId", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int curSelectLevel = RoleTowerModel.Instance.CurSelectLevel;
		int stageSeqById = RoleTowerModel.Instance.GetStageSeqById(num);
		List<RoleTowerFloor> list = new List<RoleTowerFloor>(RoleTowerModel.Instance.GetFloorCfgListByStage(curSelectLevel, stageSeqById));
		list.Sort((RoleTowerFloor a, RoleTowerFloor b) => (a.FloorIndex == b.FloorIndex) ? (a.Branch - b.Branch) : (a.FloorIndex - b.FloorIndex));
		List<RoleTowerMonsterFloorData> list2 = new List<RoleTowerMonsterFloorData>();
		int num2 = int.MinValue;
		foreach (RoleTowerFloor item in list)
		{
			RoleTowerFloor current = item;
			bool showFloorTitle = current.FloorIndex != num2;
			num2 = current.FloorIndex;
			list2.Add(new RoleTowerMonsterFloorData
			{
				FloorId = current.Id,
				BranchId = current.Branch,
				ShowFloorTitle = showFloorTitle
			});
		}
		GroupList?.RefreshByData(list2);
	}
}
