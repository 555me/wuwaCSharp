namespace CSharpScript.Game.Module.TrapDefense;

public class MarkFactory
{
	public static TrapMapEntity CreateAndAssembleMark(ITrapDefenseMarkInfo param)
	{
		TrapMapEntity trapMapEntity = CreateDefaultEntity(param);
		AssembleMarkComponents(trapMapEntity, param);
		return trapMapEntity;
	}

	private static void AssembleMarkComponents(TrapMapEntity entity, ITrapDefenseMarkInfo param)
	{
		if (TrapDefenseDefine.markAssembleRegisterMap.TryGetValue(param.MarkType, out ETrapDefenseMapComponent[] value))
		{
			ETrapDefenseMapComponent[] array = value;
			foreach (ETrapDefenseMapComponent componentType in array)
			{
				entity.AddComponent<TrapMapComponentBase>(componentType);
			}
		}
	}

	private static TrapMapEntity CreateDefaultEntity(ITrapDefenseMarkInfo param)
	{
		return new TrapMapEntity();
	}
}
