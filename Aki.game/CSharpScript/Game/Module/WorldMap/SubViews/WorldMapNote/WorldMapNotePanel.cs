using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.WorldMap.ViewComponent;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.WorldMapNote;

public class WorldMapNotePanel : WorldMapSecondaryUi
{
	public static class EChildType
	{
		public const int ItemCaption = 0;

		public const int VerticalLayoutNote = 1;

		public const int ItemNote = 2;
	}

	private PopupCaptionItem? PopupCaption;

	private GenericLayout<WorldMapNoteItemNew, WorldMapNoteItemData>? NoteLayout;

	public override string GetResourceId()
	{
		return "UiView_MapPopupTrack";
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		PopupCaption = new PopupCaptionItem(GetItem(0));
		PopupCaption?.SetCloseCallBack(Close);
		NoteLayout = new GenericLayout<WorldMapNoteItemNew, WorldMapNoteItemData>((UUILayoutBase)(object)GetVerticalLayout(1), () => new WorldMapNoteItemNew());
	}

	protected override void OnShowWorldMapSecondaryUi(params object[] param)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (param.Length == 0 || !(param[0] is List<IMapNoteParams> list))
		{
			return;
		}
		List<WorldMapNoteItemData> list2 = new List<WorldMapNoteItemData>();
		foreach (IMapNoteParams item in list)
		{
			Nullable config = ConfigMapNoteById.GetConfig((int)item.MapNoteId, true);
			if (config.HasValue)
			{
				WorldMapNoteItemData worldMapNoteItemData = new WorldMapNoteItemData
				{
					Id = item.MapMarkId.GetValueOrDefault()
				};
				MapNote value = config.Value;
				worldMapNoteItemData.IconRes = value.Icon ?? "";
				value = config.Value;
				worldMapNoteItemData.DescId = value.Desc ?? "";
				value = config.Value;
				worldMapNoteItemData.NoteStyle = (EMapNoteStyle)value.Style;
				worldMapNoteItemData.ClickCallback = item.ClickCallBack;
				worldMapNoteItemData.CustomDesc = item.CustomDesc;
				list2.Add(worldMapNoteItemData);
			}
		}
		NoteLayout?.RefreshByData(list2, null, playGridAnim: true);
	}

	protected override void OnCloseWorldMapSecondaryUi()
	{
	}

	protected override void OnBeforeDestroy()
	{
		PopupCaption = null;
		NoteLayout = null;
	}

	protected override bool GetNeedBgItem()
	{
		return false;
	}
}
