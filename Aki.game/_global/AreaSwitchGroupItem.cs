using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AreaSwitchGroupItem : UiPanelBase
{
	private class EComponents
	{
		public const int SpriteIcon = 0;

		public const int TxtTitle = 1;

		public const int BtnLast = 2;

		public const int BtnNext = 3;
	}

	private List<int> AreaIdList = new List<int>();

	private int SelectAreaIndex;

	public Action<int>? OnSwitchCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnClickLastBtn)),
			(3, new Action(OnClickNextBtn))
		};
	}

	public void RefreshAreaList(List<int> areaIdList, int selectAreaId)
	{
		AreaIdList = areaIdList;
		int num = areaIdList.IndexOf(selectAreaId);
		SelectAreaIndex = ((num >= 0) ? num : 0);
		Refresh();
	}

	private void Refresh()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int num = AreaIdList[SelectAreaIndex];
		Nullable config = ConfigMotorRoleCategoryById.GetConfig(num, true);
		if (config.HasValue)
		{
			MotorRoleCategory valueOrDefault = config.GetValueOrDefault();
			MotorRoleCategory val = valueOrDefault;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), val.RegionName);
			SetSpriteByPath(val.Icon, GetSprite(0), setSize: false);
			OnSwitchCallBack?.Invoke(num);
		}
	}

	private void OnClickLastBtn()
	{
		SelectAreaIndex--;
		if (SelectAreaIndex < 0)
		{
			SelectAreaIndex = AreaIdList.Count - 1;
		}
		Refresh();
	}

	private void OnClickNextBtn()
	{
		SelectAreaIndex++;
		if (SelectAreaIndex >= AreaIdList.Count)
		{
			SelectAreaIndex = 0;
		}
		Refresh();
	}
}
