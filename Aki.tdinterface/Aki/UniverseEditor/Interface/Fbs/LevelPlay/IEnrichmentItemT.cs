using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IEnrichmentItemT
{
	public int ItemId { get; set; }

	public EEnrichmentAreaType EnrichmentAreaType { get; set; }

	public int LevelId { get; set; }

	public int EnrichmentId { get; set; }

	public List<int> EntityIds { get; set; }

	public byte NullMask { get; set; }

	public IEnrichmentItemT()
	{
		ItemId = 0;
		EnrichmentAreaType = EEnrichmentAreaType.BigWorld;
		LevelId = 0;
		EnrichmentId = 0;
		EntityIds = null;
		NullMask = 0;
	}
}
