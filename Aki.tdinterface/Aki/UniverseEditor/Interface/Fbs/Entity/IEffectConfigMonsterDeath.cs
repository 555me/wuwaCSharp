using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEffectConfigMonsterDeath : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEffectConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEffectConfigType.Death;
			}
			return (EEffectConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ParticleEffect
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string MaterialEffect
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EMonsterDeathEffectEndRule EndRule
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EMonsterDeathEffectEndRule.Any;
			}
			return (EMonsterDeathEffectEndRule)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IEffectConfigMonsterDeath GetRootAsIEffectConfigMonsterDeath(ByteBuffer _bb)
	{
		return GetRootAsIEffectConfigMonsterDeath(_bb, default);
	}

	public static IEffectConfigMonsterDeath GetRootAsIEffectConfigMonsterDeath(ByteBuffer _bb, IEffectConfigMonsterDeath obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEffectConfigMonsterDeath __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}
