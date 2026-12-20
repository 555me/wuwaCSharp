using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILimitPlayerOperation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TLimitPlayOperation TypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TLimitPlayOperation.NONE;
			}
			return (TLimitPlayOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ILimitPlayerOperation GetRootAsILimitPlayerOperation(ByteBuffer _bb)
	{
		return GetRootAsILimitPlayerOperation(_bb, default);
	}

	public static ILimitPlayerOperation GetRootAsILimitPlayerOperation(ByteBuffer _bb, ILimitPlayerOperation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILimitPlayerOperation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Type<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILimitPlayerAction TypeAsILimitPlayerAction()
	{
		return this.Type<ILimitPlayerAction>().Value;
	}

	public ILimitPlayerBlockAll TypeAsILimitPlayerBlockAll()
	{
		return this.Type<ILimitPlayerBlockAll>().Value;
	}

	public ILimitPlayerCamera TypeAsILimitPlayerCamera()
	{
		return this.Type<ILimitPlayerCamera>().Value;
	}

	public ILimitPlayerMouse TypeAsILimitPlayerMouse()
	{
		return this.Type<ILimitPlayerMouse>().Value;
	}

	public ILimitPlayerMove TypeAsILimitPlayerMove()
	{
		return this.Type<ILimitPlayerMove>().Value;
	}

	public ILimitPlayerMoveNew TypeAsILimitPlayerMoveNew()
	{
		return this.Type<ILimitPlayerMoveNew>().Value;
	}

	public ILimitPlayerUI TypeAsILimitPlayerUI()
	{
		return this.Type<ILimitPlayerUI>().Value;
	}
}
