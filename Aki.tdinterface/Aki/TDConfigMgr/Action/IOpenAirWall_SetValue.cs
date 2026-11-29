namespace Aki.TDConfigMgr.Action;

public class IOpenAirWall_SetValue
{
	public EToggleAirWall Type;

	public string? HitEffectData;

	public float? HitCd;

	public string? AirWallEffectData;

	public string? VectorArrayAirWallEffectData;

	public int? AirWallEffectSplineEntityId;

	public float? AirWallEffectHeight;

	public float? AirWallEffectThickness;

	public EAirWallCollisionPreset CollisionPreset;
}
