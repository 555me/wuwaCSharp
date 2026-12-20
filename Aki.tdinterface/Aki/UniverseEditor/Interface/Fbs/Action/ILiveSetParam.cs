using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveSetParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TLiveParamConfig ParamType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TLiveParamConfig.NONE;
			}
			return (TLiveParamConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ILiveSetParam GetRootAsILiveSetParam(ByteBuffer _bb)
	{
		return GetRootAsILiveSetParam(_bb, default);
	}

	public static ILiveSetParam GetRootAsILiveSetParam(ByteBuffer _bb, ILiveSetParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveSetParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Param<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILiveDanmakuIntervalParam ParamAsILiveDanmakuIntervalParam()
	{
		return this.Param<ILiveDanmakuIntervalParam>().Value;
	}

	public ILiveDanmakuTrackCountParam ParamAsILiveDanmakuTrackCountParam()
	{
		return this.Param<ILiveDanmakuTrackCountParam>().Value;
	}

	public ILiveForceDanmakuParam ParamAsILiveForceDanmakuParam()
	{
		return this.Param<ILiveForceDanmakuParam>().Value;
	}

	public ILiveHeatParam ParamAsILiveHeatParam()
	{
		return this.Param<ILiveHeatParam>().Value;
	}

	public ILiveLikeParam ParamAsILiveLikeParam()
	{
		return this.Param<ILiveLikeParam>().Value;
	}
}
