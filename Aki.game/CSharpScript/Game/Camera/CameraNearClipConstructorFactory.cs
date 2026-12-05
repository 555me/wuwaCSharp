namespace CSharpScript.Game.Camera;

public static class CameraNearClipConstructorFactory
{
	public static ICameraNearClipAction<CameraBaseNearClipConfig>? Create(ECameraNearClipType type, int id, CameraBaseNearClipConfig config)
	{
		return type switch
		{
			ECameraNearClipType.Relative => (ICameraNearClipAction<CameraBaseNearClipConfig>?)new CameraRelativeNearClipAction(id, (CameraRelativeNearClipConfig)config), 
			ECameraNearClipType.Absolute => new CameraAbsoluteNearClipAction(id, (CameraAbsoluteNearClipConfig)config), 
			_ => null, 
		};
	}
}
