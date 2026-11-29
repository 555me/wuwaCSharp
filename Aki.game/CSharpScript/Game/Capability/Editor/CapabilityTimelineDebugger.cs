using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Capability.Editor;

public class CapabilityTimelineDebugger : IStaticVariableResetter
{
	private static Dictionary<CapabilityCommonDefine.ECapabilityDebugEvent, FLinearColor> eventColor;

	private static readonly FLinearColor spanColor;

	private static readonly FLinearColor cursorColor;

	private static readonly FLinearColor textColor;

	private static readonly FLinearColor tickColor;

	private static readonly FLinearColor tickLabelColor;

	private static List<(FLinearColor, string)> legendEntries;

	private const int ROW_HEIGHT = 22;

	private const int LABEL_COL_WIDTH = 240;

	private const int PIXELS_PER_SECOND_BASE = 80;

	private const int REDRAW_INTERVAL_MS = 100;

	private const int MAX_SPANS_PER_ROW = 64;

	private const int MAX_EVENTS_PER_ROW = 64;

	private const int MAX_ROWS = 64;

	private static FontConfig headerFontConfig;

	private static FontConfig labelFontConfig;

	private static FontConfig legendFontConfig;

	private static FontConfig tickLabelFontConfig;

	private const int LEGEND_HEIGHT = 18;

	private const int LEGEND_SWATCH_W = 12;

	private const int LEGEND_SWATCH_H = 10;

	private const int LEGEND_ITEM_WIDTH = 110;

	private const int TIME_AXIS_HEIGHT = 14;

	private const int ROW_Y_OFFSET = 62;

	private const int CURSOR_MIN_HEIGHT = 36;

	private const int TICK_MINOR_INTERVAL_SEC = 1;

	private const int TICK_MAJOR_INTERVAL_SEC = 5;

	private const int MAX_TIME_TICKS = 256;

	private static Stat statRedraw;

	private static Stat statBucketize;

	private static Stat statLayoutRow;

	private static Stat statEnsureRow;

	private static Stat statTimeAxis;

	private float Zoom = 1f;

	private float WindowSeconds = 30f;

	private UUserWidget? RootWidget;

	private UWidgetTree? WidgetTree;

	private UCanvasPanel? Canvas;

	private UCanvasPanelSlot? CursorSlot;

	private UTextBlock? NowLabel;

	private string NowLabelText = "";

	private UTextBlock? CursorTimeLabel;

	private UCanvasPanelSlot? CursorTimeLabelSlot;

	private string CursorTimeLabelText = "";

	private readonly List<UImage> Ticks = new List<UImage>();

	private readonly List<UCanvasPanelSlot?> TickSlots = new List<UCanvasPanelSlot>();

	private int UsedTicks;

	private readonly List<UTextBlock> TickLabels = new List<UTextBlock>();

	private readonly List<UCanvasPanelSlot?> TickLabelSlots = new List<UCanvasPanelSlot>();

	private readonly List<string> TickLabelTexts = new List<string>();

	private int UsedTickLabels;

	private readonly List<RowPool> Rows = new List<RowPool>();

	private readonly List<List<ICapabilityDebugActiveSpan>> SpanBuckets = new List<List<ICapabilityDebugActiveSpan>>();

	private readonly List<List<ICapabilityDebugRecord>> EventBuckets = new List<List<ICapabilityDebugRecord>>();

	private readonly Dictionary<string, int> IdToRowIndex = new Dictionary<string, int>();

	private readonly List<string> RowIds = new List<string>();

	private TimerHandle? TickHandle;

	public CapabilityDebugger Debugger;

	static CapabilityTimelineDebugger()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		spanColor = new FLinearColor(0.3f, 0.6f, 1f, 0.8f);
		cursorColor = ColorUtils.LinearWhiteOpaque;
		textColor = new FLinearColor(0.85f, 0.85f, 0.85f, 0.85f);
		tickColor = new FLinearColor(1f, 1f, 1f, 0.15f);
		tickLabelColor = new FLinearColor(0.7f, 0.7f, 0.7f, 0.6f);
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public CapabilityTimelineDebugger(CapabilityDebugger Debugger)
	{
		this.Debugger = Debugger;
	}

