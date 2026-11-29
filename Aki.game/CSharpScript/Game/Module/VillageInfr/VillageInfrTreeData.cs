using System.Runtime.CompilerServices;
using Aki.Protocol;

namespace CSharpScript.Game.Module.VillageInfr;

public class VillageInfrTreeData : IVillageInfrTreeData
{
	public int Id { get; set; }

	public InfrV2StatusPb Status
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public long CompleteTime { get; set; }
}
