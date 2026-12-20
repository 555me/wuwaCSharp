using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeLiftTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsSelf
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TLiftMoveType MoveTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TLiftMoveType.NONE;
			}
			return (TLiftMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Location
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IChangeLiftTarget GetRootAsIChangeLiftTarget(ByteBuffer _bb)
	{
		return GetRootAsIChangeLiftTarget(_bb, default);
	}

	public static IChangeLiftTarget GetRootAsIChangeLiftTarget(ByteBuffer _bb, IChangeLiftTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeLiftTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILiftMoveTypeCircular MoveTypeAsILiftMoveTypeCircular()
	{
		return this.MoveType<ILiftMoveTypeCircular>().Value;
	}

	public ILiftMoveTypeCustomSpeed MoveTypeAsILiftMoveTypeCustomSpeed()
	{
		return this.MoveType<ILiftMoveTypeCustomSpeed>().Value;
	}

	public ILiftMoveTypeDefault MoveTypeAsILiftMoveTypeDefault()
	{
		return this.MoveType<ILiftMoveTypeDefault>().Value;
	}

	public ILiftMoveTypeTeleport MoveTypeAsILiftMoveTypeTeleport()
	{
		return this.MoveType<ILiftMoveTypeTeleport>().Value;
	}
}
