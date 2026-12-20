using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IProjectileMotion : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EThrowMotion Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EThrowMotion.Projectile;
			}
			return (EThrowMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Velocity
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float AngularVelocity
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public string CameraShake
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ISpeedCurveMotion? MatchSpeedCurve
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ISpeedCurveMotion).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IProjectileMotion GetRootAsIProjectileMotion(ByteBuffer _bb)
	{
		return GetRootAsIProjectileMotion(_bb, default);
	}

	public static IProjectileMotion GetRootAsIProjectileMotion(ByteBuffer _bb, IProjectileMotion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProjectileMotion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
