using System;

namespace CSharpScript.Game.Module.WorldMap.SubViews.MapMarkToggle;

public interface IMapMarkProgressItemData
{
	string NameId { get; set; }

	float Progress { get; set; }

	float ProgressMax { get; set; }

	float ProgressMin { get; set; }

	Action<float>? SetProgressCallback { get; set; }
}
