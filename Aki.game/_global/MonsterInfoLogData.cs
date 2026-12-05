public class MonsterInfoLogData
{
	public int pbdata_id;

	public int config_type;

	public MonsterInfoLogData(MonsterInfoLogData data = null)
	{
		if (data != null)
		{
			pbdata_id = data.pbdata_id;
			config_type = data.config_type;
		}
	}
}
