using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICaptureElementalBox : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TControlElementalBoxType CtrlConfigType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TControlElementalBoxType.NONE;
			}
			return (TControlElementalBoxType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TElementalBoxTargetPosType TargetPosConfigType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TElementalBoxTargetPosType.NONE;
			}
			return (TElementalBoxTargetPosType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float MoveSpeed
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICaptureElementalBox GetRootAsICaptureElementalBox(ByteBuffer _bb)
	{
		return GetRootAsICaptureElementalBox(_bb, default);
	}

	public static ICaptureElementalBox GetRootAsICaptureElementalBox(ByteBuffer _bb, ICaptureElementalBox obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICaptureElementalBox __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CtrlConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IControlElementalBoxCapture CtrlConfigAsIControlElementalBoxCapture()
	{
		return this.CtrlConfig<IControlElementalBoxCapture>().Value;
	}

	public IControlElementalBoxReturn CtrlConfigAsIControlElementalBoxReturn()
	{
		return this.CtrlConfig<IControlElementalBoxReturn>().Value;
	}

	public TTable? TargetPosConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IElementalBoxTargetPrefabPos TargetPosConfigAsIElementalBoxTargetPrefabPos()
	{
		return this.TargetPosConfig<IElementalBoxTargetPrefabPos>().Value;
	}

	public IElementalBoxTargetRelativePos TargetPosConfigAsIElementalBoxTargetRelativePos()
	{
		return this.TargetPosConfig<IElementalBoxTargetRelativePos>().Value;
	}

	public static Offset<ICaptureElementalBox> CreateICaptureElementalBox(FlatBufferBuilder builder, TControlElementalBoxType CtrlConfig_type = TControlElementalBoxType.NONE, int CtrlConfigOffset = 0, TElementalBoxTargetPosType TargetPosConfig_type = TElementalBoxTargetPosType.NONE, int TargetPosConfigOffset = 0, float MoveSpeed = 0f)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMoveSpeed(builder, MoveSpeed);
		AddTargetPosConfig(builder, TargetPosConfigOffset);
		AddCtrlConfig(builder, CtrlConfigOffset);
		AddTargetPosConfigType(builder, TargetPosConfig_type);
		AddCtrlConfigType(builder, CtrlConfig_type);
		return EndICaptureElementalBox(builder);
	}

	public static void StartICaptureElementalBox(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddCtrlConfigType(FlatBufferBuilder builder, TControlElementalBoxType ctrlConfigType)
	{
		builder.AddByte(0, (byte)ctrlConfigType, (byte)0);
	}

	public static void AddCtrlConfig(FlatBufferBuilder builder, int ctrlConfigOffset)
	{
		builder.AddOffset(1, ctrlConfigOffset, 0);
	}

	public static void AddTargetPosConfigType(FlatBufferBuilder builder, TElementalBoxTargetPosType targetPosConfigType)
	{
		builder.AddByte(2, (byte)targetPosConfigType, (byte)0);
	}

	public static void AddTargetPosConfig(FlatBufferBuilder builder, int targetPosConfigOffset)
	{
		builder.AddOffset(3, targetPosConfigOffset, 0);
	}

	public static void AddMoveSpeed(FlatBufferBuilder builder, float moveSpeed)
	{
		builder.AddFloat(4, moveSpeed, 0.0);
	}

	public static Offset<ICaptureElementalBox> EndICaptureElementalBox(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICaptureElementalBox>(builder.EndTable());
	}

	public ICaptureElementalBoxT UnPack()
	{
		ICaptureElementalBoxT captureElementalBoxT = new ICaptureElementalBoxT();
		UnPackTo(captureElementalBoxT);
		return captureElementalBoxT;
	}

	public void UnPackTo(ICaptureElementalBoxT _o)
	{
		_o.CtrlConfig = new TControlElementalBoxTypeUnion();
		_o.CtrlConfig.Type = CtrlConfigType;
		switch (CtrlConfigType)
		{
		case TControlElementalBoxType.IControlElementalBoxCapture:
			_o.CtrlConfig.Value = (this.CtrlConfig<IControlElementalBoxCapture>().HasValue ? this.CtrlConfig<IControlElementalBoxCapture>().Value.UnPack() : null);
			break;
		case TControlElementalBoxType.IControlElementalBoxReturn:
			_o.CtrlConfig.Value = (this.CtrlConfig<IControlElementalBoxReturn>().HasValue ? this.CtrlConfig<IControlElementalBoxReturn>().Value.UnPack() : null);
			break;
		}
		_o.TargetPosConfig = new TElementalBoxTargetPosTypeUnion();
		_o.TargetPosConfig.Type = TargetPosConfigType;
		switch (TargetPosConfigType)
		{
		case TElementalBoxTargetPosType.IElementalBoxTargetPrefabPos:
			_o.TargetPosConfig.Value = (this.TargetPosConfig<IElementalBoxTargetPrefabPos>().HasValue ? this.TargetPosConfig<IElementalBoxTargetPrefabPos>().Value.UnPack() : null);
			break;
		case TElementalBoxTargetPosType.IElementalBoxTargetRelativePos:
			_o.TargetPosConfig.Value = (this.TargetPosConfig<IElementalBoxTargetRelativePos>().HasValue ? this.TargetPosConfig<IElementalBoxTargetRelativePos>().Value.UnPack() : null);
			break;
		}
		_o.MoveSpeed = MoveSpeed;
	}

	public static Offset<ICaptureElementalBox> Pack(FlatBufferBuilder builder, ICaptureElementalBoxT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TControlElementalBoxType ctrlConfig_type = ((_o.CtrlConfig != null) ? _o.CtrlConfig.Type : TControlElementalBoxType.NONE);
		int ctrlConfigOffset = ((_o.CtrlConfig != null) ? TControlElementalBoxTypeUnion.Pack(builder, _o.CtrlConfig) : 0);
		TElementalBoxTargetPosType targetPosConfig_type = ((_o.TargetPosConfig != null) ? _o.TargetPosConfig.Type : TElementalBoxTargetPosType.NONE);
		int targetPosConfigOffset = ((_o.TargetPosConfig != null) ? TElementalBoxTargetPosTypeUnion.Pack(builder, _o.TargetPosConfig) : 0);
		return CreateICaptureElementalBox(builder, ctrlConfig_type, ctrlConfigOffset, targetPosConfig_type, targetPosConfigOffset, _o.MoveSpeed);
	}
}
