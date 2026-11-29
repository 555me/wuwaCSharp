using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay;

public class CombinationContext : GeneralContext
{
	public List<GeneralContext>? Contexts;

	public CombinationContext()
	{
		Type = EGeneralContextType.Combination;
	}

	public override void Reset()
	{
		Contexts = null;
	}

	public static CombinationContext Create(params GeneralContext[] contexts)
	{
		CombinationContext combinationContext = GeneralContext.GetObj(EGeneralContextType.Combination, null, () => new CombinationContext()) as CombinationContext;
		combinationContext.Contexts = new List<GeneralContext>();
		foreach (GeneralContext generalContext in contexts)
		{
			if (generalContext.Type == EGeneralContextType.Combination)
			{
				if ((generalContext as CombinationContext).Contexts != null)
				{
					combinationContext.Contexts.AddRange((generalContext as CombinationContext).Contexts);
				}
			}
			else
			{
				combinationContext.Contexts.Add(generalContext);
			}
		}
		return combinationContext;
	}

	public T? GetContextByType<T>(EGeneralContextType type) where T : GeneralContext
	{
		if (Contexts == null)
		{
			return null;
		}
		for (int num = Contexts.Count - 1; num >= 0; num--)
		{
			GeneralContext generalContext = Contexts[num];
			if (generalContext.Type == type)
			{
				return generalContext as T;
			}
		}
		return null;
	}
}
