using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISystemModuleDataSyncData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESyncDataSystemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESyncDataSystemType.MotorRacing;
			}
			return (ESyncDataSystemType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISystemModuleDataSyncData GetRootAsISystemModuleDataSyncData(ByteBuffer _bb)
	{
		return GetRootAsISystemModuleDataSyncData(_bb, default);
	}

	public static ISystemModuleDataSyncData GetRootAsISystemModuleDataSyncData(ByteBuffer _bb, ISystemModuleDataSyncData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISystemModuleDataSyncData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISystemModuleDataSyncData> CreateISystemModuleDataSyncData(FlatBufferBuilder builder, ESyncDataSystemType Type = ESyncDataSystemType.MotorRacing)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISystemModuleDataSyncData(builder);
	}

	public static void StartISystemModuleDataSyncData(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ESyncDataSystemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISystemModuleDataSyncData> EndISystemModuleDataSyncData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISystemModuleDataSyncData>(builder.EndTable());
	}

	public ISystemModuleDataSyncDataT UnPack()
	{
		ISystemModuleDataSyncDataT systemModuleDataSyncDataT = new ISystemModuleDataSyncDataT();
		UnPackTo(systemModuleDataSyncDataT);
		return systemModuleDataSyncDataT;
	}

	public void UnPackTo(ISystemModuleDataSyncDataT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISystemModuleDataSyncData> Pack(FlatBufferBuilder builder, ISystemModuleDataSyncDataT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISystemModuleDataSyncData(builder, _o.Type);
	}
}