	private static void ApplyFontConfig(UTextBlock tb, FontConfig cfg)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		tb.Font.Size = cfg.Size;
		if (cfg.Typeface.Length > 0)
		{
			tb.Font.TypefaceFontName = FNameUtil.GetDynamicFName(cfg.Typeface).Value;
		}
		tb.Font.LetterSpacing = cfg.LetterSpacing;
		tb.SetColorAndOpacity(new FSlateColor
		{
			SpecifiedColor = cfg.Color,
			ColorUseRule = TEnumAsByte<ESlateColorStylingMode>.op_Implicit((ESlateColorStylingMode)0)
		});
	}

	public void Show()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		if (RootWidget != null)
		{
			return;
		}
		RootWidget = BuildWidget();
		if (RootWidget != null)
		{
			APlayerController playerController = UGameplayStatics.GetPlayerController((UObject)(object)GlobalData.World, 0);
			if (playerController != null)
			{
				RootWidget.SetOwningPlayer(playerController);
			}
			RootWidget.AddToViewport(1000);
			TickHandle = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
			{
				Redraw();
			}), 100f, 1f, (Stat)null, "CapabilityTimelineDebugger.Redraw", true);
		}
	}

	public void Hide()
	{
		if (TickHandle != null)
		{
			TickHandle.Remove();
			TickHandle = null;
		}
		if (RootWidget != null)
		{
			((UWidget)RootWidget).RemoveFromParent();
			RootWidget = null;
			WidgetTree = null;
			Canvas = null;
			CursorSlot = null;
			NowLabel = null;
			NowLabelText = "";
			CursorTimeLabel = null;
			CursorTimeLabelSlot = null;
			CursorTimeLabelText = "";
		}
		Rows.Clear();
		SpanBuckets.Clear();
		EventBuckets.Clear();
		IdToRowIndex.Clear();
		RowIds.Clear();
		Ticks.Clear();
		TickSlots.Clear();
		TickLabels.Clear();
		TickLabelSlots.Clear();
		TickLabelTexts.Clear();
		UsedTicks = 0;
		UsedTickLabels = 0;
	}

	public bool IsVisible()
	{
		return RootWidget != null;
	}

	public void SetZoom(float zoom)
	{
		if ((double)zoom > 0.05 && zoom < 50f)
		{
			Zoom = zoom;
		}
	}

	public void SetWindowSeconds(float s)
	{
		if (s >= 1f && s <= 600f)
		{
			WindowSeconds = s;
		}
	}

	private UUserWidget? BuildWidget()
	{
		return null;
	}

	private void BuildLegend(UCanvasPanel canvas)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		UWidgetTree widgetTree = WidgetTree;
		int num = 28;
		for (int i = 0; i < legendEntries.Count; i++)
		{
			(FLinearColor, string) tuple = legendEntries[i];
			FLinearColor item = tuple.Item1;
			string item2 = tuple.Item2;
			int num2 = 8 + i * 110;
			UImage val = new UImage((UnrealUObject)(object)widgetTree, (string)null, (EObjectFlags)0);
			val.SetColorAndOpacity(item);
			UCanvasPanelSlot val2 = canvas.AddChildToCanvas((UWidget)(object)val);
			if (val2 != null)
			{
				val2.SetPosition(new FVector2D((float)num2, (float)(num + 4)));
				val2.SetSize(new FVector2D(12f, 10f));
			}
			UTextBlock val3 = new UTextBlock((UnrealUObject)(object)widgetTree, (string)null, (EObjectFlags)0);
			val3.SetText(FText.op_Implicit(item2));
			ApplyFontConfig(val3, legendFontConfig);
			UCanvasPanelSlot val4 = canvas.AddChildToCanvas((UWidget)(object)val3);
			if (val4 != null)
			{
				val4.SetPosition(new FVector2D((float)(num2 + 12 + 4), (float)num));
				val4.SetSize(new FVector2D(92f, 18f));
			}
		}
	}

	private void Redraw()
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		if (Canvas == null)
		{
			return;
		}
		try
		{
			CapabilityDebugger debugger = Debugger;
			double nowSeconds = Time.Instance.NowSeconds;
			double num = Math.Max(0.0, nowSeconds - (double)WindowSeconds);
			double endTime = nowSeconds;
			float num2 = 80f * Zoom;
			List<string> list = debugger.CollectAllCapabilityIds();
			int num3 = Math.Min(list.Count, 64);
			BucketizeByRow(list, num3, num, endTime, debugger);
			for (int i = 0; i < num3; i++)
			{
				string text = list[i];
				int y = 62 + i * 22;
				try
				{
					RowPool pool = EnsureRow(i);
					UpdateLabel(pool, text, 8, y);
					LayoutRow(pool, SpanBuckets[i], EventBuckets[i], num, num2, y, nowSeconds);
				}
				finally
				{
				}
			}
			for (int j = num3; j < Rows.Count; j++)
			{
				HideRow(Rows[j]);
			}
			UpdateNowLabel(nowSeconds);
			LayoutTimeAxis(num, endTime, num2);
			if (CursorSlot == null)
			{
				return;
			}
			double num4 = 240.0 + (nowSeconds - num) * (double)num2;
			int num5 = Math.Max(36, 14 + num3 * 22);
			CursorSlot.SetPosition(new FVector2D((float)num4, 48f));
			CursorSlot.SetSize(new FVector2D(1f, (float)num5));
			if (CursorTimeLabelSlot != null && CursorTimeLabel != null)
			{
				CursorTimeLabelSlot.SetPosition(new FVector2D((float)(num4 + 2.0), 48f));
				string text2 = $"{nowSeconds:F2}s";
				if (CursorTimeLabelText != text2)
				{
					CursorTimeLabel.SetText(FText.op_Implicit(text2));
					CursorTimeLabelText = text2;
				}
			}
		}
		finally
		{
		}
	}

	private void UpdateNowLabel(double now)
	{
		if (NowLabel != null)
		{
			string text = $"Now: {now:F1}s   Window: {WindowSeconds}s   Zoom: x{Zoom:F2}";
			if (NowLabelText != text)
			{
				NowLabel.SetText(FText.op_Implicit(text));
				NowLabelText = text;
			}
		}
	}

	private void LayoutTimeAxis(double startTime, double endTime, float pps)
	{
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		UCanvasPanel canvas = Canvas;
		UWidgetTree widgetTree = WidgetTree;
		try
		{
			int num = 48;
			double num2 = Math.Ceiling(startTime / 1.0) * 1.0;
			int num3 = 0;
			int num4 = 0;
			for (double num5 = num2; num5 <= endTime + 0.001; num5++)
			{
				if (num3 >= 256)
				{
					break;
				}
				double num6 = 240.0 + (num5 - startTime) * (double)pps;
				bool flag = Math.Abs(num5 / 5.0 - Math.Round(num5 / 5.0)) < 0.001;
				int num7 = (flag ? 14 : ((int)Math.Floor(7.0)));
				UImage val = Ticks[num3];
				UCanvasPanelSlot val2 = TickSlots[num3];
				if (val == null)
				{
					val = new UImage((UnrealUObject)(object)widgetTree, (string)null, (EObjectFlags)0);
					val.SetColorAndOpacity(tickColor);
					val2 = canvas.AddChildToCanvas((UWidget)(object)val);
					Ticks[num3] = val;
					TickSlots[num3] = val2;
				}
				if (val2 != null)
				{
					val2.SetPosition(new FVector2D((float)num6, (float)(num + (14 - num7))));
					val2.SetSize(new FVector2D(1f, (float)num7));
				}
				((UWidget)val).SetVisibility((ESlateVisibility)3);
				num3++;
				if (flag)
				{
					UTextBlock val3 = TickLabels[num4];
					UCanvasPanelSlot val4 = TickLabelSlots[num4];
					if (val3 == null)
					{
						val3 = new UTextBlock((UnrealUObject)(object)widgetTree, (string)null, (EObjectFlags)0);
						ApplyFontConfig(val3, tickLabelFontConfig);
						val4 = canvas.AddChildToCanvas((UWidget)(object)val3);
						TickLabels[num4] = val3;
						TickLabelSlots[num4] = val4;
						TickLabelTexts[num4] = "";
					}
					string text = $"{num5:F0}s";
					if (TickLabelTexts[num4] != text)
					{
						val3.SetText(FText.op_Implicit(text));
						TickLabelTexts[num4] = text;
					}
					if (val4 != null)
					{
						val4.SetPosition(new FVector2D((float)(num6 + 2.0), (float)num));
						val4.SetSize(new FVector2D(40f, 14f));
					}
					((UWidget)val3).SetVisibility((ESlateVisibility)3);
					num4++;
				}
			}
			for (int i = num3; i < UsedTicks; i++)
			{
				((UWidget)Ticks[i]).SetVisibility((ESlateVisibility)1);
			}
			UsedTicks = num3;
			for (int j = num4; j < UsedTickLabels; j++)
			{
				((UWidget)TickLabels[j]).SetVisibility((ESlateVisibility)1);
			}
			UsedTickLabels = num4;
		}
		finally
		{
		}
	}

	private void BucketizeByRow(List<string> ids, int rowCount, double startTime, double endTime, CapabilityDebugger capabilityDebugger)
	{
		try
		{
			IdToRowIndex.Clear();
			RowIds.Clear();
			for (int i = 0; i < rowCount; i++)
			{
				IdToRowIndex[ids[i]] = i;
				RowIds.Add(ids[i]);
			}
			for (int j = 0; j < rowCount; j++)
			{
				if (SpanBuckets[j] == null)
				{
					SpanBuckets[j] = new List<ICapabilityDebugActiveSpan>();
				}
				else
				{
					SpanBuckets[j].Clear();
				}
				if (EventBuckets[j] == null)
				{
					EventBuckets[j] = new List<ICapabilityDebugRecord>();
				}
				else
				{
					EventBuckets[j].Clear();
				}
			}
			foreach (ICapabilityDebugActiveSpan closedSpan in capabilityDebugger.GetClosedSpans())
			{
				if (!(closedSpan.EndTime < startTime) && !(closedSpan.StartTime > endTime) && IdToRowIndex.TryGetValue(closedSpan.CapabilityId, out var value))
				{
					List<ICapabilityDebugActiveSpan> list = SpanBuckets[value];
					if (list.Count < 64)
					{
						list.Add(closedSpan);
					}
				}
			}
			foreach (ICapabilityDebugActiveSpan openSpan in capabilityDebugger.GetOpenSpans())
			{
				if (!(openSpan.StartTime > endTime) && IdToRowIndex.TryGetValue(openSpan.CapabilityId, out var value2))
				{
					List<ICapabilityDebugActiveSpan> list2 = SpanBuckets[value2];
					if (list2.Count < 64)
					{
						list2.Add(openSpan);
					}
				}
			}
			foreach (ICapabilityDebugRecord record in capabilityDebugger.GetRecords())
			{
				if (!(record.Time < startTime) && !(record.Time > endTime) && IsImportantEvent(record.Event) && IdToRowIndex.TryGetValue(record.CapabilityId, out var value3))
				{
					List<ICapabilityDebugRecord> list3 = EventBuckets[value3];
					if (list3.Count < 64)
					{
						list3.Add(record);
					}
				}
			}
		}
		finally
		{
		}
	}

	private static bool IsImportantEvent(CapabilityCommonDefine.ECapabilityDebugEvent e)
	{
		if (e != CapabilityCommonDefine.ECapabilityDebugEvent.OnActivated && e != CapabilityCommonDefine.ECapabilityDebugEvent.OnDeactivated && e != CapabilityCommonDefine.ECapabilityDebugEvent.Interrupted && e != CapabilityCommonDefine.ECapabilityDebugEvent.Blocked)
		{
			return e == CapabilityCommonDefine.ECapabilityDebugEvent.Unblocked;
		}
		return true;
	}

	private RowPool EnsureRow(int rowIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		RowPool rowPool = Rows[rowIndex];
		if (rowPool != null)
		{
			return rowPool;
		}
		try
		{
			UCanvasPanel? canvas = Canvas;
			UTextBlock val = new UTextBlock((UnrealUObject)(object)WidgetTree, (string)null, (EObjectFlags)0);
			ApplyFontConfig(val, labelFontConfig);
			UCanvasPanelSlot labelSlot = canvas.AddChildToCanvas((UWidget)(object)val);
			rowPool = new RowPool
			{
				Label = val,
				LabelSlot = labelSlot,
				LabelText = "",
				Spans = new List<UImage>(),
				SpanSlots = new List<UCanvasPanelSlot>(),
				Events = new List<UImage>(),
				EventSlots = new List<UCanvasPanelSlot>(),
				UsedSpans = 0,
				UsedEvents = 0
			};
			Rows[rowIndex] = rowPool;
			return rowPool;
		}
		finally
		{
		}
	}

	private void UpdateLabel(RowPool pool, string text, int x, int y)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (pool.LabelText != text)
		{
			pool.Label.SetText(FText.op_Implicit(text));
			pool.LabelText = text;
		}
		UCanvasPanelSlot labelSlot = pool.LabelSlot;
		if (labelSlot != null)
		{
			labelSlot.SetPosition(new FVector2D((float)x, (float)(y + 4)));
			labelSlot.SetSize(new FVector2D(236f, 18f));
		}
		((UWidget)pool.Label).SetVisibility((ESlateVisibility)3);
	}

	private void LayoutRow(RowPool pool, List<ICapabilityDebugActiveSpan> spans, List<ICapabilityDebugRecord> events, double startTime, float pps, int y, double now)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		UCanvasPanel canvas = Canvas;
		UWidgetTree widgetTree = WidgetTree;
		int count = spans.Count;
		for (int i = 0; i < count; i++)
		{
			ICapabilityDebugActiveSpan capabilityDebugActiveSpan = spans[i];
			double num = 240.0 + Math.Max(0.0, capabilityDebugActiveSpan.StartTime - startTime) * (double)pps;
			double num2 = ((capabilityDebugActiveSpan.EndTime < 0.0) ? now : capabilityDebugActiveSpan.EndTime);
			double num3 = 240.0 + (num2 - startTime) * (double)pps;
			double num4 = Math.Max(1.0, num3 - num);
			UImage val = pool.Spans[i];
			UCanvasPanelSlot val2 = pool.SpanSlots[i];
			if (val == null)
			{
				val = new UImage((UnrealUObject)(object)widgetTree, (string)null, (EObjectFlags)0);
				val.SetColorAndOpacity(spanColor);
				val2 = canvas.AddChildToCanvas((UWidget)(object)val);
				pool.Spans[i] = val;
				pool.SpanSlots[i] = val2;
			}
			if (val2 != null)
			{
				val2.SetPosition(new FVector2D((float)num, (float)(y + 2)));
				val2.SetSize(new FVector2D((float)num4, 18f));
			}
			((UWidget)val).SetVisibility((ESlateVisibility)3);
		}
		for (int j = count; j < pool.UsedSpans; j++)
		{
			((UWidget)pool.Spans[j]).SetVisibility((ESlateVisibility)1);
		}
		pool.UsedSpans = count;
		int count2 = events.Count;
		for (int k = 0; k < count2; k++)
		{
			ICapabilityDebugRecord capabilityDebugRecord = events[k];
			double num5 = 240.0 + Math.Max(0.0, capabilityDebugRecord.Time - startTime) * (double)pps;
			FLinearColor colorAndOpacity = eventColor[capabilityDebugRecord.Event];
			UImage val3 = pool.Events[k];
			UCanvasPanelSlot val4 = pool.EventSlots[k];
			if (val3 == null)
			{
				val3 = new UImage((UnrealUObject)(object)widgetTree, (string)null, (EObjectFlags)0);
				val4 = canvas.AddChildToCanvas((UWidget)(object)val3);
				pool.Events[k] = val3;
				pool.EventSlots[k] = val4;
			}
			val3.SetColorAndOpacity(colorAndOpacity);
			if (val4 != null)
			{
				val4.SetPosition(new FVector2D((float)num5 - 2f, (float)y));
				val4.SetSize(new FVector2D(4f, 22f));
			}
			((UWidget)val3).SetVisibility((ESlateVisibility)3);
		}
		for (int l = count2; l < pool.UsedEvents; l++)
		{
			((UWidget)pool.Events[l]).SetVisibility((ESlateVisibility)1);
		}
		pool.UsedEvents = count2;
	}

	private void HideRow(RowPool pool)
	{
		((UWidget)pool.Label).SetVisibility((ESlateVisibility)1);
		for (int i = 0; i < pool.UsedSpans; i++)
		{
			((UWidget)pool.Spans[i]).SetVisibility((ESlateVisibility)1);
		}
		for (int j = 0; j < pool.UsedEvents; j++)
		{
			((UWidget)pool.Events[j]).SetVisibility((ESlateVisibility)1);
		}
		pool.UsedSpans = 0;
		pool.UsedEvents = 0;
	}

	public string DumpToString()
	{
		CapabilityDebugger debugger = Debugger;
		List<string> list = new List<string>();
		list.Add("=== Capability Timeline Snapshot ===");
		list.Add($"World time: {Time.Instance.NowSeconds:F3}s");
		list.Add("");
		foreach (string id in debugger.CollectAllCapabilityIds())
		{
			List<ICapabilityDebugActiveSpan> list2 = new List<ICapabilityDebugActiveSpan>(debugger.GetClosedSpans()).FindAll((ICapabilityDebugActiveSpan s) => s.CapabilityId == id);
			List<ICapabilityDebugActiveSpan> list3 = new List<ICapabilityDebugActiveSpan>(debugger.GetOpenSpans()).FindAll((ICapabilityDebugActiveSpan s) => s.CapabilityId == id);
			List<string> list4 = new List<string>();
			foreach (ICapabilityDebugActiveSpan item in list2)
			{
				list4.Add($"[{item.StartTime:F2}-{item.EndTime:F2}]");
			}
			foreach (ICapabilityDebugActiveSpan item2 in list3)
			{
				list4.Add($"[{item2.StartTime:F2}-...]");
			}
			list.Add(id + "\n  active: " + string.Join(" ", list4));
		}
		list.Add("");
		list.Add("--- Recent Events ---");
		IReadOnlyList<ICapabilityDebugRecord> records = debugger.GetRecords();
		for (int num = Math.Max(0, records.Count - 30); num < records.Count; num++)
		{
			ICapabilityDebugRecord capabilityDebugRecord = records[num];
			list.Add($"  {capabilityDebugRecord.Time:F3}s  {capabilityDebugRecord.Event}  {capabilityDebugRecord.CapabilityId}" + ((capabilityDebugRecord.Detail != null) ? (" (" + capabilityDebugRecord.Detail + ")") : "") + (capabilityDebugRecord.DurationMs.HasValue ? $" {capabilityDebugRecord.DurationMs.Value:F2}ms" : ""));
		}
		return string.Join("\n", list);
	}

	public static void CreateStaticDefaultValue()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		eventColor = new Dictionary<CapabilityCommonDefine.ECapabilityDebugEvent, FLinearColor>
		{
			[CapabilityCommonDefine.ECapabilityDebugEvent.Setup] = new FLinearColor(0.6f, 0.6f, 0.6f, 1f),
			[CapabilityCommonDefine.ECapabilityDebugEvent.PreTick] = new FLinearColor(0.4f, 0.4f, 0.4f, 0.5f),
			[CapabilityCommonDefine.ECapabilityDebugEvent.ShouldActivate] = new FLinearColor(0.5f, 0.7f, 0.9f, 0.8f),
			[CapabilityCommonDefine.ECapabilityDebugEvent.ShouldDeactivate] = new FLinearColor(0.9f, 0.6f, 0.4f, 0.8f),
			[CapabilityCommonDefine.ECapabilityDebugEvent.OnActivated] = new FLinearColor(0.2f, 0.9f, 0.2f, 1f),
			[CapabilityCommonDefine.ECapabilityDebugEvent.OnDeactivated] = new FLinearColor(0.9f, 0.2f, 0.2f, 1f),
			[CapabilityCommonDefine.ECapabilityDebugEvent.TickActive] = new FLinearColor(0.3f, 0.6f, 1f, 0.6f),
			[CapabilityCommonDefine.ECapabilityDebugEvent.Blocked] = new FLinearColor(0.7f, 0.7f, 0f, 1f),
			[CapabilityCommonDefine.ECapabilityDebugEvent.Unblocked] = new FLinearColor(0.5f, 0.7f, 0f, 1f),
			[CapabilityCommonDefine.ECapabilityDebugEvent.Interrupted] = new FLinearColor(1f, 0f, 0.6f, 1f)
		};
		int num = 7;
		List<(FLinearColor, string)> list = new List<(FLinearColor, string)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(FLinearColor, string)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (spanColor, "Active Span");
		num2++;
		span[num2] = (eventColor[CapabilityCommonDefine.ECapabilityDebugEvent.OnActivated], "OnActivated");
		num2++;
		span[num2] = (eventColor[CapabilityCommonDefine.ECapabilityDebugEvent.OnDeactivated], "OnDeactivated");
		num2++;
		span[num2] = (eventColor[CapabilityCommonDefine.ECapabilityDebugEvent.Blocked], "Blocked");
		num2++;
		span[num2] = (eventColor[CapabilityCommonDefine.ECapabilityDebugEvent.Unblocked], "Unblocked");
		num2++;
		span[num2] = (eventColor[CapabilityCommonDefine.ECapabilityDebugEvent.Interrupted], "Interrupted");
		num2++;
		span[num2] = (cursorColor, "Now");
		legendEntries = list;
		headerFontConfig = new FontConfig
		{
			Size = 12,
			Typeface = "Bold",
			LetterSpacing = 0,
			Color = textColor
		};
		labelFontConfig = new FontConfig
		{
			Size = 9,
			Typeface = "Light",
			LetterSpacing = -20,
			Color = textColor
		};
		legendFontConfig = new FontConfig
		{
			Size = 9,
			Typeface = "Regular",
			LetterSpacing = 0,
			Color = textColor
		};
		tickLabelFontConfig = new FontConfig
		{
			Size = 9,
			Typeface = "Light",
			LetterSpacing = 0,
			Color = tickLabelColor
		};
		statRedraw = Stat.Create("CapabilityTimelineDebugger.Redraw", "", "");
		statBucketize = Stat.Create("CapabilityTimelineDebugger.Bucketize", "", "");
		statLayoutRow = Stat.Create("CapabilityTimelineDebugger.LayoutRow", "", "");
		statEnsureRow = Stat.Create("CapabilityTimelineDebugger.EnsureRow", "", "");
		statTimeAxis = Stat.Create("CapabilityTimelineDebugger.TimeAxis", "", "");
	}

	public static void ResetStaticDefaultValue()
	{
		legendEntries = null;
		eventColor = null;
		headerFontConfig = null;
		labelFontConfig = null;
		legendFontConfig = null;
		tickLabelFontConfig = null;
		statRedraw = null;
		statBucketize = null;
		statLayoutRow = null;
		statEnsureRow = null;
		statTimeAxis = null;
	}
}
