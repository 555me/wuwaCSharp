using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

internal class GazeParams
{
	public bool LockCamera;

	public float FadeInTime;

	public float? FadeOutTime;

	public float StayTime;

	public GazeParams(GrapplingHookPointComponent grapplingPoint, bool useGaze2 = false)
	{
		if (useGaze2)
		{
			IGazeNextPointAfterInteract? gazeNextPointAfterInteract = grapplingPoint.GazeNextPointAfterInteract;
			LockCamera = ((gazeNextPointAfterInteract != null) ? gazeNextPointAfterInteract.GazePerformance.LockCamera : ((bool?)null)) == true;
			IGazeNextPointAfterInteract? gazeNextPointAfterInteract2 = grapplingPoint.GazeNextPointAfterInteract;
			FadeInTime = ((gazeNextPointAfterInteract2 != null) ? gazeNextPointAfterInteract2.GazePerformance.FadeInTime : 0f);
			IGazeNextPointAfterInteract? gazeNextPointAfterInteract3 = grapplingPoint.GazeNextPointAfterInteract;
			FadeOutTime = ((gazeNextPointAfterInteract3 != null) ? gazeNextPointAfterInteract3.GazePerformance.FadeOutTime : ((float?)null)).GetValueOrDefault();
			IGazeNextPointAfterInteract? gazeNextPointAfterInteract4 = grapplingPoint.GazeNextPointAfterInteract;
			StayTime = ((gazeNextPointAfterInteract4 != null) ? gazeNextPointAfterInteract4.GazePerformance.StayTime : 0f);
		}
		else
		{
			ICameraGaze? cameraGaze = grapplingPoint.CameraGaze;
			LockCamera = ((cameraGaze != null) ? cameraGaze.LockCamera : ((bool?)null)) == true;
			ICameraGaze? cameraGaze2 = grapplingPoint.CameraGaze;
			FadeInTime = ((cameraGaze2 != null) ? cameraGaze2.FadeInTime : 0f);
			ICameraGaze? cameraGaze3 = grapplingPoint.CameraGaze;
			FadeOutTime = ((cameraGaze3 != null) ? cameraGaze3.FadeOutTime : ((float?)null));
			ICameraGaze? cameraGaze4 = grapplingPoint.CameraGaze;
			StayTime = ((cameraGaze4 != null) ? cameraGaze4.StayTime : 0f);
		}
	}
}
