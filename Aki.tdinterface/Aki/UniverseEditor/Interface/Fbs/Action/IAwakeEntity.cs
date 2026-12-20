using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAwakeEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TAwakePosOption PositionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TAwakePosOption.NONE;
			}
			return (TAwakePosOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsSnap
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int EntityIdsLength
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

	public static IAwakeEntity GetRootAsIAwakeEntity(ByteBuffer _bb)
	{
		return GetRootAsIAwakeEntity(_bb, default);
	}

	public static IAwakeEntity GetRootAsIAwakeEntity(ByteBuffer _bb, IAwakeEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAwakeEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Position<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAwakeWithPositionEntity PositionAsIAwakeWithPositionEntity()
	{
		return this.Position<IAwakeWithPositionEntity>().Value;
	}

	public IAwakeWithTransformVar PositionAsIAwakeWithTransformVar()
	{
		return this.Position<IAwakeWithTransformVar>().Value;
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}
}
