using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISystemModuleDataSyncComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ISystemModuleDataSyncMotorRacing? SystemModuleData
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISystemModuleDataSyncMotorRacing).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISystemModuleDataSyncComponent GetRootAsISystemModuleDataSyncComponent(ByteBuffer _bb)
	{
		return GetRootAsISystemModuleDataSyncComponent(_bb, default);
	}

	public static ISystemModuleDataSyncComponent GetRootAsISystemModuleDataSyncComponent(ByteBuffer _bb, ISystemModuleDataSyncComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISystemModuleDataSyncComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISystemModuleDataSyncComponent> CreateISystemModuleDataSyncComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<ISystemModuleDataSyncMotorRacing> SystemModuleDataOffset = default(Offset<ISystemModuleDataSyncMotorRacing>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSystemModuleData(builder, SystemModuleDataOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndISystemModuleDataSyncComponent(builder);
	}

	public static void StartISystemModuleDataSyncComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddSystemModuleData(FlatBufferBuilder builder, Offset<ISystemModuleDataSyncMotorRacing> systemModuleDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, systemModuleDataOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISystemModuleDataSyncComponent> EndISystemModuleDataSyncComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISystemModuleDataSyncComponent>(builder.EndTable());
	}

	public ISystemModuleDataSyncComponentT UnPack()
	{
		ISystemModuleDataSyncComponentT systemModuleDataSyncComponentT = new ISystemModuleDataSyncComponentT();
		UnPackTo(systemModuleDataSyncComponentT);
		return systemModuleDataSyncComponentT;
	}

	public void UnPackTo(ISystemModuleDataSyncComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.SystemModuleData = (SystemModuleData.HasValue ? SystemModuleData.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ISystemModuleDataSyncComponent> Pack(FlatBufferBuilder builder, ISystemModuleDataSyncComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISystemModuleDataSyncMotorRacing> systemModuleDataOffset = ((_o.SystemModuleData == null) ? default(Offset<ISystemModuleDataSyncMotorRacing>) : ISystemModuleDataSyncMotorRacing.Pack(builder, _o.SystemModuleData));
		return CreateISystemModuleDataSyncComponent(builder, _o.Disabled, systemModuleDataOffset, _o.NullMask);
	}
}
