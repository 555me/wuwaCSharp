using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelFlow.Section;

public class LevelFlowData
{
	private readonly Dictionary<int, TSectionCreator> SectionMap = new Dictionary<int, TSectionCreator>();

	private int Capacity;

	public virtual void Init()
	{
	}

	protected void Register(TSectionCreator creator)
	{
		SectionMap.Add(Capacity, creator);
		Capacity++;
	}

	public LevelFlowSection? GetSection(int index)
	{
		if (!SectionMap.TryGetValue(index, out TSectionCreator value))
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, $"LevelFlowSection index={index} not registered.", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return value();
	}

	public int GetCapacity()
	{
		return Capacity;
	}
}
