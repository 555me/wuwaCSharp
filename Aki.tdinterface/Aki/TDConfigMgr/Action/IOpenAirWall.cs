using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOpenAirWall : IToggleAirWallType
{
	protected new Aki.TDConfigMgr.Action.Fb.IOpenAirWall? FbInstance;

	protected new IOpenAirWall_SetValue? PocoInterface;

	public override EToggleAirWall Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EToggleAirWall.Open;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string? HitEffectData
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HitEffectData;
			}
			return PocoInterface?.HitEffectData;
		}
		set
		{
			GetOrCreatePoco().HitEffectData = value;
		}
	}

	public virtual float? HitCd
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HitCd;
			}
			return PocoInterface?.HitCd;
		}
		set
		{
			GetOrCreatePoco().HitCd = value;
		}
	}

	public virtual string? AirWallEffectData
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AirWallEffectData;
			}
			return PocoInterface?.AirWallEffectData;
		}
		set
		{
			GetOrCreatePoco().AirWallEffectData = value;
		}
	}

	public virtual string? VectorArrayAirWallEffectData
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VectorArrayAirWallEffectData;
			}
			return PocoInterface?.VectorArrayAirWallEffectData;
		}
		set
		{
			GetOrCreatePoco().VectorArrayAirWallEffectData = value;
		}
	}

	public virtual int? AirWallEffectSplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AirWallEffectSplineEntityId;
			}
			return PocoInterface?.AirWallEffectSplineEntityId;
		}
		set
		{
			GetOrCreatePoco().AirWallEffectSplineEntityId = value;
		}
	}

	public virtual float? AirWallEffectHeight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AirWallEffectHeight;
			}
			return PocoInterface?.AirWallEffectHeight;
		}
		set
		{
			GetOrCreatePoco().AirWallEffectHeight = value;
		}
	}

	public virtual float? AirWallEffectThickness
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AirWallEffectThickness;
			}
			return PocoInterface?.AirWallEffectThickness;
		}
		set
		{
			GetOrCreatePoco().AirWallEffectThickness = value;
		}
	}

	public virtual EAirWallCollisionPreset CollisionPreset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CollisionPreset;
			}
			if (PocoInterface == null)
			{
				return EAirWallCollisionPreset.Normal;
			}
			return PocoInterface.CollisionPreset;
		}
		set
		{
			GetOrCreatePoco().CollisionPreset = value;
		}
	}

	private IOpenAirWall_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOpenAirWall 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOpenAirWall_SetValue());
	}

	public static IOpenAirWall Create(Aki.TDConfigMgr.Action.Fb.IOpenAirWall? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOpenAirWall
		{
			FbInstance = instance
		};
	}

	public static IOpenAirWall CreateFromSetValue(IOpenAirWall_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOpenAirWall
		{
			PocoInterface = value
		};
	}

	public new IOpenAirWall_SetValue ToSetValue()
	{
		return new IOpenAirWall_SetValue
		{
			Type = Type,
			HitEffectData = HitEffectData,
			HitCd = HitCd,
			AirWallEffectData = AirWallEffectData,
			VectorArrayAirWallEffectData = VectorArrayAirWallEffectData,
			AirWallEffectSplineEntityId = AirWallEffectSplineEntityId,
			AirWallEffectHeight = AirWallEffectHeight,
			AirWallEffectThickness = AirWallEffectThickness,
			CollisionPreset = CollisionPreset
		};
	}
}
