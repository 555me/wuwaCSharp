namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseAuxiliaryData
{
	public int Id;

	public static TrapDefenseAuxiliaryData Create(int id)
	{
		TrapDefenseAuxiliaryData trapDefenseAuxiliaryData = new TrapDefenseAuxiliaryData(id);
		trapDefenseAuxiliaryData.Init();
		return trapDefenseAuxiliaryData;
	}

	private TrapDefenseAuxiliaryData(int id)
	{
		Id = id;
	}

	private void Init()
	{
	}
}
