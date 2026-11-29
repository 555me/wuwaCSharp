using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalChapterEntryItem : GridProxyAbstract<CiacconaGalChapterSlotData>
{
	private class EComponentDefine
	{
		public const int TextureChapterImage = 0;

		public const int SpriteLock = 1;

		public const int TextName = 2;

		public const int SpriteRomanNumber = 3;

		public const int TogSelf = 4;

		public const int LayoutIcon = 5;

		public const int ItemIcon = 6;

		public const int ItemRedDot = 7;
	}

	private CiacconaGalChapterSlotData? Data;

	private GenericLayout<CiacconaSubEndingIcon, CiacconaGalSubEndingData>? LayoutIcon;

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LayoutIcon = new GenericLayout<CiacconaSubEndingIcon, CiacconaGalSubEndingData>((UUILayoutBase)(object)GetHorizontalLayout(5), GetEndingItem);
	}

	public override void Refresh(CiacconaGalChapterSlotData data, bool isSelected, int gridIndex)
	{
		Data = data;
		CiacconaGalChapterData chapterDataById = CiacconaGalModel.Instance.GetChapterDataById(data.ChapterId);
		((UUIItem)GetSprite(1)).SetUIActive(!chapterDataById.IsUnlocked);
		string path = (chapterDataById.IsUnlocked ? data.SlotImagePath : data.SlotLockImagePath);
		SetTextureByPath(path, GetTexture(0));
		SetSpriteByPath(data.RomanNumberIconPath, GetSprite(3), setSize: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), chapterDataById.Title);
		List<CiacconaGalSubEndingData> list = new List<CiacconaGalSubEndingData>();
		int[] subEndingIds = chapterDataById.SubEndingIds;
		foreach (int id in subEndingIds)
		{
			list.Add(CiacconaGalModel.Instance.GetSubEndingDataById(id));
		}
		LayoutIcon.RefreshByData(list);
		GetItem(7).SetUIActive(CiacconaGalModel.Instance.HasAnySubEndingRewardByChapterId(data.ChapterId));
	}

	private void OnClick(EToggleState toggleState)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleState((EToggleState)0, false, false, false);
		if (!CiacconaGalModel.Instance.GetChapterDataById(Data.ChapterId).IsUnlocked)
		{
			GenericPromptController.Instance.ShowPromptByCode("RequirePreChapter");
		}
		else
		{
			CiacconaGalController.Instance.OpenChapterViewById(Data.ChapterId);
		}
	}

	private CiacconaSubEndingIcon GetEndingItem()
	{
		return new CiacconaSubEndingIcon();
	}
}
