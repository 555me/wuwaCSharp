using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICheckFlowLookAtConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPlayFlow? Flow
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TCheckFlowLookAtTarget TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCheckFlowLookAtTarget.NONE;
			}
			return (TCheckFlowLookAtTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IEntityLookAtPerform? EntityLookAtPerform
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityLookAtPerform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckFlowLookAtConfig GetRootAsICheckFlowLookAtConfig(ByteBuffer _bb)
	{
		return GetRootAsICheckFlowLookAtConfig(_bb, default);
	}

	public static ICheckFlowLookAtConfig GetRootAsICheckFlowLookAtConfig(ByteBuffer _bb, ICheckFlowLookAtConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckFlowLookAtConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckFlowLookAtEntity TargetAsICheckFlowLookAtEntity()
	{
		return this.Target<ICheckFlowLookAtEntity>().Value;
	}

	public ICheckFlowLookAtPlayer TargetAsICheckFlowLookAtPlayer()
	{
		return this.Target<ICheckFlowLookAtPlayer>().Value;
	}

	public static Offset<ICheckFlowLookAtConfig> CreateICheckFlowLookAtConfig(FlatBufferBuilder builder, Offset<IPlayFlow> FlowOffset = default(Offset<IPlayFlow>), TCheckFlowLookAtTarget Target_type = TCheckFlowLookAtTarget.NONE, int TargetOffset = 0, Offset<IEntityLookAtPerform> EntityLookAtPerformOffset = default(Offset<IEntityLookAtPerform>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEntityLookAtPerform(builder, EntityLookAtPerformOffset);
		AddTarget(builder, TargetOffset);
		AddFlow(builder, FlowOffset);
		AddTargetType(builder, Target_type);
		return EndICheckFlowLookAtConfig(builder);
	}

	public static void StartICheckFlowLookAtConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IPlayFlow> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, flowOffset.Value, 0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TCheckFlowLookAtTarget targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddEntityLookAtPerform(FlatBufferBuilder builder, Offset<IEntityLookAtPerform> entityLookAtPerformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, entityLookAtPerformOffset.Value, 0);
	}

	public static Offset<ICheckFlowLookAtConfig> EndICheckFlowLookAtConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckFlowLookAtConfig>(builder.EndTable());
	}

	public ICheckFlowLookAtConfigT UnPack()
	{
		ICheckFlowLookAtConfigT checkFlowLookAtConfigT = new ICheckFlowLookAtConfigT();
		UnPackTo(checkFlowLookAtConfigT);
		return checkFlowLookAtConfigT;
	}

	public void UnPackTo(ICheckFlowLookAtConfigT _o)
	{
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
		_o.Target = new TCheckFlowLookAtTargetUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TCheckFlowLookAtTarget.ICheckFlowLookAtEntity:
			_o.Target.Value = (this.Target<ICheckFlowLookAtEntity>().HasValue ? this.Target<ICheckFlowLookAtEntity>().Value.UnPack() : null);
			break;
		case TCheckFlowLookAtTarget.ICheckFlowLookAtPlayer:
			_o.Target.Value = (this.Target<ICheckFlowLookAtPlayer>().HasValue ? this.Target<ICheckFlowLookAtPlayer>().Value.UnPack() : null);
			break;
		}
		_o.EntityLookAtPerform = (EntityLookAtPerform.HasValue ? EntityLookAtPerform.Value.UnPack() : null);
	}

	public static Offset<ICheckFlowLookAtConfig> Pack(FlatBufferBuilder builder, ICheckFlowLookAtConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayFlow> flowOffset = ((_o.Flow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.Flow));
		TCheckFlowLookAtTarget target_type = ((_o.Target != null) ? _o.Target.Type : TCheckFlowLookAtTarget.NONE);
		int targetOffset = ((_o.Target != null) ? TCheckFlowLookAtTargetUnion.Pack(builder, _o.Target) : 0);
		Offset<IEntityLookAtPerform> entityLookAtPerformOffset = ((_o.EntityLookAtPerform == null) ? default(Offset<IEntityLookAtPerform>) : IEntityLookAtPerform.Pack(builder, _o.EntityLookAtPerform));
		return CreateICheckFlowLookAtConfig(builder, flowOffset, target_type, targetOffset, entityLookAtPerformOffset);
	}
}
