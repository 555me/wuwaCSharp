using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Ui.HotFix;

public class ResourcePackagePositionData
{
	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public int instanceId;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public double x;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public double y;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public double z;
}
