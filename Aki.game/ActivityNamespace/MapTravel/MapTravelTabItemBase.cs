using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace ActivityNamespace.MapTravel;

public class MapTravelTabItemBase : UiPanelBase
{
	protected class ETabComponents
	{
		public const int Toggle = 0;

		public const int Name = 1;

		public const int SpriteDone = 2;

		public const int SpriteLock = 3;

		public const int RedDot = 4;
	}

	protected MapTravelAreaData Data;

	protected int Index;

	public Action<MapTravelAreaData, int> SelectedCallBack;

	protected ActivityMapTravelData ActivityBaseData;

	public MapTravelTabItemBase(ActivityMapTravelData activityBaseData)
	{
		ActivityBaseData = activityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleSelectOn));
		BtnBindInfo = list2;
	}

	private void OnToggleSelectOn(EToggleState _)
	{
		if (Data != null)
		{
			SelectedCallBack?.Invoke(Data, Index);
		}
	}

	public void SetToggleState(bool bOn, bool bFireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(bOn ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, bFireEvent, false, false);
	}

	public virtual void RefreshByData(MapTravelAreaData data, int index)
	{
		Data = data;
		Index = index;
	}
}
