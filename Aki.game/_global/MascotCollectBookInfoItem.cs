using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class MascotCollectBookInfoItem : GridProxyAbstract<IMascotCollectInfoData>
{
	private enum EMascotCollectBookInfoItemComponent
	{
		TitleText,
		MascotToggleLayout,
		MascotToggleItem,
		EmptyPanel
	}

	private IMascotCollectInfoData InfoData;

	private GenericLayout<MascotCollectBookMascotToggle, HonamiStoryMascotData> MascotToggleLayout;

	private readonly List<MascotCollectBookMascotToggle> MascotToggleList = new List<MascotCollectBookMascotToggle>();

	private Action<MascotCollectBookMascotToggle>? OnMascotToggleClick;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		MascotToggleLayout = new GenericLayout<MascotCollectBookMascotToggle, HonamiStoryMascotData>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateMascotToggleItem);
	}

	private MascotCollectBookMascotToggle CreateMascotToggleItem()
	{
		MascotCollectBookMascotToggle mascotCollectBookMascotToggle = new MascotCollectBookMascotToggle();
		mascotCollectBookMascotToggle.BindMascotToggleClick(OnMascotToggleClick);
		MascotToggleList.Add(mascotCollectBookMascotToggle);
		return mascotCollectBookMascotToggle;
	}

	public override void Refresh(IMascotCollectInfoData infoData, bool isSelected, int gridIndex)
	{
		InfoData = infoData;
		RefreshItem();
	}

	private void RefreshItem()
	{
		HonamiStoryAreaData areaData = InfoData.AreaData;
		bool isAreaUnlock = areaData.IsAreaUnlock;
		GetItem(3).SetUIActive(!isAreaUnlock);
		MascotToggleLayout.GetRootUiItem().SetUIActive(isAreaUnlock);
		if (isAreaUnlock)
		{
			GetText(0).ShowTextNew(areaData.Name);
			List<HonamiStoryMascotData> mascotDataList = InfoData.MascotDataList;
			((UActorComponent)GetItem(3)).SetActive(mascotDataList.Count == 0, false);
			MascotToggleLayout.RefreshByData(mascotDataList);
		}
		else
		{
			GetText(0).SetText("???", true);
		}
	}

	public IReadOnlyList<MascotCollectBookMascotToggle> GetMascotToggleList()
	{
		return MascotToggleList;
	}

	public void BindMascotToggleClick(Action<MascotCollectBookMascotToggle> callback)
	{
		OnMascotToggleClick = callback;
	}
}
