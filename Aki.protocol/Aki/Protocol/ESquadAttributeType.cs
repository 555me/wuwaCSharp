using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ESquadAttributeType
{
	[OriginalName("ESquadAttributeType_None")]
	None,
	[OriginalName("EnsembleEnergyMax")]
	EnsembleEnergyMax,
	[OriginalName("EnsembleEnergy")]
	EnsembleEnergy,
	[OriginalName("ESquadAttributeType_Max")]
	Max
}
