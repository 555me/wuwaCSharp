using System.Runtime.CompilerServices;
using Aki.Config;

namespace Aki.Game.Module.Chronicle;

public sealed class ChronicleContentData
{
	public int ZoneId { get; }

	public WanderingTrailsContent ContentConfig
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public EChronicleContentType ContentType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			WanderingTrailsContent contentConfig = ContentConfig;
			return (EChronicleContentType)contentConfig.Id;
		}
	}

	public int? TotalCount { get; }

	public ChronicleContentData(int zoneId, WanderingTrailsContent contentConfig, int? totalCount)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		ZoneId = zoneId;
		ContentConfig = contentConfig;
		TotalCount = totalCount;
		base._002Ector();
	}
}
