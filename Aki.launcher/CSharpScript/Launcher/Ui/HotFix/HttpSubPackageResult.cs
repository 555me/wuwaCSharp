using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HttpSubPackageResult
{
	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public int code;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public long userId;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public List<int>? needConfirmQuestIdSet;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public List<int>? finishQuestIdSet;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public List<int>? currentBlockIdSet;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public List<uint>? mp4FinishQuestFlag;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public int sex;

	public List<ResourcePackagePositionData>? positions;

	public int curRecallId;
}
