using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IDarkTideSystemConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnableSystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnableSystemType.GradingSystem;
			}
			return (EEnableSystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IDarkTideBossEventModule? Module
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IDarkTideBossEventModule).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideSystemConfig GetRootAsIDarkTideSystemConfig(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideSystemConfig(_bb, default);
	}

	public static IDarkTideSystemConfig GetRootAsIDarkTideSystemConfig(ByteBuffer _bb, IDarkTideSystemConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideSystemConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideSystemConfig> CreateIDarkTideSystemConfig(FlatBufferBuilder builder, EEnableSystemType Type = EEnableSystemType.GradingSystem, Offset<IDarkTideBossEventModule> ModuleOffset = default(Offset<IDarkTideBossEventModule>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddModule(builder, ModuleOffset);
		AddType(builder, Type);
		return EndIDarkTideSystemConfig(builder);
	}

	public static void StartIDarkTideSystemConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EEnableSystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddModule(FlatBufferBuilder builder, Offset<IDarkTideBossEventModule> moduleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, moduleOffset.Value, 0);
	}

	public static Offset<IDarkTideSystemConfig> EndIDarkTideSystemConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideSystemConfig>(builder.EndTable());
	}

	public IDarkTideSystemConfigT UnPack()
	{
		IDarkTideSystemConfigT darkTideSystemConfigT = new IDarkTideSystemConfigT();
		UnPackTo(darkTideSystemConfigT);
		return darkTideSystemConfigT;
	}

	public void UnPackTo(IDarkTideSystemConfigT _o)
	{
		_o.Type = Type;
		_o.Module = (Module.HasValue ? Module.Value.UnPack() : null);
	}

	public static Offset<IDarkTideSystemConfig> Pack(FlatBufferBuilder builder, IDarkTideSystemConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDarkTideBossEventModule> moduleOffset = ((_o.Module == null) ? default(Offset<IDarkTideBossEventModule>) : IDarkTideBossEventModule.Pack(builder, _o.Module));
		return CreateIDarkTideSystemConfig(builder, _o.Type, moduleOffset);
	}
}
