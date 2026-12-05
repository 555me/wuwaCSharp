using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcSpawnComponent : IFlatbufferObject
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

	public TPasserbyNpcMove MoveConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TPasserbyNpcMove.NONE;
			}
			return (TPasserbyNpcMove)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TPasserbyNpcSpawn SpawnConfigType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TPasserbyNpcSpawn.NONE;
			}
			return (TPasserbyNpcSpawn)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPasserbyNpcTemplateSource? SourceConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcTemplateSource).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string NpcMaterialDa
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IPasserbyNpcPerformance? BornPerformance
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcPerformance).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPasserbyNpcPerformance? DestroyPerformance
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcPerformance).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPasserbyNpcDeviceGradeConfig? DeviceGradeConfig
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcDeviceGradeConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? VisibleConditions
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(26);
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

	public static IPasserbyNpcSpawnComponent GetRootAsIPasserbyNpcSpawnComponent(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcSpawnComponent(_bb, default);
	}

	public static IPasserbyNpcSpawnComponent GetRootAsIPasserbyNpcSpawnComponent(ByteBuffer _bb, IPasserbyNpcSpawnComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcSpawnComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPasserbyNpcLiftMove MoveConfigAsIPasserbyNpcLiftMove()
	{
		return this.MoveConfig<IPasserbyNpcLiftMove>().Value;
	}

	public IPasserbyNpcSplineMove MoveConfigAsIPasserbyNpcSplineMove()
	{
		return this.MoveConfig<IPasserbyNpcSplineMove>().Value;
	}

	public TTable? SpawnConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPasserbyNpcFixIntervalSpawn SpawnConfigAsIPasserbyNpcFixIntervalSpawn()
	{
		return this.SpawnConfig<IPasserbyNpcFixIntervalSpawn>().Value;
	}

	public IPasserbyNpcOnceOnConditionMetSpawn SpawnConfigAsIPasserbyNpcOnceOnConditionMetSpawn()
	{
		return this.SpawnConfig<IPasserbyNpcOnceOnConditionMetSpawn>().Value;
	}

	public Span<byte> GetNpcMaterialDaBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetNpcMaterialDaArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public static Offset<IPasserbyNpcSpawnComponent> CreateIPasserbyNpcSpawnComponent(FlatBufferBuilder builder, bool Disabled = false, TPasserbyNpcMove MoveConfig_type = TPasserbyNpcMove.NONE, int MoveConfigOffset = 0, TPasserbyNpcSpawn SpawnConfig_type = TPasserbyNpcSpawn.NONE, int SpawnConfigOffset = 0, Offset<IPasserbyNpcTemplateSource> SourceConfigOffset = default(Offset<IPasserbyNpcTemplateSource>), StringOffset NpcMaterialDaOffset = default(StringOffset), Offset<IPasserbyNpcPerformance> BornPerformanceOffset = default(Offset<IPasserbyNpcPerformance>), Offset<IPasserbyNpcPerformance> DestroyPerformanceOffset = default(Offset<IPasserbyNpcPerformance>), Offset<IPasserbyNpcDeviceGradeConfig> DeviceGradeConfigOffset = default(Offset<IPasserbyNpcDeviceGradeConfig>), Offset<IConditionGroup> VisibleConditionsOffset = default(Offset<IConditionGroup>), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(12);
		AddVisibleConditions(builder, VisibleConditionsOffset);
		AddDeviceGradeConfig(builder, DeviceGradeConfigOffset);
		AddDestroyPerformance(builder, DestroyPerformanceOffset);
		AddBornPerformance(builder, BornPerformanceOffset);
		AddNpcMaterialDa(builder, NpcMaterialDaOffset);
		AddSourceConfig(builder, SourceConfigOffset);
		AddSpawnConfig(builder, SpawnConfigOffset);
		AddMoveConfig(builder, MoveConfigOffset);
		AddNullMask(builder, NullMask);
		AddSpawnConfigType(builder, SpawnConfig_type);
		AddMoveConfigType(builder, MoveConfig_type);
		AddDisabled(builder, Disabled);
		return EndIPasserbyNpcSpawnComponent(builder);
	}

	public static void StartIPasserbyNpcSpawnComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(12);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddMoveConfigType(FlatBufferBuilder builder, TPasserbyNpcMove moveConfigType)
	{
		builder.AddByte(1, (byte)moveConfigType, (byte)0);
	}

	public static void AddMoveConfig(FlatBufferBuilder builder, int moveConfigOffset)
	{
		builder.AddOffset(2, moveConfigOffset, 0);
	}

	public static void AddSpawnConfigType(FlatBufferBuilder builder, TPasserbyNpcSpawn spawnConfigType)
	{
		builder.AddByte(3, (byte)spawnConfigType, (byte)0);
	}

	public static void AddSpawnConfig(FlatBufferBuilder builder, int spawnConfigOffset)
	{
		builder.AddOffset(4, spawnConfigOffset, 0);
	}

	public static void AddSourceConfig(FlatBufferBuilder builder, Offset<IPasserbyNpcTemplateSource> sourceConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, sourceConfigOffset.Value, 0);
	}

	public static void AddNpcMaterialDa(FlatBufferBuilder builder, StringOffset npcMaterialDaOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, npcMaterialDaOffset.Value, 0);
	}

	public static void AddBornPerformance(FlatBufferBuilder builder, Offset<IPasserbyNpcPerformance> bornPerformanceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, bornPerformanceOffset.Value, 0);
	}

	public static void AddDestroyPerformance(FlatBufferBuilder builder, Offset<IPasserbyNpcPerformance> destroyPerformanceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, destroyPerformanceOffset.Value, 0);
	}

	public static void AddDeviceGradeConfig(FlatBufferBuilder builder, Offset<IPasserbyNpcDeviceGradeConfig> deviceGradeConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, deviceGradeConfigOffset.Value, 0);
	}

	public static void AddVisibleConditions(FlatBufferBuilder builder, Offset<IConditionGroup> visibleConditionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, visibleConditionsOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(11, nullMask, (byte)0);
	}

	public static Offset<IPasserbyNpcSpawnComponent> EndIPasserbyNpcSpawnComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcSpawnComponent>(builder.EndTable());
	}

	public IPasserbyNpcSpawnComponentT UnPack()
	{
		IPasserbyNpcSpawnComponentT passerbyNpcSpawnComponentT = new IPasserbyNpcSpawnComponentT();
		UnPackTo(passerbyNpcSpawnComponentT);
		return passerbyNpcSpawnComponentT;
	}

	public void UnPackTo(IPasserbyNpcSpawnComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.MoveConfig = new TPasserbyNpcMoveUnion();
		_o.MoveConfig.Type = MoveConfigType;
		switch (MoveConfigType)
		{
		case TPasserbyNpcMove.IPasserbyNpcLiftMove:
			_o.MoveConfig.Value = (this.MoveConfig<IPasserbyNpcLiftMove>().HasValue ? this.MoveConfig<IPasserbyNpcLiftMove>().Value.UnPack() : null);
			break;
		case TPasserbyNpcMove.IPasserbyNpcSplineMove:
			_o.MoveConfig.Value = (this.MoveConfig<IPasserbyNpcSplineMove>().HasValue ? this.MoveConfig<IPasserbyNpcSplineMove>().Value.UnPack() : null);
			break;
		}
		_o.SpawnConfig = new TPasserbyNpcSpawnUnion();
		_o.SpawnConfig.Type = SpawnConfigType;
		switch (SpawnConfigType)
		{
		case TPasserbyNpcSpawn.IPasserbyNpcFixIntervalSpawn:
			_o.SpawnConfig.Value = (this.SpawnConfig<IPasserbyNpcFixIntervalSpawn>().HasValue ? this.SpawnConfig<IPasserbyNpcFixIntervalSpawn>().Value.UnPack() : null);
			break;
		case TPasserbyNpcSpawn.IPasserbyNpcOnceOnConditionMetSpawn:
			_o.SpawnConfig.Value = (this.SpawnConfig<IPasserbyNpcOnceOnConditionMetSpawn>().HasValue ? this.SpawnConfig<IPasserbyNpcOnceOnConditionMetSpawn>().Value.UnPack() : null);
			break;
		}
		_o.SourceConfig = (SourceConfig.HasValue ? SourceConfig.Value.UnPack() : null);
		_o.NpcMaterialDa = NpcMaterialDa;
		_o.BornPerformance = (BornPerformance.HasValue ? BornPerformance.Value.UnPack() : null);
		_o.DestroyPerformance = (DestroyPerformance.HasValue ? DestroyPerformance.Value.UnPack() : null);
		_o.DeviceGradeConfig = (DeviceGradeConfig.HasValue ? DeviceGradeConfig.Value.UnPack() : null);
		_o.VisibleConditions = (VisibleConditions.HasValue ? VisibleConditions.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IPasserbyNpcSpawnComponent> Pack(FlatBufferBuilder builder, IPasserbyNpcSpawnComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TPasserbyNpcMove moveConfig_type = ((_o.MoveConfig != null) ? _o.MoveConfig.Type : TPasserbyNpcMove.NONE);
		int moveConfigOffset = ((_o.MoveConfig != null) ? TPasserbyNpcMoveUnion.Pack(builder, _o.MoveConfig) : 0);
		TPasserbyNpcSpawn spawnConfig_type = ((_o.SpawnConfig != null) ? _o.SpawnConfig.Type : TPasserbyNpcSpawn.NONE);
		int spawnConfigOffset = ((_o.SpawnConfig != null) ? TPasserbyNpcSpawnUnion.Pack(builder, _o.SpawnConfig) : 0);
		Offset<IPasserbyNpcTemplateSource> sourceConfigOffset = ((_o.SourceConfig == null) ? default(Offset<IPasserbyNpcTemplateSource>) : IPasserbyNpcTemplateSource.Pack(builder, _o.SourceConfig));
		StringOffset npcMaterialDaOffset = ((_o.NpcMaterialDa == null) ? default(StringOffset) : builder.CreateString(_o.NpcMaterialDa));
		Offset<IPasserbyNpcPerformance> bornPerformanceOffset = ((_o.BornPerformance == null) ? default(Offset<IPasserbyNpcPerformance>) : IPasserbyNpcPerformance.Pack(builder, _o.BornPerformance));
		Offset<IPasserbyNpcPerformance> destroyPerformanceOffset = ((_o.DestroyPerformance == null) ? default(Offset<IPasserbyNpcPerformance>) : IPasserbyNpcPerformance.Pack(builder, _o.DestroyPerformance));
		Offset<IPasserbyNpcDeviceGradeConfig> deviceGradeConfigOffset = ((_o.DeviceGradeConfig == null) ? default(Offset<IPasserbyNpcDeviceGradeConfig>) : IPasserbyNpcDeviceGradeConfig.Pack(builder, _o.DeviceGradeConfig));
		Offset<IConditionGroup> visibleConditionsOffset = ((_o.VisibleConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.VisibleConditions));
		return CreateIPasserbyNpcSpawnComponent(builder, _o.Disabled, moveConfig_type, moveConfigOffset, spawnConfig_type, spawnConfigOffset, sourceConfigOffset, npcMaterialDaOffset, bornPerformanceOffset, destroyPerformanceOffset, deviceGradeConfigOffset, visibleConditionsOffset, _o.NullMask);
	}
}
