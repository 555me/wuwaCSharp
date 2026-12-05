using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPathDrivenActorSpawnerComponent : IFlatbufferObject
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

	public IIntervalSplineSpawn? SpawnRule
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IIntervalSplineSpawn).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TTargetEntity TargetType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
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

	public static IPathDrivenActorSpawnerComponent GetRootAsIPathDrivenActorSpawnerComponent(ByteBuffer _bb)
	{
		return GetRootAsIPathDrivenActorSpawnerComponent(_bb, default);
	}

	public static IPathDrivenActorSpawnerComponent GetRootAsIPathDrivenActorSpawnerComponent(ByteBuffer _bb, IPathDrivenActorSpawnerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPathDrivenActorSpawnerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity TargetAsIPlayerEntity()
	{
		return this.Target<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetAsISelfEntity()
	{
		return this.Target<ISelfEntity>().Value;
	}

	public ITargetEntity TargetAsITargetEntity()
	{
		return this.Target<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetAsITriggeredEntity()
	{
		return this.Target<ITriggeredEntity>().Value;
	}

	public IVehicleEntity TargetAsIVehicleEntity()
	{
		return this.Target<IVehicleEntity>().Value;
	}

	public static Offset<IPathDrivenActorSpawnerComponent> CreateIPathDrivenActorSpawnerComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IIntervalSplineSpawn> SpawnRuleOffset = default(Offset<IIntervalSplineSpawn>), TTargetEntity Target_type = TTargetEntity.NONE, int TargetOffset = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTarget(builder, TargetOffset);
		AddSpawnRule(builder, SpawnRuleOffset);
		AddNullMask(builder, NullMask);
		AddTargetType(builder, Target_type);
		AddDisabled(builder, Disabled);
		return EndIPathDrivenActorSpawnerComponent(builder);
	}

	public static void StartIPathDrivenActorSpawnerComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddSpawnRule(FlatBufferBuilder builder, Offset<IIntervalSplineSpawn> spawnRuleOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, spawnRuleOffset.Value, 0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TTargetEntity targetType)
	{
		builder.AddByte(2, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(3, targetOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPathDrivenActorSpawnerComponent> EndIPathDrivenActorSpawnerComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPathDrivenActorSpawnerComponent>(builder.EndTable());
	}

	public IPathDrivenActorSpawnerComponentT UnPack()
	{
		IPathDrivenActorSpawnerComponentT pathDrivenActorSpawnerComponentT = new IPathDrivenActorSpawnerComponentT();
		UnPackTo(pathDrivenActorSpawnerComponentT);
		return pathDrivenActorSpawnerComponentT;
	}

	public void UnPackTo(IPathDrivenActorSpawnerComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.SpawnRule = (SpawnRule.HasValue ? SpawnRule.Value.UnPack() : null);
		_o.Target = new TTargetEntityUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.Target.Value = (this.Target<IPlayerEntity>().HasValue ? this.Target<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.Target.Value = (this.Target<ISelfEntity>().HasValue ? this.Target<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.Target.Value = (this.Target<ITargetEntity>().HasValue ? this.Target<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.Target.Value = (this.Target<ITriggeredEntity>().HasValue ? this.Target<ITriggeredEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.IVehicleEntity:
			_o.Target.Value = (this.Target<IVehicleEntity>().HasValue ? this.Target<IVehicleEntity>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPathDrivenActorSpawnerComponent> Pack(FlatBufferBuilder builder, IPathDrivenActorSpawnerComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IIntervalSplineSpawn> spawnRuleOffset = ((_o.SpawnRule == null) ? default(Offset<IIntervalSplineSpawn>) : IIntervalSplineSpawn.Pack(builder, _o.SpawnRule));
		TTargetEntity target_type = ((_o.Target != null) ? _o.Target.Type : TTargetEntity.NONE);
		int targetOffset = ((_o.Target != null) ? TTargetEntityUnion.Pack(builder, _o.Target) : 0);
		return CreateIPathDrivenActorSpawnerComponent(builder, _o.Disabled, spawnRuleOffset, target_type, targetOffset, _o.NullMask);
	}
}
