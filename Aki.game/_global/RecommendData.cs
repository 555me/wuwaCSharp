using System.Collections.Generic;

public class RecommendData
{
	public int RoleId;

	public List<int> MonsterIdList;

	public int FetterGroupId;

	public int MainPropId;

	public RecommendData()
	{
		MonsterIdList = new List<int>();
	}
}
