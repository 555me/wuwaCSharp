using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEnrichmentAreaComponentT
{
	public bool Disabled { get; set; }

	public EEnrichmentAreaType EnrichmentAreaType { get; set; }

	public List<int> RefEntityIds { get; set; }

	public List<int> FogIds { get; set; }

	public byte NullMask { get; set; }

	public IEnrichmentAreaComponentT()
	{
		Disabled = false;
		EnrichmentAreaType = EEnrichmentAreaType.BigWorld;
		RefEntityIds = null;
		FogIds = null;
		NullMask = 0;
	}
}
