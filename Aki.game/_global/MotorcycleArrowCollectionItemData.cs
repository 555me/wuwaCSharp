using Aki.Config;

public class MotorcycleArrowCollectionItemData
{
	public int Id;

	public MotorFightItem Config;

	public bool IsShowStrengthen;

	public bool IsUnlock = true;

	public int Pos;

	public int Num;

	public static MotorcycleArrowCollectionItemData Create(MotorFightItem config, int pos)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return new MotorcycleArrowCollectionItemData(config.Id)
		{
			Config = config,
			Pos = pos,
			Num = 1
		};
	}

	private MotorcycleArrowCollectionItemData(int id)
	{
		Id = id;
	}

	public void SetIsShowStrengthen(bool show)
	{
		IsShowStrengthen = show;
	}
}
