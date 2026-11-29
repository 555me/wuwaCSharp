using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFaceToTargetMotorInteractConstraint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMotorInteractConstraintType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMotorInteractConstraintType.FaceToTarget;
			}
			return (EMotorInteractConstraintType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Angle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFaceToTargetMotorInteractConstraint GetRootAsIFaceToTargetMotorInteractConstraint(ByteBuffer _bb)
	{
		return GetRootAsIFaceToTargetMotorInteractConstraint(_bb, default);
	}

	public static IFaceToTargetMotorInteractConstraint GetRootAsIFaceToTargetMotorInteractConstraint(ByteBuffer _bb, IFaceToTargetMotorInteractConstraint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFaceToTargetMotorInteractConstraint __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IFaceToTargetMotorInteractConstraint> CreateIFaceToTargetMotorInteractConstraint(FlatBufferBuilder builder, EMotorInteractConstraintType Type = EMotorInteractConstraintType.FaceToTarget, TTargetEntity Target_type = TTargetEntity.NONE, int TargetOffset = 0, float Angle = 0f)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddAngle(builder, Angle);
		AddTarget(builder, TargetOffset);
		AddTargetType(builder, Target_type);
		AddType(builder, Type);
		return EndIFaceToTargetMotorInteractConstraint(builder);
	}

	public static void StartIFaceToTargetMotorInteractConstraint(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EMotorInteractConstraintType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TTargetEntity targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddAngle(FlatBufferBuilder builder, float angle)
	{
		builder.AddFloat(3, angle, 0.0);
	}

	public static Offset<IFaceToTargetMotorInteractConstraint> EndIFaceToTargetMotorInteractConstraint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFaceToTargetMotorInteractConstraint>(builder.EndTable());
	}

	public IFaceToTargetMotorInteractConstraintT UnPack()
	{
		IFaceToTargetMotorInteractConstraintT faceToTargetMotorInteractConstraintT = new IFaceToTargetMotorInteractConstraintT();
		UnPackTo(faceToTargetMotorInteractConstraintT);
		return faceToTargetMotorInteractConstraintT;
	}

	public void UnPackTo(IFaceToTargetMotorInteractConstraintT _o)
	{
		_o.Type = Type;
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
		_o.Angle = Angle;
	}

	public static Offset<IFaceToTargetMotorInteractConstraint> Pack(FlatBufferBuilder builder, IFaceToTargetMotorInteractConstraintT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity target_type = ((_o.Target != null) ? _o.Target.Type : TTargetEntity.NONE);
		int targetOffset = ((_o.Target != null) ? TTargetEntityUnion.Pack(builder, _o.Target) : 0);
		return CreateIFaceToTargetMotorInteractConstraint(builder, _o.Type, target_type, targetOffset, _o.Angle);
	}
}
