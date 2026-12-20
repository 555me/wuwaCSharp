using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveSetDanmaku : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TLiveDanmakuOperation OperationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TLiveDanmakuOperation.NONE;
			}
			return (TLiveDanmakuOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ILiveSetDanmaku GetRootAsILiveSetDanmaku(ByteBuffer _bb)
	{
		return GetRootAsILiveSetDanmaku(_bb, default);
	}

	public static ILiveSetDanmaku GetRootAsILiveSetDanmaku(ByteBuffer _bb, ILiveSetDanmaku obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveSetDanmaku __assign(int _i, ByteBuffer _bb)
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

	public ILiveLoadDanmakuConfig OperationAsILiveLoadDanmakuConfig()
	{
		return this.Operation<ILiveLoadDanmakuConfig>().Value;
	}

	public ILiveStartInteractDanmakuConfig OperationAsILiveStartInteractDanmakuConfig()
	{
		return this.Operation<ILiveStartInteractDanmakuConfig>().Value;
	}

	public ILiveStopInteractDanmakuConfig OperationAsILiveStopInteractDanmakuConfig()
	{
		return this.Operation<ILiveStopInteractDanmakuConfig>().Value;
	}

	public ILiveUnloadDanmakuConfig OperationAsILiveUnloadDanmakuConfig()
	{
		return this.Operation<ILiveUnloadDanmakuConfig>().Value;
	}
}
