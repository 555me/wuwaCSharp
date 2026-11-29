namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseBuildingData
{
	public int Id;

	public static TrapDefenseBuildingData Create(int id)
	{
		TrapDefenseBuildingData trapDefenseBuildingData = new TrapDefenseBuildingData(id);
		trapDefenseBuildingData.Init();
		return trapDefenseBuildingData;
	}

	private TrapDefenseBuildingData(int id)
	{
		Id = id;
	}

	private void Init()
	{
	}
}
