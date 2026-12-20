using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameScoreSourceItem : UiPanelBase, IGridProxy<DiceGameScoreSourceData>, IGridProxy
{
	private enum EComponents
	{
		SourceSprite,
		OutlineSprite
	}

	public IScrollViewDelegate? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		Clear();
	}

	public void Refresh(DiceGameScoreSourceData data, bool isSelected, int gridIndex)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		GridIndex = gridIndex;
		string resourcePath = UiResourceConfig.Instance.GetResourcePath($"SP_IconDice{data.Face}");
		bool flag = DiceGamePresentationConfig.IsValidAssetPath(resourcePath);
		UUISprite sprite = GetSprite(0);
		((UUIItem)sprite).SetUIActive(flag);
		if (flag)
		{
			SetSpriteByPath(resourcePath, sprite, setSize: false);
		}
		UUISprite sprite2 = GetSprite(1);
		((UUIItem)sprite2).SetUIActive(flag);
		if (flag)
		{
			DiceGameScoreDisplayStyle? outlineStyle = data.OutlineStyle;
			if (outlineStyle.HasValue)
			{
				DiceGameScoreDisplayStyle valueOrDefault = outlineStyle.GetValueOrDefault();
				((UUIItem)sprite2).SetColor(DiceGameMatchDefine.GetScoreSourceOutlineColor(valueOrDefault));
			}
		}
	}

	public void Clear()
	{
		UUISprite sprite = GetSprite(0);
		if (sprite != null)
		{
			CancelSpriteLoad(sprite);
			((UUIItem)sprite).SetUIActive(false);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(DiceGameScoreSourceData data, int gridIndex)
	{
		return gridIndex;
	}
}
