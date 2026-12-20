using System.Diagnostics;
using System.Text;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.Map.View.BaseMap;

namespace CSharpScript.Game.Module.Map.Mark.Debug;

public static class MapDebugger
{
	private static string DumpMarkItem(BaseMap map, MarkItem markItem)
	{
		return string.Empty;
	}

	public static string DumpMarkItemForUi(BaseMap map, MarkItem markItem)
	{
		return string.Empty;
	}

	[Conditional("DEBUG")]
	public static void PrintMarkItemDumpInfo(BaseMap map, MarkItem markItem)
	{
	}

	public static void PrintTrackDataInfo(string title, ITrackData data)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("------------------------追踪信息Start--------------------");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
		handler.AppendLiteral("TrackSource:");
		handler.AppendFormatted(data.TrackSource);
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
		handler.AppendLiteral("MarkType:");
		handler.AppendFormatted(data.MarkType);
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
		handler.AppendLiteral("TrackId:");
		handler.AppendFormatted(data.Id);
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
		handler.AppendLiteral("IconPath:");
		handler.AppendFormatted(data.IconPath);
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
		handler.AppendLiteral("TrackTarget:");
		handler.AppendFormatted(data.TrackTarget);
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
		handler.AppendLiteral("TrackInstanceId:");
		handler.AppendFormatted(data.TrackInstanceId);
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
		handler.AppendLiteral("TrackAutoCancelDistance:");
		handler.AppendFormatted(data.TrackAutoCancelDistance);
		stringBuilder9.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder10 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
		handler.AppendLiteral("IsSubTrack:");
		handler.AppendFormatted(data.IsSubTrack);
		stringBuilder10.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder11 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(13, 1, stringBuilder2);
		handler.AppendLiteral("TrackHideDis:");
		handler.AppendFormatted(data.TrackHideDis);
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(12, 1, stringBuilder2);
		handler.AppendLiteral("ShowGroupId:");
		handler.AppendFormatted(data.ShowGroupId);
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
		handler.AppendLiteral("TrackType:");
		handler.AppendFormatted(data.TrackType);
		stringBuilder13.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder2);
		handler.AppendLiteral("AutoHideTrack:");
		handler.AppendFormatted(data.AutoHideTrack);
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
		handler.AppendLiteral("MarkViewConfig:");
		handler.AppendFormatted(data.MarkViewConfig);
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
		handler.AppendLiteral("Offset:");
		handler.AppendFormatted<Vector>(data.Offset);
		stringBuilder16.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
		handler.AppendLiteral("IsInTrackRange:");
		handler.AppendFormatted(data.IsInTrackRange);
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(7, 1, stringBuilder2);
		handler.AppendLiteral("AreaId:");
		handler.AppendFormatted(data.AreaId);
		stringBuilder18.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(11, 1, stringBuilder2);
		handler.AppendLiteral("MultiMapId:");
		handler.AppendFormatted(data.MultiMapId);
		stringBuilder19.AppendLine(ref handler);
		stringBuilder.AppendLine("------------------------追踪信息End------------------");
		string item = stringBuilder.ToString();
		MapLogger.Warn((ELogAuthor)64, "地图调试信息->" + title, ("追踪信息", (object)item));
	}
}
