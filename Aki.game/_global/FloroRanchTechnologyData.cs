using Aki.Config;

public class FloroRanchTechnologyData
{
	private FloroRanchTech Config;

	private bool IsUnLockInternal;

	public bool IsUnLock => IsUnLockInternal;

	public int Id => Config.Id;

	public string Name => Config.Name;

	public int Column => Config.Column;

	public int Row => Config.Row;

	public int Cost => Config.Cost;

	public string Des => Config.Desc;

	public int[] PreNode => Config.GetPreNodeArray();

	public string Icon => Config.Icon;

	public FloroRanchTechnologyData(FloroRanchTech config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void UpdateUnLockState(bool isUnLock)
	{
		IsUnLockInternal = isUnLock;
	}
}
