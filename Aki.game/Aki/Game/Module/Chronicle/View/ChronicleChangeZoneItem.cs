using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleChangeZoneItem : UiPanelBase
{
	private enum EItemComponents
	{
		BtnZoneChange,
		SprZoneIcon,
		TxtZoneName
	}

	public Action<ChronicleZoneData>? OnChangeZoneClick;

	public UiViewBase? BlurSourceView;

	private List<ChronicleZoneData> ZoneDataList = new List<ChronicleZoneData>();

	private ChronicleZoneData? CurrentZoneData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnZoneChange));
		BtnBindInfo = list2;
	}

	public void Refresh(ChronicleZoneData data)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		CurrentZoneData = data;
		WanderingTrailsZone zoneConfig = data.ZoneConfig;
		UUISprite sprite = GetSprite(1);
		SetSpriteByPath(zoneConfig.ZoneSmallIcon, sprite, setSize: false, null, (bool success) =>
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			if (success)
			{
				UActorComponent componentByClass = ((UActorComponent)sprite).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUISpriteTransition.StaticClass()));
				UActorComponent obj = ((componentByClass is UUISpriteTransition) ? componentByClass : null);
				if (obj != null)
				{
					((UUISpriteTransition)obj).SetAllTransitionSprite(((UUISpriteBase)sprite).GetSprite());
				}
			}
		});
		LguiUtil.Instance.SetLocalTextNew(GetText(2), zoneConfig.Name);
	}

	public void UpdateZoneList(List<ChronicleZoneData> zoneDataList)
	{
		ZoneDataList = zoneDataList;
	}

	private void OnClickBtnZoneChange()
	{
		if (ZoneDataList.Count != 0)
		{
			ChronicleChangeZoneViewParams param = new ChronicleChangeZoneViewParams
			{
				ZoneIdList = NoLinq.SelectToList<ChronicleZoneData, int>((IEnumerable<ChronicleZoneData>)ZoneDataList, (Func<ChronicleZoneData, int>)((ChronicleZoneData zone) => zone.ZoneId)),
				CurrentZoneId = (CurrentZoneData?.ZoneId ?? 0),
				OnChangeZoneClick = OnSelectZone,
				BlurSourceView = BlurSourceView
			};
			UiManager.Instance.OpenView(EUiViewName.ChronicleChangeZoneView, param);
		}
	}

	private void OnSelectZone(ChronicleZoneData zoneData)
	{
		Refresh(zoneData);
		OnChangeZoneClick?.Invoke(zoneData);
	}
}
