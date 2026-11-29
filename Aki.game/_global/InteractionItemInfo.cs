using System.Collections.Generic;

public class InteractionItemInfo
{
	public IReadOnlySet<string> Foliages { get; set; }

	public IReadOnlySet<string> StaticMeshes { get; set; }

	public string AudioKey { get; set; }

	public InteractionItemInfo(IReadOnlySet<string> foliages, IReadOnlySet<string> staticMeshes, string audioKey)
	{
		Foliages = foliages;
		StaticMeshes = staticMeshes;
		AudioKey = audioKey;
	}
}
