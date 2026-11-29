using Aki.Config;

namespace CSharpScript.Game.Module.Map.MapDefine;

public class ConfigMarkCreateInfo : MarkCreateInfo
{
	public int MarkId;

	public MapMark MarkConfig;

	public ConfigMarkCreateInfo(MapMark markConfig, int? markId)
		: base(EMarkCreateType.ConfigMark)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		MarkConfig = markConfig;
		if (!markId.HasValue)
		{
			MarkId = markConfig.MarkId;
		}
	}
}
