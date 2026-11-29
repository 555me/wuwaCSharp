using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.BaseConfig;

public class IGrayBoxItemConfig
{
	public string Name;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public int? Divisor;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public int? Left;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public int? Right;

	[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
	public List<int> Ids;
}
