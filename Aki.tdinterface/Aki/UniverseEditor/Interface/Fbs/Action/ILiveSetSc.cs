using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveSetSc : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TLiveScOperation OperationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TLiveScOperation.NONE;
			}
			return (TLiveScOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ILiveSetSc GetRootAsILiveSetSc(ByteBuffer _bb)
	{
		return GetRootAsILiveSetSc(_bb, default);
	}

	public static ILiveSetSc GetRootAsILiveSetSc(ByteBuffer _bb, ILiveSetSc obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveSetSc __assign(int _i, ByteBuffer _bb)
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

	public ILiveClearScConfig OperationAsILiveClearScConfig()
	{
		return this.Operation<ILiveClearScConfig>().Value;
	}

	public ILiveSendScConfig OperationAsILiveSendScConfig()
	{
		return this.Operation<ILiveSendScConfig>().Value;
	}
}
