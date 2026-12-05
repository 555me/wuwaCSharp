using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestSmallItem : SolarSchoolQuestNodeItemBase
{
	private class EComponents
	{
		public const int PnlRoot = 0;

		public const int TexIcon = 1;

		public const int TxtTitle = 2;

		public const int TxtDate = 3;

		public const int ItemRedPoint = 4;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnRefreshNode(SolarSchoolQuest quest, SolarSchoolSingleQuestData questData)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		SetTextureShowUntilLoaded(quest.ImportantIcon, texture);
		if (texture != null)
		{
			((UUIBatchGeometryRenderable)texture).SetIsGray(questData.IsExpired);
		}
		if (texture != null)
		{
			bool num = !questData.InShowTime && !questData.IsExpired;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(num, ref val);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), quest.Name);
		UUIText? text = GetText(3);
		string dateStr = GetDateStr(quest.EndDayIndex, questData.IsExpired);
		if (text != null)
		{
			text.SetText(dateStr, true);
		}
		if (questData.IsUnlocked)
		{
			MarkQuestUnlockRedDot();
		}
	}

	private void MarkQuestUnlockRedDot()
	{
		SolarSchoolGamePlayModel.Instance.QuestData.GetQuestData(QuestId)?.MarkQuestUnlockRedDot();
	}
}
