using Aki.Protocol;

namespace CSharpScript.Game.Module.VillageInfr;

public interface IVillageInfrTreeData
{
	int Id { get; set; }

	InfrV2StatusPb Status { get; set; }

	long CompleteTime { get; set; }
}
