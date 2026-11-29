using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IEntityMatch_SetValue
{
	public bool? AllCharacter;

	public bool? OnlyPlayer;

	public List<IEntityCategory>? Categories;

	public List<int>? EntityIds;

	public List<IEntityState>? States;

	public List<string>? PerformanceStates;
}
