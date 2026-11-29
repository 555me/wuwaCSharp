using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Marks.MarkItemView.Handles;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

public class EnrichmentAreaItemView : ServerMarkItemView
{
	public EnrichmentAreaItemView(EnrichmentAreaItem holder)
		: base(holder)
	{
	}

	protected override void OnViewRefresh()
	{
		bool visible = Holder.CheckCanShowView();
		MarkItemRangeHandle.SetVisible(visible);
		UpdateMultiMapFloorSelectedState();
		OnIconPathChanged(Holder.IconPath);
	}

	public override void RegisterEvents()
	{
		EventSystem.Instance.Add<int>(EEventName.WorldMapSelectMultiMap, OnSubMapChanged);
		EventSystem.Instance.Add<EMarkType, int, bool>(EEventName.TrackMapMark, OnTrackMapMark);
	}

	public override void UnRegisterEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldMapSelectMultiMap, (Delegate)new Action<int>(OnSubMapChanged));
		EventSystem.Instance.Remove(EEventName.TrackMapMark, (Delegate)new Action<EMarkType, int, bool>(OnTrackMapMark));
	}

	private void OnSubMapChanged(int subMapId)
	{
		EnrichmentAreaItem enrichmentAreaItem = (EnrichmentAreaItem)Holder;
		enrichmentAreaItem.IsSelectThisFloor = enrichmentAreaItem.GetMultiMapId() == subMapId;
		OnIconPathChanged(enrichmentAreaItem.IconPath);
	}

	private void OnTrackMapMark(EMarkType eMarkType, int i, bool arg3)
	{
		EnrichmentAreaItem enrichmentAreaItem = (EnrichmentAreaItem)Holder;
		OnIconPathChanged(enrichmentAreaItem.IconPath);
	}

	public override void OnIconPathChanged(string iconPath)
	{
		bool flag = ((EnrichmentAreaItem)Holder).CheckCanShowIcon();
		UUISprite sprite = GetSprite(1);
		if (flag)
		{
			LoadIcon(sprite, iconPath);
		}
		else
		{
			((UUIItem)sprite).SetUIActive(flag);
		}
		MarkItemChildIconHandle.Update();
	}

	public void UpdateMultiMapFloorSelectedState()
	{
		EnrichmentAreaItem enrichmentAreaItem = (EnrichmentAreaItem)Holder;
		bool isSelectThisFloor = Holder.IsSelectThisFloor;
		Holder.IsSelectThisFloor = enrichmentAreaItem.GetIsSelectThisFloor();
		if (isSelectThisFloor != Holder.IsSelectThisFloor)
		{
			OnIconPathChanged(enrichmentAreaItem.IconPath);
		}
	}

	protected override IMarkItemHandle CreateRangeHandle<T>(IMarkItemComponentContext markComponentContext)
	{
		return new EnrichmentAreaItemRangeHandle(markComponentContext);
	}
}
