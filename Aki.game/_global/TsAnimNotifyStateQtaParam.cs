internal class TsAnimNotifyStateQtaParam
{
	public int QtaHandleId;

	public TsAnimNotifyStateQtaParam(int qtaHandleId)
	{
		QtaHandleId = qtaHandleId;
	}

	public static string GetKey(int entityId, int notifyId)
	{
		return $"${entityId}_${notifyId}";
	}
}
