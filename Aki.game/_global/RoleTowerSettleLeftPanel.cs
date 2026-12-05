using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerSettleLeftPanel : UiPanelBase
{
	private static class EChildType
	{
		public const int TxtRemainTime = 0;

		public const int TxtUseTime = 1;

		public const int ItemScroll = 2;

		public const int UiItemMonsterBattleTime = 3;
	}

	private GenericScrollViewNew<RoleTowerSettleTimeItem, RoleTowerWaveRecordData>? TimeList;

	private UUIInturnAnimController? TimeListAnim;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		TimeList = new GenericScrollViewNew<RoleTowerSettleTimeItem, RoleTowerWaveRecordData>(GetScrollViewWithScrollbar(2), () => new RoleTowerSettleTimeItem());
		AUIBaseActor val = ((UUIScrollViewComponent)GetScrollViewWithScrollbar(2)).Content.Get();
		UActorComponent obj = ((val != null) ? ((AActor)val).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass())) : null);
		TimeListAnim = (UUIInturnAnimController?)(object)((obj is UUIInturnAnimController) ? obj : null);
	}

	public void Refresh()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		RoleTowerSettleData lastSettle = RoleTowerModel.Instance.GetLastSettle();
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(RoleTowerTimeUtil.Format(lastSettle?.RemainTime ?? 0), true);
		}
		List<RoleTowerWaveRecordData> list = new List<RoleTowerWaveRecordData>(RoleTowerModel.Instance.GetBattleWaveRecords());
		list.Sort((RoleTowerWaveRecordData a, RoleTowerWaveRecordData b) =>
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			Nullable floorById = RoleTowerConfig.Instance.GetFloorById(a.FloorId);
			int num2;
			RoleTowerFloor valueOrDefault;
			if (!floorById.HasValue)
			{
				num2 = 0;
			}
			else
			{
				valueOrDefault = floorById.GetValueOrDefault();
				num2 = valueOrDefault.FloorIndex;
			}
			floorById = RoleTowerConfig.Instance.GetFloorById(b.FloorId);
			int num3;
			if (!floorById.HasValue)
			{
				num3 = 0;
			}
			else
			{
				valueOrDefault = floorById.GetValueOrDefault();
				num3 = valueOrDefault.FloorIndex;
			}
			int num4 = num3;
			return num2 - num4;
		});
		long num = 0L;
		foreach (RoleTowerWaveRecordData item in list)
		{
			num += item.CostTime;
		}
		UUIText text2 = GetText(1);
		if (text2 != null)
		{
			bool flag = num > 0;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(flag, ref val);
			text2.SetText(RoleTowerTimeUtil.FormatDeltaHud(num), true);
		}
		TimeList?.RefreshByData(list);
		UUIInturnAnimController? timeListAnim = TimeListAnim;
		if (timeListAnim != null)
		{
			timeListAnim.Play("", -1, false);
		}
	}
}
