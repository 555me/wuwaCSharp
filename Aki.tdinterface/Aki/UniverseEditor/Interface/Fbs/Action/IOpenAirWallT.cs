namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenAirWallT
{
	public EToggleAirWall Type { get; set; }

	public string HitEffectData { get; set; }

	public float HitCd { get; set; }

	public string AirWallEffectData { get; set; }

	public string VectorArrayAirWallEffectData { get; set; }

	public int AirWallEffectSplineEntityId { get; set; }

	public float AirWallEffectHeight { get; set; }

	public float AirWallEffectThickness { get; set; }

	public EAirWallCollisionPreset CollisionPreset { get; set; }

	public byte NullMask { get; set; }

	public IOpenAirWallT()
	{
		Type = EToggleAirWall.Open;
		HitEffectData = null;
		HitCd = 0f;
		AirWallEffectData = null;
		VectorArrayAirWallEffectData = null;
		AirWallEffectSplineEntityId = 0;
		AirWallEffectHeight = 0f;
		AirWallEffectThickness = 0f;
		CollisionPreset = EAirWallCollisionPreset.Normal;
		NullMask = 0;
	}
}
