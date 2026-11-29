using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcDeviceGradeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPasserbyNpcSpawnCountOverride? SpawnCountOverride
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcSpawnCountOverride).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcDeviceGradeConfig GetRootAsIPasserbyNpcDeviceGradeConfig(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcDeviceGradeConfig(_bb, default);
	}

	public static IPasserbyNpcDeviceGradeConfig GetRootAsIPasserbyNpcDeviceGradeConfig(ByteBuffer _bb, IPasserbyNpcDeviceGradeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcDeviceGradeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcDeviceGradeConfig> CreateIPasserbyNpcDeviceGradeConfig(FlatBufferBuilder builder, Offset<IPasserbyNpcSpawnCountOverride> SpawnCountOverrideOffset = default(Offset<IPasserbyNpcSpawnCountOverride>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddSpawnCountOverride(builder, SpawnCountOverrideOffset);
		return EndIPasserbyNpcDeviceGradeConfig(builder);
	}

	public static void StartIPasserbyNpcDeviceGradeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddSpawnCountOverride(FlatBufferBuilder builder, Offset<IPasserbyNpcSpawnCountOverride> spawnCountOverrideOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, spawnCountOverrideOffset.Value, 0);
	}

	public static Offset<IPasserbyNpcDeviceGradeConfig> EndIPasserbyNpcDeviceGradeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcDeviceGradeConfig>(builder.EndTable());
	}

	public IPasserbyNpcDeviceGradeConfigT UnPack()
	{
		IPasserbyNpcDeviceGradeConfigT passerbyNpcDeviceGradeConfigT = new IPasserbyNpcDeviceGradeConfigT();
		UnPackTo(passerbyNpcDeviceGradeConfigT);
		return passerbyNpcDeviceGradeConfigT;
	}

	public void UnPackTo(IPasserbyNpcDeviceGradeConfigT _o)
	{
		_o.SpawnCountOverride = (SpawnCountOverride.HasValue ? SpawnCountOverride.Value.UnPack() : null);
	}

	public static Offset<IPasserbyNpcDeviceGradeConfig> Pack(FlatBufferBuilder builder, IPasserbyNpcDeviceGradeConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPasserbyNpcSpawnCountOverride> spawnCountOverrideOffset = ((_o.SpawnCountOverride == null) ? default(Offset<IPasserbyNpcSpawnCountOverride>) : IPasserbyNpcSpawnCountOverride.Pack(builder, _o.SpawnCountOverride));
		return CreateIPasserbyNpcDeviceGradeConfig(builder, spawnCountOverrideOffset);
	}
}
