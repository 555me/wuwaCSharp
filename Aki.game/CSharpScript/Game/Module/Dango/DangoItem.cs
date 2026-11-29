using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Dango;

internal class DangoItem : GridProxyAbstract<DangoAbyssDefine.DangoListRoleData>
{
	private class EDangoItemComponent
	{
		public const int Toggle = 0;

		public const int Texture = 1;

		public const int LockItem = 2;

		public const int ItemRedDot = 3;

		public const int PanelUnlock = 4;

		public const int PanelLock = 5;
	}

	private DangoAbyssDefine.DangoListRoleData? CurrentData;

	public PluginEquipViewModel? ViewModel;

	private bool HasBindRedDot;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	private void OnToggleClick(EToggleState toggleState)
	{
		CurrentData.OnClickCallBack(CurrentData);
	}

	public override void Refresh(DangoAbyssDefine.DangoListRoleData data, bool isSelected, int gridIndex)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		CurrentData = data;
		bool flag = ViewModel.GetDangoId() == CurrentData.Id;
		bool ifLock = data.Data.GetIfLock();
		EToggleState val = (EToggleState)(flag ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
		GetItem(5).SetUIActive(ifLock);
		GetItem(4).SetUIActive(!ifLock);
		GetItem(2).SetUIActive(ifLock);
		UUITexture texture = GetTexture(1);
		SetTextureByPath(data.Data.GetTexture(), texture);
		bool flag2 = ifLock;
		Nullable val2 = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag2, ref val2);
		BindRedDot();
	}

	private void BindRedDot()
	{
		UnBindRedDot();
		if (!HasBindRedDot && CurrentData != null)
		{
			UUIItem item = GetItem(3);
			RedDotController.Instance.BindRedDot(ERedDotName.RedDotDangoRole, item, null, CurrentData.Id);
		}
	}

	private void UnBindRedDot()
	{
		HasBindRedDot = false;
		if (HasBindRedDot && CurrentData != null)
		{
			UUIItem item = GetItem(3);
			RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotDangoRole, item, CurrentData.Id);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UnBindRedDot();
	}
}
