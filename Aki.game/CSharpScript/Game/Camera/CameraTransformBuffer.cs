using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Camera;

public class CameraTransformBuffer
{
	private FightCameraLogicComponent? Camera;

	private readonly Dictionary<ECameraTransformBufferType, IPlayerTransformBuffer> CameraTransformBufferMap = new Dictionary<ECameraTransformBufferType, IPlayerTransformBuffer>();

	public void Init(FightCameraLogicComponent camera)
	{
		Camera = camera;
		MotorCycleTransformBuffer motorCycleTransformBuffer = new MotorCycleTransformBuffer();
		motorCycleTransformBuffer.Init(camera);
		CameraTransformBufferMap[ECameraTransformBufferType.MotorCycle] = motorCycleTransformBuffer;
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraTransformBuffer] Init", default(ReadOnlySpan<(string, object)>));
	}

	public void BufferPlayerLocation(float second, Vector outPlayerLocation)
	{
		if (Camera == null)
		{
			return;
		}
		foreach (IPlayerTransformBuffer value in CameraTransformBufferMap.Values)
		{
			if (value.IsValid())
			{
				value.BufferPlayerLocation(second, outPlayerLocation);
				break;
			}
		}
	}

	public void StopBufferPlayerLocation()
	{
		foreach (IPlayerTransformBuffer value in CameraTransformBufferMap.Values)
		{
			value.StopBufferPlayerLocation();
		}
	}

	public void Clear()
	{
		Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraTransformBuffer] Clear", default(ReadOnlySpan<(string, object)>));
		Camera = null;
	}
}
