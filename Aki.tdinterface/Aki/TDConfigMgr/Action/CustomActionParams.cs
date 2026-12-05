using System.Text.Json;
using System.Text.Json.Nodes;

namespace Aki.TDConfigMgr.Action;

public class CustomActionParams : ActionParams
{
	public string Name { get; set; }

	public JsonObject Param { get; set; }

	public CustomActionParams(string? name, JsonObject? jsonObj)
	{
		Name = name ?? throw new JsonException("CustomActionParams, name为空");
		Param = jsonObj ?? throw new JsonException("CustomActionParams, jsonObj为空");
	}
}
