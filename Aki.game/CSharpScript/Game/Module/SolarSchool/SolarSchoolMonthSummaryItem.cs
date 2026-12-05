using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMonthSummaryItem : GridProxyAbstract<SolarSchoolMonthSummaryData>
{
	private class EComponents
	{
		public const int Icon = 0;

		public const int NameText = 1;

		public const int ValueText = 2;
	}

	private SolarSchoolGalleryData? Data;

	private string NoticeIconSourceId = "T_IconSolarSchoolSumTonggao";

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
	}

	public override void Refresh(SolarSchoolMonthSummaryData data, bool isSelected, int gridIndex)
	{
		if (data.IsNotice)
		{
			RefreshNotice(data);
		}
		else
		{
			RefreshAttribute(data);
		}
	}

	private void RefreshNotice(SolarSchoolMonthSummaryData data)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "SolarSchool_CompleteSpecialApproval_1");
		int value = data.Value;
		string text = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("SolarSchool_CompleteSpecialApproval_2", (string)null), new string[1] { value.ToString() });
		string text2 = ((value > 0) ? ("<color=#adef80>" + text + "</color>") : ("<color=#ff6e8d>" + text + "</color>"));
		GetText(2).SetText(text2, true);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(NoticeIconSourceId);
		if (!string.IsNullOrEmpty(resourcePath))
		{
			TrySetTextureByPath(resourcePath, GetTexture(0));
		}
	}

	private void RefreshAttribute(SolarSchoolMonthSummaryData data)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		ESolarSchoolSecondAttr? attr = data.Attr;
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Nullable val = SolarSchoolConfig.Instance.TryGetAttrByType(instance.ActivityId, (int)attr.Value);
		if (val.HasValue)
		{
			SolarSchoolAttr value = val.Value;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), value.Name);
			TrySetTextureByPath(value.YellowIconSmall, GetTexture(0));
			int value2 = data.Value;
			string text = StringUtils.Format((value2 > 0) ? "+{0}" : "-{0}", new string[1] { Math.Abs(value2).ToString() });
			string text2 = ((value2 > 0) ? ("<color=#adef80>" + text + "</color>") : ("<color=#ff6e8d>" + text + "</color>"));
			GetText(2).SetText(text2, true);
		}
	}
}
