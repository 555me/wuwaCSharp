using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISingleBtnQte : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EQteType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EQteType.SingleBtn;
			}
			return (EQteType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int QteId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IQteCallback? SuccessCallback
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IQteCallback).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IQteCallback? FailureCallback
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IQteCallback).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISingleBtnQte GetRootAsISingleBtnQte(ByteBuffer _bb)
	{
		return GetRootAsISingleBtnQte(_bb, default);
	}

	public static ISingleBtnQte GetRootAsISingleBtnQte(ByteBuffer _bb, ISingleBtnQte obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISingleBtnQte __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISingleBtnQte> CreateISingleBtnQte(FlatBufferBuilder builder, EQteType Type = EQteType.SingleBtn, int QteId = 0, Offset<IQteCallback> SuccessCallbackOffset = default(Offset<IQteCallback>), Offset<IQteCallback> FailureCallbackOffset = default(Offset<IQteCallback>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFailureCallback(builder, FailureCallbackOffset);
		AddSuccessCallback(builder, SuccessCallbackOffset);
		AddQteId(builder, QteId);
		AddType(builder, Type);
		return EndISingleBtnQte(builder);
	}

	public static void StartISingleBtnQte(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EQteType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddQteId(FlatBufferBuilder builder, int qteId)
	{
		builder.AddInt(1, qteId, 0);
	}

	public static void AddSuccessCallback(FlatBufferBuilder builder, Offset<IQteCallback> successCallbackOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, successCallbackOffset.Value, 0);
	}

	public static void AddFailureCallback(FlatBufferBuilder builder, Offset<IQteCallback> failureCallbackOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, failureCallbackOffset.Value, 0);
	}

	public static Offset<ISingleBtnQte> EndISingleBtnQte(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISingleBtnQte>(builder.EndTable());
	}

	public ISingleBtnQteT UnPack()
	{
		ISingleBtnQteT singleBtnQteT = new ISingleBtnQteT();
		UnPackTo(singleBtnQteT);
		return singleBtnQteT;
	}

	public void UnPackTo(ISingleBtnQteT _o)
	{
		_o.Type = Type;
		_o.QteId = QteId;
		_o.SuccessCallback = (SuccessCallback.HasValue ? SuccessCallback.Value.UnPack() : null);
		_o.FailureCallback = (FailureCallback.HasValue ? FailureCallback.Value.UnPack() : null);
	}

	public static Offset<ISingleBtnQte> Pack(FlatBufferBuilder builder, ISingleBtnQteT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IQteCallback> successCallbackOffset = ((_o.SuccessCallback == null) ? default(Offset<IQteCallback>) : IQteCallback.Pack(builder, _o.SuccessCallback));
		Offset<IQteCallback> failureCallbackOffset = ((_o.FailureCallback == null) ? default(Offset<IQteCallback>) : IQteCallback.Pack(builder, _o.FailureCallback));
		return CreateISingleBtnQte(builder, _o.Type, _o.QteId, successCallbackOffset, failureCallbackOffset);
	}
}
