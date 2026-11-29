using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

public class PhotoInputProcessorDefine
{
	[StaticVariableRuleIgnore]
	public static readonly IReadOnlyDictionary<PhotoCameraType, Func<PhotoInputProcessorBase>> PhotoInputProcessorMap = new Dictionary<PhotoCameraType, Func<PhotoInputProcessorBase>>
	{
		{
			PhotoCameraType.Normal,
			() => new PhotoInputProcessorBase()
		},
		{
			PhotoCameraType.Selfie,
			() => new PhotoInputProcessorSelfie()
		},
		{
			PhotoCameraType.FirstPerson,
			() => new PhotoInputProcessorFirstPerson()
		},
		{
			PhotoCameraType.Drone,
			() => new PhotoInputProcessorBase()
		}
	};
}
