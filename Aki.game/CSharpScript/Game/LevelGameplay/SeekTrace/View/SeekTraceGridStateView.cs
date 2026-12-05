using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SeekTrace.View;

public class SeekTraceGridStateView : UiPanelBase, IGridProxy<ESeekTraceGridStateViewType>
{
	public enum EComponentType
	{
		StateSprite,
		LightSprite
	}

	public IScrollViewDelegate<IGridProxy<ESeekTraceGridStateViewType>, ESeekTraceGridStateViewType>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	public void Refresh(ESeekTraceGridStateViewType data, bool isSelected, int gridIndex)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(0);
		UUIItem item2 = GetItem(1);
		switch (data)
		{
		case ESeekTraceGridStateViewType.None:
			item.SetUIActive(false);
			item2.SetUIActive(false);
			break;
		case ESeekTraceGridStateViewType.Light:
			item.SetUIActive(false);
			item2.SetUIActive(true);
			break;
		case ESeekTraceGridStateViewType.LightGreen:
		{
			item.SetUIActive(true);
			Nullable val = item.changeColor;
			item.SetChangeColor(true, ref val);
			item2.SetUIActive(true);
			break;
		}
		case ESeekTraceGridStateViewType.Red:
		{
			item.SetUIActive(true);
			Nullable val = item.changeColor;
			item.SetChangeColor(false, ref val);
			item2.SetUIActive(false);
			break;
		}
		}
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object? GetKey(ESeekTraceGridStateViewType data, int gridIndex)
	{
		return GridIndex;
	}
}
