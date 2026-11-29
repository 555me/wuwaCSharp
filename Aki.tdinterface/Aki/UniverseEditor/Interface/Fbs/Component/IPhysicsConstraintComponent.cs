using System;
using Aki.UniverseEditor.Interface.Fbs.Physics;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPhysicsConstraintComponent : IFlatbufferObject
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

	public string EffectPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TPhysicsAttachTarget AttachTargetType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TPhysicsAttachTarget.NONE;
			}
			return (TPhysicsAttachTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPhysicsAngularLimit? AngularLimit
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IPhysicsAngularLimit).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float DampingCoefficient
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IPhysicsConstraintComponent GetRootAsIPhysicsConstraintComponent(ByteBuffer _bb)
	{
		return GetRootAsIPhysicsConstraintComponent(_bb, default);
	}

	public static IPhysicsConstraintComponent GetRootAsIPhysicsConstraintComponent(ByteBuffer _bb, IPhysicsConstraintComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhysicsConstraintComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEffectPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? AttachTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorAttachTarget AttachTargetAsIActorAttachTarget()
	{
		return this.AttachTarget<IActorAttachTarget>().Value;
	}

	public IEntityAttachTarget AttachTargetAsIEntityAttachTarget()
	{
		return this.AttachTarget<IEntityAttachTarget>().Value;
	}

	public IPointAttachTarget AttachTargetAsIPointAttachTarget()
	{
		return this.AttachTarget<IPointAttachTarget>().Value;
	}

	public IDynamicAttachTarget AttachTargetAsIDynamicAttachTarget()
	{
		return this.AttachTarget<IDynamicAttachTarget>().Value;
	}

	public IPlayerAttachTarget AttachTargetAsIPlayerAttachTarget()
	{
		return this.AttachTarget<IPlayerAttachTarget>().Value;
	}

	public static Offset<IPhysicsConstraintComponent> CreateIPhysicsConstraintComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset EffectPathOffset = default(StringOffset), TPhysicsAttachTarget AttachTarget_type = TPhysicsAttachTarget.NONE, int AttachTargetOffset = 0, Offset<IPhysicsAngularLimit> AngularLimitOffset = default(Offset<IPhysicsAngularLimit>), float DampingCoefficient = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddDampingCoefficient(builder, DampingCoefficient);
		AddAngularLimit(builder, AngularLimitOffset);
		AddAttachTarget(builder, AttachTargetOffset);
		AddEffectPath(builder, EffectPathOffset);
		AddNullMask(builder, NullMask);
		AddAttachTargetType(builder, AttachTarget_type);
		AddDisabled(builder, Disabled);
		return EndIPhysicsConstraintComponent(builder);
	}

	public static void StartIPhysicsConstraintComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddEffectPath(FlatBufferBuilder builder, StringOffset effectPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectPathOffset.Value, 0);
	}

	public static void AddAttachTargetType(FlatBufferBuilder builder, TPhysicsAttachTarget attachTargetType)
	{
		builder.AddByte(2, (byte)attachTargetType, (byte)0);
	}

	public static void AddAttachTarget(FlatBufferBuilder builder, int attachTargetOffset)
	{
		builder.AddOffset(3, attachTargetOffset, 0);
	}

	public static void AddAngularLimit(FlatBufferBuilder builder, Offset<IPhysicsAngularLimit> angularLimitOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, angularLimitOffset.Value, 0);
	}

	public static void AddDampingCoefficient(FlatBufferBuilder builder, float dampingCoefficient)
	{
		builder.AddFloat(5, dampingCoefficient, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IPhysicsConstraintComponent> EndIPhysicsConstraintComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhysicsConstraintComponent>(builder.EndTable());
	}

	public IPhysicsConstraintComponentT UnPack()
	{
		IPhysicsConstraintComponentT physicsConstraintComponentT = new IPhysicsConstraintComponentT();
		UnPackTo(physicsConstraintComponentT);
		return physicsConstraintComponentT;
	}

	public void UnPackTo(IPhysicsConstraintComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.EffectPath = EffectPath;
		_o.AttachTarget = new TPhysicsAttachTargetUnion();
		_o.AttachTarget.Type = AttachTargetType;
		switch (AttachTargetType)
		{
		case TPhysicsAttachTarget.IActorAttachTarget:
			_o.AttachTarget.Value = (this.AttachTarget<IActorAttachTarget>().HasValue ? this.AttachTarget<IActorAttachTarget>().Value.UnPack() : null);
			break;
		case TPhysicsAttachTarget.IEntityAttachTarget:
			_o.AttachTarget.Value = (this.AttachTarget<IEntityAttachTarget>().HasValue ? this.AttachTarget<IEntityAttachTarget>().Value.UnPack() : null);
			break;
		case TPhysicsAttachTarget.IPointAttachTarget:
			_o.AttachTarget.Value = (this.AttachTarget<IPointAttachTarget>().HasValue ? this.AttachTarget<IPointAttachTarget>().Value.UnPack() : null);
			break;
		case TPhysicsAttachTarget.IDynamicAttachTarget:
			_o.AttachTarget.Value = (this.AttachTarget<IDynamicAttachTarget>().HasValue ? this.AttachTarget<IDynamicAttachTarget>().Value.UnPack() : null);
			break;
		case TPhysicsAttachTarget.IPlayerAttachTarget:
			_o.AttachTarget.Value = (this.AttachTarget<IPlayerAttachTarget>().HasValue ? this.AttachTarget<IPlayerAttachTarget>().Value.UnPack() : null);
			break;
		}
		_o.AngularLimit = (AngularLimit.HasValue ? AngularLimit.Value.UnPack() : null);
		_o.DampingCoefficient = DampingCoefficient;
		_o.NullMask = NullMask;
	}

	public static Offset<IPhysicsConstraintComponent> Pack(FlatBufferBuilder builder, IPhysicsConstraintComponentT _o)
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
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset effectPathOffset = ((_o.EffectPath == null) ? default(StringOffset) : builder.CreateString(_o.EffectPath));
		TPhysicsAttachTarget attachTarget_type = ((_o.AttachTarget != null) ? _o.AttachTarget.Type : TPhysicsAttachTarget.NONE);
		int attachTargetOffset = ((_o.AttachTarget != null) ? TPhysicsAttachTargetUnion.Pack(builder, _o.AttachTarget) : 0);
		Offset<IPhysicsAngularLimit> angularLimitOffset = ((_o.AngularLimit == null) ? default(Offset<IPhysicsAngularLimit>) : IPhysicsAngularLimit.Pack(builder, _o.AngularLimit));
		return CreateIPhysicsConstraintComponent(builder, _o.Disabled, effectPathOffset, attachTarget_type, attachTargetOffset, angularLimitOffset, _o.DampingCoefficient, _o.NullMask);
	}
}
