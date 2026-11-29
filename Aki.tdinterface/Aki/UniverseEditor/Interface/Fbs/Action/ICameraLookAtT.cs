using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraLookAtT
{
	public IVectorInfoT Pos { get; set; }

	public int PosEntityId { get; set; }

	public float FadeInTime { get; set; }

	public float StayTime { get; set; }

	public float FadeOutTime { get; set; }

	public bool LockCamera { get; set; }

	public IVectorInfoT CameraPos { get; set; }

	public int CameraPosEntityId { get; set; }

	public bool IsLockCameraPos { get; set; }

	public int Fov { get; set; }

	public int ArmLength { get; set; }

	public bool BanInput { get; set; }

	public bool HideUi { get; set; }

	public bool CancelBuffer { get; set; }

	public bool CancelBlendOut { get; set; }

	public bool DisableCameraOffSet { get; set; }

	public ushort NullMask { get; set; }

	public ICameraLookAtT()
	{
		Pos = null;
		PosEntityId = 0;
		FadeInTime = 0f;
		StayTime = 0f;
		FadeOutTime = 0f;
		LockCamera = false;
		CameraPos = null;
		CameraPosEntityId = 0;
		IsLockCameraPos = false;
		Fov = 0;
		ArmLength = 0;
		BanInput = false;
		HideUi = false;
		CancelBuffer = false;
		CancelBlendOut = false;
		DisableCameraOffSet = false;
		NullMask = 0;
	}
}
