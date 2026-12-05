using System;

namespace CSharpScript.Game.Module.WorldMap.SubViews.MapMarkToggle;

public class MapMarkProgressItemData : IMapMarkProgressItemData
{
	public string NameId { get; set; } = "";

	public float Progress { get; set; }

	public float ProgressMax { get; set; }

	public float ProgressMin { get; set; }

	public Action<float>? SetProgressCallback { get; set; }
}
