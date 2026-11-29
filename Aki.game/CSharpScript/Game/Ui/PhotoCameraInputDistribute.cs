using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

namespace CSharpScript.Game.Ui;

public class PhotoCameraInputDistribute : InputDistributeSetup
{
	public override bool OnRefresh()
	{
		CameraSpecialGameplayController cameraSpecialGameplayController = CameraController.Instance.MainModel.FightCamera?.LogicComponent?.CameraSpecialGameplayController;
		if (cameraSpecialGameplayController == null || !cameraSpecialGameplayController.CheckIsInSpecialGameplay(4))
		{
			return false;
		}
		PhotoCameraType? photoCameraType = cameraSpecialGameplayController.GetCurrentGameplay<PhotoCamera>()?.CurrentMode;
		List<string> list = new List<string> { "UiInputRoot" };
		if (PhotoCameraUtil.IsModeAllowCharacterMove(photoCameraType) && !PhotoCameraUtil.IsMoveBlocked())
		{
			list.Add("FightInputRoot.FightInput.AxisInput.MoveInput");
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("mode", photoCameraType);
		buffer[1] = ("tags", list);
		instance.Info((ELogModule)31, (ELogAuthor)10, "[InputDistribute]拍照相机输入分发", (ReadOnlySpan<(string, object)>)buffer);
		SetInputDistributeTags(list);
		return true;
	}
}
