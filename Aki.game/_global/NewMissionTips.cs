using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class NewMissionTips(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private class EChildComponent
	{
		public const int QuestNameText = 0;

		public const int Icon = 1;
	}

	private string MarkIconPath = "";

	private string QuestNameTid = "";

	private float RemainTime = 5f;

	private bool CloseCalled;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected I4, but got Unknown
		base.OnBeforeCreate();
		if (OpenParam is int num)
		{
			Quest quest = QuestNewModel.Instance.GetQuest(num);
			if (quest == null)
			{
				Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "Quest:NewMissionTips.OnBeforeCreate 找不到任务", new ReadOnlySpan<(string, object)>(("questId", (object)num)));
				CloseMe();
			}
			else
			{
				MarkIconPath = QuestNewConfig.Instance.GetQuestTypeMark(quest.QuestMarkId) ?? "";
				QuestNameTid = quest.NameKey;
				RemainTime = QuestNewConfig.Instance.GetNewTipsShowTime((int)quest.Type).GetValueOrDefault();
			}
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUISprite sprite = GetSprite(1);
		if (sprite != null && !StringUtils.IsBlank(MarkIconPath))
		{
			SetSpriteByPath(MarkIconPath, sprite, setSize: false);
			((UUIItem)sprite).SetUIActive(true);
		}
		UUIText text = GetText(0);
		if (text != null)
		{
			text.OnSelfLanguageChange.Bind((Action)UpdateQuestNameText);
			UpdateQuestNameText();
			((UUIItem)text).SetUIActive(true);
		}
	}

	private void UpdateQuestNameText()
	{
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(QuestNameTid);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(configTextByKey, true);
		}
	}

	protected override void OnTick(float delta)
	{
		RemainTime = Math.Max(RemainTime - delta / 1000f * Time.Instance.TimeDilation, 0f);
		if (RemainTime <= 0f && !CloseCalled)
		{
			CloseView();
		}
	}

	private void CloseView()
	{
		CloseCalled = true;
		CloseMe();
	}
}
