using System.Collections.Generic;

public class DynamicFlowInfo
{
	private readonly List<int>? DynamicFlowNpcList;

	public DynamicFlowInfo()
	{
		DynamicFlowNpcList = new List<int>();
	}

	public void Dispose()
	{
		ClearDynamicFlowNpcList();
	}

	public void AddDynamicFlowNpc(int npcPbDataId)
	{
		DynamicFlowNpcList.Add(npcPbDataId);
	}

	public void ClearDynamicFlowNpcList()
	{
		foreach (int dynamicFlowNpc in DynamicFlowNpcList)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(dynamicFlowNpc);
			if (entityByPbDataId != null)
			{
				((Entity)entityByPbDataId.Entity).GetComponent<NpcFlowComponent>()?.PlayDynamicFlowEnd();
			}
		}
		DynamicFlowNpcList.Clear();
	}
}
