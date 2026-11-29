using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetTargetElementalAbility : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TTargetEntity TargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EElementalType ElementalType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EElementalType.Fire;
			}
			return (EElementalType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EElementalOpType OpType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EElementalOpType.Grant;
			}
			return (EElementalOpType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Priority
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetTargetElementalAbility GetRootAsISetTargetElementalAbility(ByteBuffer _bb)
	{
		return GetRootAsISetTargetElementalAbility(_bb, default);
	}

	public static ISetTargetElementalAbility GetRootAsISetTargetElementalAbility(ByteBuffer _bb, ISetTargetElementalAbility obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetTargetElementalAbility __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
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

	public static Offset<ISetTargetElementalAbility> CreateISetTargetElementalAbility(FlatBufferBuilder builder, TTargetEntity Target_type = TTargetEntity.NONE, int TargetOffset = 0, EElementalType ElementalType = EElementalType.Fire, EElementalOpType OpType = EElementalOpType.Grant, int Priority = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPriority(builder, Priority);
		AddTarget(builder, TargetOffset);
		AddOpType(builder, OpType);
		AddElementalType(builder, ElementalType);
		AddTargetType(builder, Target_type);
		return EndISetTargetElementalAbility(builder);
	}

	public static void StartISetTargetElementalAbility(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TTargetEntity targetType)
	{
		builder.AddByte(0, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(1, targetOffset, 0);
	}

	public static void AddElementalType(FlatBufferBuilder builder, EElementalType elementalType)
	{
		builder.AddByte(2, (byte)elementalType, (byte)0);
	}

	public static void AddOpType(FlatBufferBuilder builder, EElementalOpType opType)
	{
		builder.AddByte(3, (byte)opType, (byte)0);
	}

	public static void AddPriority(FlatBufferBuilder builder, int priority)
	{
		builder.AddInt(4, priority, 0);
	}

	public static Offset<ISetTargetElementalAbility> EndISetTargetElementalAbility(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetTargetElementalAbility>(builder.EndTable());
	}

	public ISetTargetElementalAbilityT UnPack()
	{
		ISetTargetElementalAbilityT setTargetElementalAbilityT = new ISetTargetElementalAbilityT();
		UnPackTo(setTargetElementalAbilityT);
		return setTargetElementalAbilityT;
	}

	public void UnPackTo(ISetTargetElementalAbilityT _o)
	{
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
		_o.ElementalType = ElementalType;
		_o.OpType = OpType;
		_o.Priority = Priority;
	}

	public static Offset<ISetTargetElementalAbility> Pack(FlatBufferBuilder builder, ISetTargetElementalAbilityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity target_type = ((_o.Target != null) ? _o.Target.Type : TTargetEntity.NONE);
		int targetOffset = ((_o.Target != null) ? TTargetEntityUnion.Pack(builder, _o.Target) : 0);
		return CreateISetTargetElementalAbility(builder, target_type, targetOffset, _o.ElementalType, _o.OpType, _o.Priority);
	}
}
