using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolSummaryRecordData : SolarSchoolRecordBase
{
	private int ActivityId;

	private int SpanId;

	private bool MonthSettled;

	private Nullable CurrentSpan;

	public SolarSchoolSummaryData MonthSummaryData { get; } = new SolarSchoolSummaryData();

	public SolarSchoolSummaryData TotalSummaryData { get; } = new SolarSchoolSummaryData();

	public bool HasMonthSummary()
	{
		return MonthSettled;
	}

	protected override void OnInit(int activityId)
	{
		ActivityId = activityId;
		SpanId = 0;
		MonthSettled = false;
		CurrentSpan = null;
		MonthSummaryData.Clear();
		TotalSummaryData.Clear();
	}

	public void EnsureCurrentMonthStarted(int dayIndex)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentSpan.HasValue && SpanId != 0)
		{
			CurrentSpan = SolarSchoolConfig.Instance.GetSpan(SpanId);
		}
		SolarSchoolSpan value;
		if (CurrentSpan.HasValue)
		{
			value = CurrentSpan.Value;
			if (dayIndex <= value.EndDayIndex)
			{
				return;
			}
			if (!MonthSettled)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("spanId", SpanId);
				ref(string, object) reference = ref buffer[1];
				value = CurrentSpan.Value;
				reference = ("endDayIndex", value.EndDayIndex);
				buffer[2] = ("dayIndex", dayIndex);
				instance.Warn((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 月度区间过了月末仍未结算，直接切到下个月", (ReadOnlySpan<(string, object)>)buffer);
			}
			SpanId = 0;
			MonthSettled = false;
			CurrentSpan = null;
			MonthSummaryData.Clear();
		}
		Nullable currentSpan = FindMonthSpan(dayIndex);
		if (currentSpan.HasValue)
		{
			value = currentSpan.Value;
			SpanId = value.Id;
			MonthSettled = false;
			CurrentSpan = currentSpan;
			MonthSummaryData.Clear();
		}
	}

	public void RecordAttrChange(ESolarSchoolSecondAttr attr, int value)
	{
		if (IsSummaryAttr(attr) && value != 0)
		{
			TotalSummaryData.AddAttrChange(attr, value);
			if (IsMonthRecording())
			{
				MonthSummaryData.AddAttrChange(attr, value);
			}
			if (attr == ESolarSchoolSecondAttr.Money && value > 0)
			{
				RecordGainedMoney(value);
			}
		}
	}

	private void RecordGainedMoney(int value)
	{
		TotalSummaryData.AddGainedMoney(value);
		if (IsMonthRecording())
		{
			MonthSummaryData.AddGainedMoney(value);
		}
	}

	public void RecordCompletedNotice()
	{
		TotalSummaryData.AddCompletedNoticeCount(1);
		if (IsMonthRecording())
		{
			MonthSummaryData.AddCompletedNoticeCount(1);
		}
	}

	public void RecordManualPurchase()
	{
		TotalSummaryData.AddManualPurchaseCount(1);
		if (IsMonthRecording())
		{
			MonthSummaryData.AddManualPurchaseCount(1);
		}
	}

	private bool IsMonthRecording()
	{
		if (CurrentSpan.HasValue)
		{
			return !MonthSettled;
		}
		return false;
	}

	public bool TrySettleMonth(int dayIndex)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentSpan.HasValue || MonthSettled)
		{
			return false;
		}
		SolarSchoolSpan value = CurrentSpan.Value;
		if (value.ModifierType != "MoonSummary" || value.EndDayIndex != dayIndex)
		{
			return false;
		}
		MonthSettled = true;
		SolarSchoolGamePlayModel.Instance.LogReporter.ReportStageSettle(ESolarSchoolStageSettleType.MonthSummary);
		return true;
	}

	private Nullable FindMonthSpan(int dayIndex)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolSpan> spanList = SolarSchoolConfig.Instance.GetSpanList(ActivityId);
		if (spanList == null)
		{
			return null;
		}
		Nullable result = null;
		foreach (SolarSchoolSpan item in spanList)
		{
			SolarSchoolSpan current = item;
			if (current.ModifierType != "MoonSummary" || dayIndex < current.StartDayIndex || dayIndex > current.EndDayIndex)
			{
				continue;
			}
			if (result.HasValue)
			{
				int priority = current.Priority;
				SolarSchoolSpan value = result.Value;
				if (priority <= value.Priority)
				{
					continue;
				}
			}
			result = current;
		}
		return result;
	}

	public override void Serialize(SolarSchoolSaveGamePb gameData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		gameData.Summary = new SolarSchoolSummaryRecordDataPb
		{
			SpanId = SpanId,
			MonthSummary = SerializeSummary(MonthSummaryData),
			TotalSummary = SerializeSummary(TotalSummaryData),
			MonthSettled = MonthSettled
		};
	}

	public override void Deserialize(SolarSchoolSaveGamePb gameData)
	{
		SpanId = 0;
		MonthSettled = false;
		CurrentSpan = null;
		MonthSummaryData.Clear();
		TotalSummaryData.Clear();
		SolarSchoolSummaryRecordDataPb summary = gameData.Summary;
		if (summary != null)
		{
			SpanId = summary.SpanId;
			MonthSettled = summary.MonthSettled;
			DeserializeSummary(summary.MonthSummary, MonthSummaryData);
			DeserializeSummary(summary.TotalSummary, TotalSummaryData);
		}
	}

	private SolarSchoolSummaryDataPb SerializeSummary(SolarSchoolSummaryData data)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		SolarSchoolSummaryDataPb val = new SolarSchoolSummaryDataPb
		{
			CompletedNoticeCount = data.CompletedNoticeCount,
			ManualPurchaseCount = data.ManualPurchaseCount,
			GainedMoney = data.GainedMoney
		};
		ESolarSchoolSecondAttr[] summaryAttrs = SolarSchoolDefine.SummaryAttrs;
		foreach (ESolarSchoolSecondAttr attr in summaryAttrs)
		{
			int attrChange = data.GetAttrChange(attr);
			if (attrChange != 0)
			{
				val.Attr.Add(CreateAttrPb(attr, attrChange));
			}
		}
		return val;
	}

	private void DeserializeSummary(SolarSchoolSummaryDataPb? pb, SolarSchoolSummaryData data)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		data.Clear();
		if (pb == null)
		{
			return;
		}
		foreach (SolarSchoolAttrPb item in pb.Attr)
		{
			ESolarSchoolSecondAttr attr = (ESolarSchoolSecondAttr)item.AttrType;
			if (IsSummaryAttr(attr))
			{
				data.AddAttrChange(attr, item.Value);
			}
		}
		data.AddCompletedNoticeCount(pb.CompletedNoticeCount);
		data.AddManualPurchaseCount(pb.ManualPurchaseCount);
		data.AddGainedMoney(pb.GainedMoney);
	}

	private static SolarSchoolAttrPb CreateAttrPb(ESolarSchoolSecondAttr attr, int value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		return new SolarSchoolAttrPb
		{
			AttrType = (SolarSchoolAttrType)attr,
			Value = value
		};
	}

	private static bool IsSummaryAttr(ESolarSchoolSecondAttr attr)
	{
		ESolarSchoolSecondAttr[] summaryAttrs = SolarSchoolDefine.SummaryAttrs;
		for (int i = 0; i < summaryAttrs.Length; i++)
		{
			if (summaryAttrs[i] == attr)
			{
				return true;
			}
		}
		return false;
	}
}
