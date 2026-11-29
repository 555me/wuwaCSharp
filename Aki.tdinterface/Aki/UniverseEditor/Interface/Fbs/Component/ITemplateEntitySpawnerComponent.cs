using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITemplateEntitySpawnerComponent : IFlatbufferObject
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

	public IConditionGroup? SpawnConditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? ClearConditions
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ITemplateMatrix? SpawnConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ITemplateMatrix).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ITemplateEntitySpawnerComponent GetRootAsITemplateEntitySpawnerComponent(ByteBuffer _bb)
	{
		return GetRootAsITemplateEntitySpawnerComponent(_bb, default);
	}

	public static ITemplateEntitySpawnerComponent GetRootAsITemplateEntitySpawnerComponent(ByteBuffer _bb, ITemplateEntitySpawnerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITemplateEntitySpawnerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITemplateEntitySpawnerComponent> CreateITemplateEntitySpawnerComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IConditionGroup> SpawnConditionsOffset = default(Offset<IConditionGroup>), Offset<IConditionGroup> ClearConditionsOffset = default(Offset<IConditionGroup>), Offset<ITemplateMatrix> SpawnConfigOffset = default(Offset<ITemplateMatrix>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddSpawnConfig(builder, SpawnConfigOffset);
		AddClearConditions(builder, ClearConditionsOffset);
		AddSpawnConditions(builder, SpawnConditionsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndITemplateEntitySpawnerComponent(builder);
	}

	public static void StartITemplateEntitySpawnerComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddSpawnConditions(FlatBufferBuilder builder, Offset<IConditionGroup> spawnConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, spawnConditionsOffset.Value, 0);
	}

	public static void AddClearConditions(FlatBufferBuilder builder, Offset<IConditionGroup> clearConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, clearConditionsOffset.Value, 0);
	}

	public static void AddSpawnConfig(FlatBufferBuilder builder, Offset<ITemplateMatrix> spawnConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, spawnConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ITemplateEntitySpawnerComponent> EndITemplateEntitySpawnerComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITemplateEntitySpawnerComponent>(builder.EndTable());
	}

	public ITemplateEntitySpawnerComponentT UnPack()
	{
		ITemplateEntitySpawnerComponentT templateEntitySpawnerComponentT = new ITemplateEntitySpawnerComponentT();
		UnPackTo(templateEntitySpawnerComponentT);
		return templateEntitySpawnerComponentT;
	}

	public void UnPackTo(ITemplateEntitySpawnerComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.SpawnConditions = (SpawnConditions.HasValue ? SpawnConditions.Value.UnPack() : null);
		_o.ClearConditions = (ClearConditions.HasValue ? ClearConditions.Value.UnPack() : null);
		_o.SpawnConfig = (SpawnConfig.HasValue ? SpawnConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<ITemplateEntitySpawnerComponent> Pack(FlatBufferBuilder builder, ITemplateEntitySpawnerComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> spawnConditionsOffset = ((_o.SpawnConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.SpawnConditions));
		Offset<IConditionGroup> clearConditionsOffset = ((_o.ClearConditions == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.ClearConditions));
		Offset<ITemplateMatrix> spawnConfigOffset = ((_o.SpawnConfig == null) ? default(Offset<ITemplateMatrix>) : ITemplateMatrix.Pack(builder, _o.SpawnConfig));
		return CreateITemplateEntitySpawnerComponent(builder, _o.Disabled, spawnConditionsOffset, clearConditionsOffset, spawnConfigOffset, _o.NullMask);
	}
}
