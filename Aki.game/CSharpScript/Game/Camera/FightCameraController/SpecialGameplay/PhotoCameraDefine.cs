using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PhotoCameraDefine
{
	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<PhotoCameraType, string> PhotoModeConfigPathMap = new Dictionary<PhotoCameraType, string>
	{
		{
			PhotoCameraType.Normal,
			"/Game/Aki/Data/Camera/PhotoCamera/DA/DA_Normal_PhotoCameraConfig.DA_Normal_PhotoCameraConfig"
		},
		{
			PhotoCameraType.Selfie,
			"/Game/Aki/Data/Camera/PhotoCamera/DA/DA_Selfie_PhotoCameraConfig.DA_Selfie_PhotoCameraConfig"
		},
		{
			PhotoCameraType.FirstPerson,
			"/Game/Aki/Data/Camera/PhotoCamera/DA/DA_FirstPerson_PhotoCameraConfig.DA_FirstPerson_PhotoCameraConfig"
		},
		{
			PhotoCameraType.Drone,
			"/Game/Aki/Data/Camera/PhotoCamera/DA/DA_Drone_PhotoCameraConfig.DA_Drone_PhotoCameraConfig"
		}
	};
}
