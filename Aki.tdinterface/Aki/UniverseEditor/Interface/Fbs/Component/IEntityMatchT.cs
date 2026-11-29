using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityMatchT
{
	public bool AllCharacter { get; set; }

	public bool OnlyPlayer { get; set; }

	public List<IEntityCategoryT> Categories { get; set; }

	public List<int> EntityIds { get; set; }

	public List<IEntityStateT> States { get; set; }

	public List<string> PerformanceStates { get; set; }

	public byte NullMask { get; set; }

	public IEntityMatchT()
	{
		AllCharacter = false;
		OnlyPlayer = false;
		Categories = null;
		EntityIds = null;
		States = null;
		PerformanceStates = null;
		NullMask = 0;
	}
}
