using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HelpView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IExtraUiPopFrameType
{
	private enum EHelpViewComponents
	{
		Title,
		Content,
		ParagraphItem
	}

	private readonly List<Paragraph> Paragraphs = new List<Paragraph>();

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetItem(2).SetUIActive(false);
		Init();
	}

	public EUiBehaviourPopType? GetExtraPopFrameType(object? param)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (param != null)
		{
			IReadOnlyList<HelpText> helpContentInfoByGroupId = HelpConfig.Instance.GetHelpContentInfoByGroupId((int)param);
			if (helpContentInfoByGroupId != null && helpContentInfoByGroupId.Count > 0)
			{
				Dictionary<EHelpStylizeType, EUiBehaviourPopType?> helpStylizeType2PopFrameType = HelpStylizeDefine.helpStylizeType2PopFrameType;
				HelpText val = helpContentInfoByGroupId[0];
				return helpStylizeType2PopFrameType[(EHelpStylizeType)val.Style];
			}
		}
		return null;
	}

	private void Init()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		int groupId = (int)OpenParam;
		IReadOnlyList<HelpText> helpContentInfoByGroupId = HelpConfig.Instance.GetHelpContentInfoByGroupId(groupId);
		if (helpContentInfoByGroupId == null || helpContentInfoByGroupId.Count <= 0)
		{
			return;
		}
		UUIText? text = GetText(0);
		HelpText val = helpContentInfoByGroupId[0];
		text.ShowTextNew(val.Title);
		int count = helpContentInfoByGroupId.Count;
		foreach (Paragraph paragraph2 in Paragraphs)
		{
			paragraph2.SetActive(visibility: false);
		}
		UUIItem item = GetItem(2);
		UUIItem item2 = GetItem(1);
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			Paragraph paragraph = null;
			if (num > Paragraphs.Count - 1)
			{
				paragraph = new Paragraph(((UActorComponent)LguiUtil.Instance.CopyItem(item, (USceneComponent?)(object)item2)).GetOwner());
				Paragraphs.Add(paragraph);
			}
			else
			{
				paragraph = Paragraphs[num];
			}
			paragraph.Refresh(helpContentInfoByGroupId[i]);
			paragraph.SetActive(visibility: true);
			num++;
		}
	}
}
