using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

public class ChronicleMainChapterItem : UiPanelBase
{
	private enum EChapterChildType
	{
		ChapterName,
		Number,
		Image,
		Icon,
		Name
	}

	private const string NO_COMPLETED_TASK_IMAGE_MALE = "T_RecordChapterLock_Nan";

	private const string NO_COMPLETED_TASK_IMAGE_FEMALE = "T_RecordChapterLock_Nv";

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(int zoneId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		var (questTreeNodeData, num, num2) = ChronicleModel.Instance.GetChapterDisplayData(zoneId);
		if (questTreeNodeData != null)
		{
			Nullable chapterById = QuestTreeConfig.Instance.GetChapterById(questTreeNodeData.ChapterId);
			object obj;
			QuestTreeChapter valueOrDefault;
			if (!chapterById.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = chapterById.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			string text = ConfigMultiTextLang.GetLocalTextNew((string)obj, (string)null) ?? string.Empty;
			object obj2;
			if (!chapterById.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = chapterById.GetValueOrDefault();
				obj2 = valueOrDefault.ChapterText;
			}
			if (obj2 == null)
			{
				obj2 = string.Empty;
			}
			string text2 = ConfigMultiTextLang.GetLocalTextNew((string)obj2, (string)null) ?? string.Empty;
			GetText(0).SetText(text2 + " · " + text, true);
			string text3 = ((num == num2) ? $"<color=#e1d09d>{num}/{num2}</color>" : $"<color=#e1d09d>{num}</color><color=#a7a7a7>/{num2}</color>");
			GetText(1).SetText(text3, true);
			string text4;
			if (num == 0)
			{
				string resourceId = ((PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female) ? "T_RecordChapterLock_Nv" : "T_RecordChapterLock_Nan");
				text4 = UiResourceConfig.Instance.GetResourcePath(resourceId);
			}
			else
			{
				text4 = questTreeNodeData.ImageSmall;
			}
			TrySetTextureByPath(string.IsNullOrEmpty(text4) ? null : text4, GetTexture(2));
			SetSpriteByPath(questTreeNodeData.TypeIconPath, GetSprite(3), setSize: false);
			LguiUtil.Instance.SetLocalTextNew(GetText(4), questTreeNodeData.Name);
		}
	}
}
