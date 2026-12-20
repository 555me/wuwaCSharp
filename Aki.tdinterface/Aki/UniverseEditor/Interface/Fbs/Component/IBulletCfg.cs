using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IBulletCfg : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CreateConditionsTypeLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CreateConditionsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IBulletCfg GetRootAsIBulletCfg(ByteBuffer _bb)
	{
		return GetRootAsIBulletCfg(_bb, default);
	}

	public static IBulletCfg GetRootAsIBulletCfg(ByteBuffer _bb, IBulletCfg obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBulletCfg __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TBulletCreateCondition CreateConditionsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TBulletCreateCondition.NONE;
		}
		return (TBulletCreateCondition)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? CreateConditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
