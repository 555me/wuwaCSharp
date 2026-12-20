using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHandBookModifySystemProgress : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public THandBookProgressOption OperationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return THandBookProgressOption.NONE;
			}
			return (THandBookProgressOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IHandBookModifySystemProgress GetRootAsIHandBookModifySystemProgress(ByteBuffer _bb)
	{
		return GetRootAsIHandBookModifySystemProgress(_bb, default);
	}

	public static IHandBookModifySystemProgress GetRootAsIHandBookModifySystemProgress(ByteBuffer _bb, IHandBookModifySystemProgress obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHandBookModifySystemProgress __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Operation<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHandBookGrantEmojiOption OperationAsIHandBookGrantEmojiOption()
	{
		return this.Operation<IHandBookGrantEmojiOption>().Value;
	}

	public IHandBookRollbackEmojiOption OperationAsIHandBookRollbackEmojiOption()
	{
		return this.Operation<IHandBookRollbackEmojiOption>().Value;
	}
}
