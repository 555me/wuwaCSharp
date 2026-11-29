public class LockOnInfo
{
	public EntityHandle? EntityHandle;

	public string SocketName = "";

	public LockOnInfo(EntityHandle? entityHandle = null, string socketName = "")
	{
		EntityHandle = entityHandle;
		SocketName = socketName;
	}

	public void Copy(LockOnInfo info)
	{
		EntityHandle = info.EntityHandle;
		SocketName = info.SocketName;
	}

	public bool Equal(LockOnInfo info)
	{
		if (EntityHandle?.Id == info.EntityHandle?.Id)
		{
			return SocketName == info.SocketName;
		}
		return false;
	}

	public bool Different(LockOnInfo info)
	{
		if (EntityHandle == info.EntityHandle)
		{
			if (SocketName != info.SocketName && !string.IsNullOrEmpty(info.SocketName))
			{
				return !string.IsNullOrEmpty(SocketName);
			}
			return false;
		}
		return true;
	}
}
