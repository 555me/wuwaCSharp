using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.GeneralLogicTree.View.PunishReport;

public class PunishReportView : UiViewBase
{
	private enum EViewComponent
	{
		TitleText,
		DescribeText,
		Texture1,
		Texture2
	}

	public PunishReportView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Invalid comparison between Unknown and I4
		UiViewSequence.AddSequenceFinishEvent(UiViewSequence.StartSequenceName, OnStartSequenceEnd);
		object? openParam = OpenParam;
		IPunishReport val = (IPunishReport)((openParam is IPunishReport) ? openParam : null);
		if (val == null)
		{
			return;
		}
		if (!string.IsNullOrEmpty(val.MainText))
		{
			string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(val.MainText);
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText(configTextByKey, true);
			}
		}
		if (!string.IsNullOrEmpty(val.SubText))
		{
			string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey(val.SubText);
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText(configTextByKey2, true);
			}
		}
		Nullable showType = val.ShowType;
		if (showType.HasValue && (int)showType.GetValueOrDefault() == 1)
		{
			string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_TipsIconXuZhiCiBao1");
			SetTextureByPath(resourcePath, GetTexture(2));
			string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("T_TipsIconXuZhiCiBao2");
			SetTextureByPath(resourcePath2, GetTexture(3));
		}
	}

	private void OnStartSequenceEnd(string _)
	{
		UiViewSequence.RemoveSequenceFinishEvent(UiViewSequence.StartSequenceName, OnStartSequenceEnd);
		CloseMe();
	}
}
