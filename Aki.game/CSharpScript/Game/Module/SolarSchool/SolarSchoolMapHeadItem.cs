using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMapHeadItem : UiPanelBase
{
	private class EComponents
	{
		public const int TexHead = 0;

		public const int PnlTips = 1;

		public const int PnlTepiRedPoint = 2;
	}

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.PlayLevelSequenceByName("Loop");
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	public void RefreshByRole(int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (roleId == 0)
		{
			SetUiActive(visibility: false);
			return;
		}
		SolarSchoolRole value = SolarSchoolConfig.Instance.GetRole(roleId).Value;
		SetTextureShowUntilLoaded(value.MapHeadIcon, GetTexture(0));
		SetUiActive(visibility: true);
	}

	public void RefreshSpecialBehaviorState(bool showAcceptEntry, bool hasUnviewedSpecialBehavior)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(hasUnviewedSpecialBehavior);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(showAcceptEntry);
		}
	}

	public UUIItem? GetUnviewedSpecialBehaviorItem()
	{
		return GetItem(1);
	}
}
