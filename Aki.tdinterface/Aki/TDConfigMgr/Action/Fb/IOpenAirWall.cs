using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IOpenAirWall : IToggleAirWallType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IOpenAirWall Instance;

	public override EToggleAirWall Type => (EToggleAirWall)Instance.Type;

	public virtual string? HitEffectData => Instance.HitEffectData;

	public virtual float? HitCd
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.HitCd;
		}
	}

	public virtual string? AirWallEffectData => Instance.AirWallEffectData;

	public virtual string? VectorArrayAirWallEffectData => Instance.VectorArrayAirWallEffectData;

	public virtual int? AirWallEffectSplineEntityId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.AirWallEffectSplineEntityId;
		}
	}

	public virtual float? AirWallEffectHeight
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.AirWallEffectHeight;
		}
	}

	public virtual float? AirWallEffectThickness
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.AirWallEffectThickness;
		}
	}

	public virtual EAirWallCollisionPreset CollisionPreset => (EAirWallCollisionPreset)Instance.CollisionPreset;

	public static IOpenAirWall Create(Aki.UniverseEditor.Interface.Fbs.Action.IOpenAirWall? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IOpenAirWall
		{
			Instance = instance.Value
		};
	}
}
