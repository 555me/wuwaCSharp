using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public struct IEntityOwnerData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int LevelId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int OwnerTypeLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int OwnerLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static IEntityOwnerData GetRootAsIEntityOwnerData(ByteBuffer _bb)
	{
		return GetRootAsIEntityOwnerData(_bb, default);
	}

	public static IEntityOwnerData GetRootAsIEntityOwnerData(ByteBuffer _bb, IEntityOwnerData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityOwnerData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TEntityOwner OwnerType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TEntityOwner.NONE;
		}
		return (TEntityOwner)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? Owner<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
