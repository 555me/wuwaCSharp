using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class SongLevelDetailPanel : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText))
		};
	}

	public void RefreshPanelByLevelId(int levelId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(levelId);
		if (rhythmShipLevelById.HasValue)
		{
			RhythmShipLevel value = rhythmShipLevelById.Value;
			SetTextureByPath(value.DesTexture, GetTexture(0));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			value = rhythmShipLevelById.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil instance2 = LguiUtil.Instance;
			UUIText? text2 = GetText(2);
			value = rhythmShipLevelById.Value;
			instance2.SetLocalTextNew(text2, value.DesName);
			UUIText? text3 = GetText(4);
			value = rhythmShipLevelById.Value;
			text3.SetText(value.TimeText, true);
		}
	}
}
