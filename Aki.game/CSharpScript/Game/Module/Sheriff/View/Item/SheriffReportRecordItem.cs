using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View.Item;

public class SheriffReportRecordItem : UiTabViewBase
{
	private static class EDefine
	{
		public const int TexRecord = 0;

		public const int TxtTime = 1;

		public const int TxtName = 2;

		public const int TxtInfo = 3;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		UiViewSequence?.PlayOrReplaySequenceByName("Start");
	}

	protected override void OnStart()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		int criminalId = (int)ExtraParams;
		SheriffCriminalInfo criminalInfo = SheriffModel.Instance.GetCriminalInfo(criminalId);
		SheriffCriminal value = SheriffConfig.Instance.GetCriminalConfigById(criminalInfo.CriminalId).Value;
		SheriffIdentity value2 = SheriffConfig.Instance.GetIdentityConfigById(criminalInfo.Identity).Value;
		SheriffAnomalyInfo anomalyInfo = SheriffModel.Instance.GetAnomalyInfo(value.SheriffAnomalyId);
		SheriffEnding value3 = SheriffConfig.Instance.GetEndingConfigById(anomalyInfo.EndingId).Value;
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(value2.Name);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "Sheriff_EventProgress_18", new _003C_003Ez__ReadOnlySingleElementList<object>(configTextByKey));
		LguiUtil.Instance.SetLocalTextNew(GetText(3), value3.Context);
		SetTextureByPath(value3.Icon, GetTexture(0));
		DateTime dataFromTimeStamp = TimeUtil.Instance.GetDataFromTimeStamp(anomalyInfo.EndingTime);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "Sheriff_EventProgress_20", new _003C_003Ez__ReadOnlyArray<object>(new object[3] { dataFromTimeStamp.Year, dataFromTimeStamp.Month, dataFromTimeStamp.Day }));
	}
}
