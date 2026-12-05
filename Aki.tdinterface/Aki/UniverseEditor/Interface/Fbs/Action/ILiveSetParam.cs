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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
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

	public static Offset<ILiveSetParam> CreateILiveSetParam(FlatBufferBuilder builder, TLiveParamConfig Param_type = TLiveParamConfig.NONE, int ParamOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddParam(builder, ParamOffset);
		AddParamType(builder, Param_type);
		return EndILiveSetParam(builder);
	}

	public static void StartILiveSetParam(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddParamType(FlatBufferBuilder builder, TLiveParamConfig paramType)
	{
		builder.AddByte(0, (byte)paramType, (byte)0);
	}

	public static void AddParam(FlatBufferBuilder builder, int paramOffset)
	{
		builder.AddOffset(1, paramOffset, 0);
	}

	public static Offset<ILiveSetParam> EndILiveSetParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveSetParam>(builder.EndTable());
	}

	public ILiveSetParamT UnPack()
	{
		ILiveSetParamT liveSetParamT = new ILiveSetParamT();
		UnPackTo(liveSetParamT);
		return liveSetParamT;
	}

	public void UnPackTo(ILiveSetParamT _o)
	{
		_o.Param = new TLiveParamConfigUnion();
		_o.Param.Type = ParamType;
		switch (ParamType)
		{
		case TLiveParamConfig.ILiveDanmakuIntervalParam:
			_o.Param.Value = (this.Param<ILiveDanmakuIntervalParam>().HasValue ? this.Param<ILiveDanmakuIntervalParam>().Value.UnPack() : null);
			break;
		case TLiveParamConfig.ILiveDanmakuTrackCountParam:
			_o.Param.Value = (this.Param<ILiveDanmakuTrackCountParam>().HasValue ? this.Param<ILiveDanmakuTrackCountParam>().Value.UnPack() : null);
			break;
		case TLiveParamConfig.ILiveForceDanmakuParam:
			_o.Param.Value = (this.Param<ILiveForceDanmakuParam>().HasValue ? this.Param<ILiveForceDanmakuParam>().Value.UnPack() : null);
			break;
		case TLiveParamConfig.ILiveHeatParam:
			_o.Param.Value = (this.Param<ILiveHeatParam>().HasValue ? this.Param<ILiveHeatParam>().Value.UnPack() : null);
			break;
		case TLiveParamConfig.ILiveLikeParam:
			_o.Param.Value = (this.Param<ILiveLikeParam>().HasValue ? this.Param<ILiveLikeParam>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ILiveSetParam> Pack(FlatBufferBuilder builder, ILiveSetParamT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TLiveParamConfig param_type = ((_o.Param != null) ? _o.Param.Type : TLiveParamConfig.NONE);
		int paramOffset = ((_o.Param != null) ? TLiveParamConfigUnion.Pack(builder, _o.Param) : 0);
		return CreateILiveSetParam(builder, param_type, paramOffset);
	}
}
