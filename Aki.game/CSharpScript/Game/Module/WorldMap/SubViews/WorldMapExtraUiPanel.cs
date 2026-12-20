using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews;

public class WorldMapExtraUiPanel : UiPanelBase
{
	public readonly EWorldMapExtraUiPanelName PanelName;

	public readonly WorldMapExtraUiPanelComponent ExtraUiPanelComponent;

	protected readonly ClickMarkItemRet ClickMarkItemRetData = new ClickMarkItemRet
	{
		IsExtraUiLogic = false,
		IsNeedSelected = true
	};

	public WorldMapExtraUiPanel(EWorldMapExtraUiPanelName panelName, WorldMapExtraUiPanelComponent extraUiPanelComponent)
	{
		PanelName = panelName;
		ExtraUiPanelComponent = extraUiPanelComponent;
	}

	public virtual UUISliderComponent? GetScaleSlider()
	{
		return null;
	}

	public virtual void OnHandleShowParam(object? param = null)
	{
	}

	public virtual bool OnClickEmpty(Vector2D clickedPosition)
	{
		return false;
	}

	public virtual ClickMarkItemRet OnClickMarkItem(MarkItem clickedItem)
	{
		return ClickMarkItemRetData;
	}

	public virtual bool CanClickMarkToFocus(MarkItem clickedItem)
	{
		return true;
	}

	public virtual bool OnClickMarks(List<MarkItem> clickedItems, Vector2D clickedPosition)
	{
		return false;
	}

	public virtual int? GetCustomClickRange()
	{
		return null;
	}

	public virtual bool GetIsEnableMapScale()
	{
		return true;
	}

	public virtual bool GetIsEnableDragInertia()
	{
		return true;
	}

	public virtual bool GetIsEnableMapCursorButton()
	{
		return true;
	}

	public virtual Vector2D ClampMapPosition(Vector2D position, float mapScale)
	{
		return position;
	}

	public virtual bool OnPointerDrag(Vector2D delta)
	{
		return false;
	}

	public virtual bool GetIsClickOnlyCloseSecondaryUi()
	{
		return false;
	}

	public virtual void OnOwnerViewAfterShow()
	{
	}

	public virtual UniTask OnOwnerViewHideSequenceAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual UUIItem? GetBlurRootItem()
	{
		return null;
	}

	protected void CloseMe()
	{
		ExtraUiPanelComponent.CloseUi(this);
	}

	public virtual float GetDefaultMapScale()
	{
		return 0f;
	}

	public virtual float GetMaxMapScale()
	{
		return 0f;
	}

	public virtual float GetMinMapScale()
	{
		return 0f;
	}

	public virtual IEnumerable<string>? GetTileRange()
	{
		return null;
	}

	public virtual bool GetIsShowPlayerMark()
	{
		return false;
	}

	public virtual EMarkType[] GetExtraMarkTypes()
	{
		return Array.Empty<EMarkType>();
	}

	public virtual int[]? GetExtraMarkIds()
	{
		return null;
	}

	public virtual bool CanShowTrackedOutOfBound()
	{
		return true;
	}

	public virtual bool CanShowTrackedMark()
	{
		return true;
	}

	public virtual EWorldMapMarkDisplayStyle GetMarkDisplayStyle()
	{
		return EWorldMapMarkDisplayStyle.Normal;
	}

	public virtual EWorldMapCursorDisplayStyle GetCursorDisplayStyle()
	{
		return EWorldMapCursorDisplayStyle.Normal;
	}

	public virtual int[]? GetUnlockFogs()
	{
		return null;
	}

	public virtual bool GetIsShowAreaMarkProgress()
	{
		return false;
	}

	public virtual bool GetIsCanAutoPilotTrack()
	{
		return false;
	}

	public virtual bool GetIsMapRangeVisible()
	{
		return false;
	}

	public virtual bool GetIsMultiMapVisible()
	{
		return false;
	}

	public virtual (string ResourceId, string SequenceType)? GetStartSequenceInfo()
	{
		return null;
	}

	public virtual string? GetBackgroundMusicAudioEvent()
	{
		return null;
	}

	public virtual bool GetIsKeepBackgroundMusicOnClose()
	{
		return false;
	}

	public virtual void SetOpenParam(object? openParam)
	{
		OpenParam = openParam;
	}
}
