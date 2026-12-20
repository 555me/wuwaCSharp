using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IFindSunSpiritGridConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int GridsTypeLength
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

	public int GridsLength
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

	public IVector2? BoardSize
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IFindSunSpiritGridConfig GetRootAsIFindSunSpiritGridConfig(ByteBuffer _bb)
	{
		return GetRootAsIFindSunSpiritGridConfig(_bb, default);
	}

	public static IFindSunSpiritGridConfig GetRootAsIFindSunSpiritGridConfig(ByteBuffer _bb, IFindSunSpiritGridConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFindSunSpiritGridConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TFindSunSpiritGrid GridsType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TFindSunSpiritGrid.NONE;
		}
		return (TFindSunSpiritGrid)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? Grids<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
