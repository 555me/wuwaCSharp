using System;

namespace CSharpScript.Game.Camera;

public class CameraNearClipConfig : IStaticVariableResetter
{
	private static int _instanceId;

	public readonly int Id;

	public bool MarkDelete;

	public ECameraNearClipType Type;

	public CameraBaseNearClipConfig? CameraBaseNearClip;

	public readonly int Priority;

	static CameraNearClipConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public CameraNearClipConfig(int priority)
	{
		Priority = priority;
		Id = ++_instanceId;
	}

	public bool IsValid()
	{
		return true;
	}

	public int SetRelativeNearClip(ECameraRelativeNearClipTargetType targetType, float distance)
	{
		Type = ECameraNearClipType.Relative;
		CameraBaseNearClip = new CameraRelativeNearClipConfig(targetType, distance);
		return Id;
	}

	public int SetAbsoluteNearClip(float distance)
	{
		Type = ECameraNearClipType.Absolute;
		CameraBaseNearClip = new CameraAbsoluteNearClipConfig(distance);
		return Id;
	}

	public static void CreateStaticDefaultValue()
	{
		_instanceId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		_instanceId = 0;
	}
}
