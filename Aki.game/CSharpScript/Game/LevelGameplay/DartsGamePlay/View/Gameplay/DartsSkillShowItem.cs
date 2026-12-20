using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay;

internal sealed class DartsSkillShowItem : GridProxyAbstract<DartsSkillShowData>
{
	private enum EComponent
	{
		Head,
		Title,
		TitleDecoration,
		Description,
		Name
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(DartsSkillShowData data, bool isSelected, int gridIndex)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(data.IconPath))
		{
			SetTextureByPath(data.IconPath, GetTexture(0));
		}
		bool flag = data.Side == EDartsSide.Opponent;
		UUIText text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(data.Title);
			bool flag2 = flag;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag2, ref val);
		}
		UUITexture texture = GetTexture(2);
		if (texture != null)
		{
			bool flag3 = flag;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag3, ref val);
		}
		SetText(GetText(4), data.SkillNameTextId);
		SetText(GetText(3), data.SkillDescriptionTextId);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
	}

	public override object GetKey(DartsSkillShowData data, int gridIndex)
	{
		return data.Side;
	}

	private static void SetText(UUIText? text, string textId)
	{
		if (string.IsNullOrEmpty(textId))
		{
			if (text != null)
			{
				text.SetText(string.Empty, true);
			}
		}
		else if (text != null)
		{
			text.ShowTextNew(textId);
		}
	}
}
