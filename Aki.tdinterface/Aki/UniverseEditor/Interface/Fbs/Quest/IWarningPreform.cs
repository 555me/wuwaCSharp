using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IWarningPreform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TWarningPreformConfig TypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TWarningPreformConfig.NONE;
			}
			return (TWarningPreformConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWarningPreform GetRootAsIWarningPreform(ByteBuffer _bb)
	{
		return GetRootAsIWarningPreform(_bb, default);
	}

	public static IWarningPreform GetRootAsIWarningPreform(ByteBuffer _bb, IWarningPreform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWarningPreform __assign(int _i, ByteBuffer _bb)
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

	public IWarningPreformActivateStateRecordEntity TypeAsIWarningPreformActivateStateRecordEntity()
	{
		return this.Type<IWarningPreformActivateStateRecordEntity>().Value;
	}

	public IWarningPreformFadeInScreen TypeAsIWarningPreformFadeInScreen()
	{
		return this.Type<IWarningPreformFadeInScreen>().Value;
	}

	public static Offset<IWarningPreform> CreateIWarningPreform(FlatBufferBuilder builder, TWarningPreformConfig Type_type = TWarningPreformConfig.NONE, int TypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddType(builder, TypeOffset);
		AddTypeType(builder, Type_type);
		return EndIWarningPreform(builder);
	}

	public static void StartIWarningPreform(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTypeType(FlatBufferBuilder builder, TWarningPreformConfig typeType)
	{
		builder.AddByte(0, (byte)typeType, (byte)0);
	}

	public static void AddType(FlatBufferBuilder builder, int typeOffset)
	{
		builder.AddOffset(1, typeOffset, 0);
	}

	public static Offset<IWarningPreform> EndIWarningPreform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWarningPreform>(builder.EndTable());
	}

	public IWarningPreformT UnPack()
	{
		IWarningPreformT warningPreformT = new IWarningPreformT();
		UnPackTo(warningPreformT);
		return warningPreformT;
	}

	public void UnPackTo(IWarningPreformT _o)
	{
		_o.Type = new TWarningPreformConfigUnion();
		_o.Type.Type = TypeType;
		switch (TypeType)
		{
		case TWarningPreformConfig.IWarningPreformActivateStateRecordEntity:
			_o.Type.Value = (this.Type<IWarningPreformActivateStateRecordEntity>().HasValue ? this.Type<IWarningPreformActivateStateRecordEntity>().Value.UnPack() : null);
			break;
		case TWarningPreformConfig.IWarningPreformFadeInScreen:
			_o.Type.Value = (this.Type<IWarningPreformFadeInScreen>().HasValue ? this.Type<IWarningPreformFadeInScreen>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IWarningPreform> Pack(FlatBufferBuilder builder, IWarningPreformT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TWarningPreformConfig type_type = ((_o.Type != null) ? _o.Type.Type : TWarningPreformConfig.NONE);
		int typeOffset = ((_o.Type != null) ? TWarningPreformConfigUnion.Pack(builder, _o.Type) : 0);
		return CreateIWarningPreform(builder, type_type, typeOffset);
	}
}
