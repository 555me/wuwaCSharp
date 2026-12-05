using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IScanEnrichmentAreaT
{
	public EEnrichmentAreaType EnrichmentAreaType { get; set; }

	public int EnrichmentAreaEntityId { get; set; }

	public IScanEnrichmentAreaT()
	{
		EnrichmentAreaType = EEnrichmentAreaType.BigWorld;
		EnrichmentAreaEntityId = 0;
	}
}
