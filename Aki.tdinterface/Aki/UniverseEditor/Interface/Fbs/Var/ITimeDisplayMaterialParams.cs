using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct ITimeDisplayMaterialParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EParamsPreset Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EParamsPreset.Decal;
			}
			return (EParamsPreset)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTimeDisplayParams TimeDisplayParamsType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTimeDisplayParams.NONE;
			}
			return (TTimeDisplayParams)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimeDisplayMaterialParams GetRootAsITimeDisplayMaterialParams(ByteBuffer _bb)
	{
		return GetRootAsITimeDisplayMaterialParams(_bb, default);
	}

	public static ITimeDisplayMaterialParams GetRootAsITimeDisplayMaterialParams(ByteBuffer _bb, ITimeDisplayMaterialParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimeDisplayMaterialParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TimeDisplayParams<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITimeDisplayParamsConstant TimeDisplayParamsAsITimeDisplayParamsConstant()
	{
		return this.TimeDisplayParams<ITimeDisplayParamsConstant>().Value;
	}

	public ITimeDisplayParamsVar TimeDisplayParamsAsITimeDisplayParamsVar()
	{
		return this.TimeDisplayParams<ITimeDisplayParamsVar>().Value;
	}

	public static Offset<ITimeDisplayMaterialParams> CreateITimeDisplayMaterialParams(FlatBufferBuilder builder, EParamsPreset Type = EParamsPreset.Decal, TTimeDisplayParams TimeDisplayParams_type = TTimeDisplayParams.NONE, int TimeDisplayParamsOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTimeDisplayParams(builder, TimeDisplayParamsOffset);
		AddTimeDisplayParamsType(builder, TimeDisplayParams_type);
		AddType(builder, Type);
		return EndITimeDisplayMaterialParams(builder);
	}

	public static void StartITimeDisplayMaterialParams(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EParamsPreset type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTimeDisplayParamsType(FlatBufferBuilder builder, TTimeDisplayParams timeDisplayParamsType)
	{
		builder.AddByte(1, (byte)timeDisplayParamsType, (byte)0);
	}

	public static void AddTimeDisplayParams(FlatBufferBuilder builder, int timeDisplayParamsOffset)
	{
		builder.AddOffset(2, timeDisplayParamsOffset, 0);
	}

	public static Offset<ITimeDisplayMaterialParams> EndITimeDisplayMaterialParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimeDisplayMaterialParams>(builder.EndTable());
	}

	public ITimeDisplayMaterialParamsT UnPack()
	{
		ITimeDisplayMaterialParamsT timeDisplayMaterialParamsT = new ITimeDisplayMaterialParamsT();
		UnPackTo(timeDisplayMaterialParamsT);
		return timeDisplayMaterialParamsT;
	}

	public void UnPackTo(ITimeDisplayMaterialParamsT _o)
	{
		_o.Type = Type;
		_o.TimeDisplayParams = new TTimeDisplayParamsUnion();
		_o.TimeDisplayParams.Type = TimeDisplayParamsType;
		switch (TimeDisplayParamsType)
		{
		case TTimeDisplayParams.ITimeDisplayParamsConstant:
			_o.TimeDisplayParams.Value = (this.TimeDisplayParams<ITimeDisplayParamsConstant>().HasValue ? this.TimeDisplayParams<ITimeDisplayParamsConstant>().Value.UnPack() : null);
			break;
		case TTimeDisplayParams.ITimeDisplayParamsVar:
			_o.TimeDisplayParams.Value = (this.TimeDisplayParams<ITimeDisplayParamsVar>().HasValue ? this.TimeDisplayParams<ITimeDisplayParamsVar>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ITimeDisplayMaterialParams> Pack(FlatBufferBuilder builder, ITimeDisplayMaterialParamsT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTimeDisplayParams timeDisplayParams_type = ((_o.TimeDisplayParams != null) ? _o.TimeDisplayParams.Type : TTimeDisplayParams.NONE);
		int timeDisplayParamsOffset = ((_o.TimeDisplayParams != null) ? TTimeDisplayParamsUnion.Pack(builder, _o.TimeDisplayParams) : 0);
		return CreateITimeDisplayMaterialParams(builder, _o.Type, timeDisplayParams_type, timeDisplayParamsOffset);
	}
}
