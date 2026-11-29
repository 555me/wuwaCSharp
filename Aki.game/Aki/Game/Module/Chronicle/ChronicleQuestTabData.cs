using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Config;

namespace Aki.Game.Module.Chronicle;

public sealed class ChronicleQuestTabData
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

	public IReadOnlyList<WanderingTrailsBGroup> BranchGroups { get; }

	public ChronicleQuestTabData(int zoneId, WanderingTrailsContent contentConfig, IReadOnlyList<WanderingTrailsBGroup> branchGroups)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		ZoneId = zoneId;
		ContentConfig = contentConfig;
		BranchGroups = branchGroups;
		base._002Ector();
	}
}
