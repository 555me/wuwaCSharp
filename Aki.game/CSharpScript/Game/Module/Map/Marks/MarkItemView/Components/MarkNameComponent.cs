using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView.Components;

public class MarkNameComponent : MarkPanelBase
{
	public static class EChildComponents
	{
		public const int NameText = 0;
	}

	private IMarkItemParam? Params;

	private const int DEFAULT_FONT_SIZE = 38;

	private const int DEFAULT_OUTLINE_SIZE = 0;

	private static readonly FVector2D DefaultAnchorOffset = new FVector2D(0f, 0f);

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		UpdateName();
	}

	public void SetNameParam(IMarkItemParam param)
	{
		Params = param;
		if (IsShowOrShowing)
		{
			UpdateName();
		}
	}

	private void UpdateName()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		if (Params == null)
		{
			return;
		}
		UUIText text = GetText(0);
		if (ObjectUtils.IsValid((UObject)(object)text))
		{
			text.SetFontSize((float)(Params.FontSize ?? 38));
			((UUIItem)text).SetAnchorOffset(Params.AnchorOffset ?? DefaultAnchorOffset);
			text.outlineSize = (Params.OutlineSize.HasValue ? ((int)Params.OutlineSize.Value) : 0);
			if (Params.OutlineColor.HasValue)
			{
				text.SetFontOutlineColor(Params.OutlineColor.Value);
			}
			text.SetText(Params.Txt, true);
		}
	}

	static MarkNameComponent()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}
}
