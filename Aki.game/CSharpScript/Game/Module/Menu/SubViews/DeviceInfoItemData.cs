using System;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class DeviceInfoItemData
{
	public int? Id;

	public string? Name;

	public string? LowText;

	public Func<(string, bool)>? GetInfoFunction;

	public DeviceInfoItemData(int id, string name, string lowText, Func<(string, bool)> getInfoFunction)
	{
		Id = id;
		Name = name;
		LowText = lowText;
		GetInfoFunction = getInfoFunction;
	}
}
