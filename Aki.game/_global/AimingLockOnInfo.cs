public class AimingLockOnInfo
{
	public EntityHandle? Target;

	public string SocketName = "";

	public void Reset()
	{
		Target = null;
		SocketName = "";
	}
}
