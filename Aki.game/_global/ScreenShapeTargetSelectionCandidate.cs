public class ScreenShapeTargetSelectionCandidate
{
	public EntityHandle Handle { get; }

	public string SocketName { get; }

	public double Score { get; set; }

	public ScreenShapeTargetSelectionCandidate(EntityHandle handle, string socketName)
	{
		Handle = handle;
		SocketName = socketName;
	}
}
