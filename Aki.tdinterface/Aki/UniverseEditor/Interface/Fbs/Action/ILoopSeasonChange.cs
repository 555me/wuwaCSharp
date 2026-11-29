using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILoopSeasonChange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EClientSetSeasonStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EClientSetSeasonStateType.SwitchSeason;
			}
			return (EClientSetSeasonStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool EnableLoop
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ISeasonLoopConfig? SpringConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ISeasonLoopConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISeasonLoopConfig? SummerConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ISeasonLoopConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISeasonLoopConfig? AutumnConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ISeasonLoopConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISeasonLoopConfig? WinterConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ISeasonLoopConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILoopSeasonChange GetRootAsILoopSeasonChange(ByteBuffer _bb)
	{
		return GetRootAsILoopSeasonChange(_bb, default);
	}

	public static ILoopSeasonChange GetRootAsILoopSeasonChange(ByteBuffer _bb, ILoopSeasonChange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILoopSeasonChange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILoopSeasonChange> CreateILoopSeasonChange(FlatBufferBuilder builder, EClientSetSeasonStateType Type = EClientSetSeasonStateType.SwitchSeason, bool EnableLoop = false, Offset<ISeasonLoopConfig> SpringConfigOffset = default(Offset<ISeasonLoopConfig>), Offset<ISeasonLoopConfig> SummerConfigOffset = default(Offset<ISeasonLoopConfig>), Offset<ISeasonLoopConfig> AutumnConfigOffset = default(Offset<ISeasonLoopConfig>), Offset<ISeasonLoopConfig> WinterConfigOffset = default(Offset<ISeasonLoopConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddWinterConfig(builder, WinterConfigOffset);
		AddAutumnConfig(builder, AutumnConfigOffset);
		AddSummerConfig(builder, SummerConfigOffset);
		AddSpringConfig(builder, SpringConfigOffset);
		AddEnableLoop(builder, EnableLoop);
		AddType(builder, Type);
		return EndILoopSeasonChange(builder);
	}

	public static void StartILoopSeasonChange(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EClientSetSeasonStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEnableLoop(FlatBufferBuilder builder, bool enableLoop)
	{
		builder.AddBool(1, enableLoop, false);
	}

	public static void AddSpringConfig(FlatBufferBuilder builder, Offset<ISeasonLoopConfig> springConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, springConfigOffset.Value, 0);
	}

	public static void AddSummerConfig(FlatBufferBuilder builder, Offset<ISeasonLoopConfig> summerConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, summerConfigOffset.Value, 0);
	}

	public static void AddAutumnConfig(FlatBufferBuilder builder, Offset<ISeasonLoopConfig> autumnConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, autumnConfigOffset.Value, 0);
	}

	public static void AddWinterConfig(FlatBufferBuilder builder, Offset<ISeasonLoopConfig> winterConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, winterConfigOffset.Value, 0);
	}

	public static Offset<ILoopSeasonChange> EndILoopSeasonChange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILoopSeasonChange>(builder.EndTable());
	}

	public ILoopSeasonChangeT UnPack()
	{
		ILoopSeasonChangeT loopSeasonChangeT = new ILoopSeasonChangeT();
		UnPackTo(loopSeasonChangeT);
		return loopSeasonChangeT;
	}

	public void UnPackTo(ILoopSeasonChangeT _o)
	{
		_o.Type = Type;
		_o.EnableLoop = EnableLoop;
		_o.SpringConfig = (SpringConfig.HasValue ? SpringConfig.Value.UnPack() : null);
		_o.SummerConfig = (SummerConfig.HasValue ? SummerConfig.Value.UnPack() : null);
		_o.AutumnConfig = (AutumnConfig.HasValue ? AutumnConfig.Value.UnPack() : null);
		_o.WinterConfig = (WinterConfig.HasValue ? WinterConfig.Value.UnPack() : null);
	}

	public static Offset<ILoopSeasonChange> Pack(FlatBufferBuilder builder, ILoopSeasonChangeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISeasonLoopConfig> springConfigOffset = ((_o.SpringConfig == null) ? default(Offset<ISeasonLoopConfig>) : ISeasonLoopConfig.Pack(builder, _o.SpringConfig));
		Offset<ISeasonLoopConfig> summerConfigOffset = ((_o.SummerConfig == null) ? default(Offset<ISeasonLoopConfig>) : ISeasonLoopConfig.Pack(builder, _o.SummerConfig));
		Offset<ISeasonLoopConfig> autumnConfigOffset = ((_o.AutumnConfig == null) ? default(Offset<ISeasonLoopConfig>) : ISeasonLoopConfig.Pack(builder, _o.AutumnConfig));
		Offset<ISeasonLoopConfig> winterConfigOffset = ((_o.WinterConfig == null) ? default(Offset<ISeasonLoopConfig>) : ISeasonLoopConfig.Pack(builder, _o.WinterConfig));
		return CreateILoopSeasonChange(builder, _o.Type, _o.EnableLoop, springConfigOffset, summerConfigOffset, autumnConfigOffset, winterConfigOffset);
	}
}
