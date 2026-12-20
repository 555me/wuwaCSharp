using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockGridLaser : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERollBlockGridType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERollBlockGridType.Empty;
			}
			return (ERollBlockGridType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TRollBlock BlockType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TRollBlock.NONE;
			}
			return (TRollBlock)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ItemsTypeLength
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

	public int ItemsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ERollBlockLayType Direction
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return ERollBlockLayType.Left;
			}
			return (ERollBlockLayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Length
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Height
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IRollBlockGridLaser GetRootAsIRollBlockGridLaser(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockGridLaser(_bb, default);
	}

	public static IRollBlockGridLaser GetRootAsIRollBlockGridLaser(ByteBuffer _bb, IRollBlockGridLaser obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockGridLaser __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Block<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRollBlock1 BlockAsIRollBlock1()
	{
		return this.Block<IRollBlock1>().Value;
	}

	public IRollBlock2 BlockAsIRollBlock2()
	{
		return this.Block<IRollBlock2>().Value;
	}

	public TRollBlockItem ItemsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TRollBlockItem.NONE;
		}
		return (TRollBlockItem)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? Items<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}
