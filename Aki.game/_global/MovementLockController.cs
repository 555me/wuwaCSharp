using System;

[Controller(0)]
public class MovementLockController : ControllerBase
{
	public EMovementLockMode LockMode;

	private static MovementLockController? _Instance;

	public static MovementLockController Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		if (LockMode != EMovementLockMode.None)
		{
			Unlock();
		}
		return true;
	}

	public void Lock(EMovementLockMode lockMode)
	{
		if (LockMode != EMovementLockMode.None)
		{
			Unlock();
		}
		switch (lockMode)
		{
		case EMovementLockMode.All:
			UeMovementTickController.SetTickManageMode(EMovementManageMode.None);
			break;
		case EMovementLockMode.StreamingSource:
			UeMovementTickController.SetTickManageMode(EMovementManageMode.TickWithDistance);
			break;
		}
		LockMode = lockMode;
	}

	public void Unlock()
	{
		if (LockMode != EMovementLockMode.None)
		{
			UeMovementTickController.SetTickManageMode(EMovementManageMode.Default);
			LockMode = EMovementLockMode.None;
		}
	}

	public static MovementLockController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new MovementLockController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MovementLockController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
