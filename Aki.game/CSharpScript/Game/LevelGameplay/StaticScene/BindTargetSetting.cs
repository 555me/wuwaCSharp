using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera.MovieCamera;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.StaticScene;

public class BindTargetSetting
{
	public EMovieCameraSequenceSettingBindTargetType BindTargetType { get; set; }

	public FName AttachSocketName
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Vector AttachLocationOffset { get; set; }

	public Rotator AttachRotatorOffset { get; set; }

	public Vector SpecificLocationOffset { get; set; }

	public Rotator SpecificRotatorOffset { get; set; }

	public Vector WorldLocation { get; set; }

	public Rotator WorldRotation { get; set; }

	public BindTargetSetting(EMovieCameraSequenceSettingBindTargetType bindTargetType, FName attachSocketName, Vector attachLocationOffset, Rotator attachRotatorOffset, Vector specificLocationOffset, Rotator specificRotatorOffset, Vector worldLocation, Rotator worldRotation)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		BindTargetType = bindTargetType;
		AttachSocketName = attachSocketName;
		AttachLocationOffset = attachLocationOffset;
		AttachRotatorOffset = attachRotatorOffset;
		SpecificLocationOffset = specificLocationOffset;
		SpecificRotatorOffset = specificRotatorOffset;
		WorldLocation = worldLocation;
		WorldRotation = worldRotation;
	}

	public bool IsBindToTarget()
	{
		return BindTargetType == EMovieCameraSequenceSettingBindTargetType.绑定到目标身上;
	}

	public bool IsBindToTargetAndPutWorld()
	{
		return BindTargetType == EMovieCameraSequenceSettingBindTargetType.根据目标位置放置到世界;
	}

	public bool IsBindToWorld()
	{
		return BindTargetType == EMovieCameraSequenceSettingBindTargetType.放置到世界;
	}
}
