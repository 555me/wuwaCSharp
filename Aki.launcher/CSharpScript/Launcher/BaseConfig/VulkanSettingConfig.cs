using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.BaseConfig;

public class VulkanSettingConfig
{
	[JsonConverter(typeof(VulkanSettingIntegerConverter))]
	public int? DefaultValue;

	[JsonConverter(typeof(VulkanSettingIntegerConverter))]
	public int? Revision;
}
