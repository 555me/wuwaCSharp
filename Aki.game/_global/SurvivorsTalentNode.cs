public class SurvivorsTalentNode
{
	public int NodeId;

	public int AreaId;

	public int[] PreNodeIds;

	public int EffectId;

	public int IndexId;

	public int IndexSortId;

	public ESurvivorsTalentNodeStatus Status = ESurvivorsTalentNodeStatus.Lock;

	public SurvivorsTalentNode(int nodeId, int areaId, int[] preNodeIds, int effectId, int indexId, int indexSortId)
	{
		NodeId = nodeId;
		AreaId = areaId;
		PreNodeIds = preNodeIds;
		EffectId = effectId;
		IndexId = indexId;
		IndexSortId = indexSortId;
	}
}
