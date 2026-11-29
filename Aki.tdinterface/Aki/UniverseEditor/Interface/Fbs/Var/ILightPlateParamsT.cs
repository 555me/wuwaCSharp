using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ILightPlateParamsT
{
	public EParamsPreset Type { get; set; }

	public float RayCastingDetectDis { get; set; }

	public float MaxDegreeAngle { get; set; }

	public float ReturnSpeedDegreePerSecond { get; set; }

	public float FollowSpeedDegreePerSecond { get; set; }

	public float MinActiveRadius { get; set; }

	public float MaxActiveRadius { get; set; }

	public bool EnableLightPlate { get; set; }

	public List<int> IgnoreEntities { get; set; }

	public bool DoNotNeedRayCasting { get; set; }

	public bool MultiPlateMode { get; set; }

	public bool LockCollisionMode { get; set; }

	public byte NullMask { get; set; }

	public ILightPlateParamsT()
	{
		Type = EParamsPreset.Decal;
		RayCastingDetectDis = 0f;
		MaxDegreeAngle = 0f;
		ReturnSpeedDegreePerSecond = 0f;
		FollowSpeedDegreePerSecond = 0f;
		MinActiveRadius = 0f;
		MaxActiveRadius = 0f;
		EnableLightPlate = false;
		IgnoreEntities = null;
		DoNotNeedRayCasting = false;
		MultiPlateMode = false;
		LockCollisionMode = false;
		NullMask = 0;
	}
}
