using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerSettleTimeItem : GridProxyAbstract<RoleTowerWaveRecordData>
{
	private static class EChildType
	{
		public const int TxtName = 0;

		public const int TxtValue = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	public override void Refresh(RoleTowerWaveRecordData data, bool isSelected, int gridIndex)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Nullable floorById = RoleTowerConfig.Instance.GetFloorById(data.FloorId);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(0);
		object textStringId;
		if (!floorById.HasValue)
		{
			textStringId = null;
		}
		else
		{
			RoleTowerFloor valueOrDefault = floorById.GetValueOrDefault();
			textStringId = valueOrDefault.FloorShortName;
		}
		instance.SetLocalTextNew(text, (string?)textStringId);
		UUIText text2 = GetText(1);
		if (text2 != null)
		{
			bool flag = data.CostTime > 0;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(flag, ref val);
			text2.SetText(RoleTowerTimeUtil.FormatDeltaHud(data.CostTime), true);
		}
	}

	public override object GetKey(RoleTowerWaveRecordData data, int displayIndex)
	{
		return displayIndex;
	}
}
