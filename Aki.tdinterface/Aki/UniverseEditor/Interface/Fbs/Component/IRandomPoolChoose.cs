using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRandomPoolChoose : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMonsterChooseType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMonsterChooseType.RandomPoolChoose;
			}
			return (EMonsterChooseType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RandomPoolConfigsLength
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

	public static IRandomPoolChoose GetRootAsIRandomPoolChoose(ByteBuffer _bb)
	{
		return GetRootAsIRandomPoolChoose(_bb, default);
	}

	public static IRandomPoolChoose GetRootAsIRandomPoolChoose(ByteBuffer _bb, IRandomPoolChoose obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRandomPoolChoose __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IRandomPoolConfig? RandomPoolConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IRandomPoolConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}
