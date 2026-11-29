using System;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IProceduralVisualLookAt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EProceduralVisualType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EProceduralVisualType.LookAt;
			}
			return (EProceduralVisualType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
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

	public TLookAtTarget TargetType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TLookAtTarget.NONE;
			}
			return (TLookAtTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string RotateNode
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float MaxAngleSpeed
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

	public ELookAtRotateMode RotateMode
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ELookAtRotateMode.KeepInitialPitchRoll;
			}
			return (ELookAtRotateMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EWorldAxisType ForwardDirection
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return EWorldAxisType.PositiveX;
			}
			return (EWorldAxisType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ELookAtInvalidProcess InvalidProcess
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return ELookAtInvalidProcess.Reset;
			}
			return (ELookAtInvalidProcess)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static IProceduralVisualLookAt GetRootAsIProceduralVisualLookAt(ByteBuffer _bb)
	{
		return GetRootAsIProceduralVisualLookAt(_bb, default);
	}

	public static IProceduralVisualLookAt GetRootAsIProceduralVisualLookAt(ByteBuffer _bb, IProceduralVisualLookAt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProceduralVisualLookAt __assign(int _i, ByteBuffer _bb)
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

	public ILookAtTargetEntity TargetAsILookAtTargetEntity()
	{
		return this.Target<ILookAtTargetEntity>().Value;
	}

	public ILookAtTargetPlayer TargetAsILookAtTargetPlayer()
	{
		return this.Target<ILookAtTargetPlayer>().Value;
	}

	public Span<byte> GetRotateNodeBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetRotateNodeArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IProceduralVisualLookAt> CreateIProceduralVisualLookAt(FlatBufferBuilder builder, EProceduralVisualType Type = EProceduralVisualType.LookAt, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), TLookAtTarget Target_type = TLookAtTarget.NONE, int TargetOffset = 0, StringOffset RotateNodeOffset = default(StringOffset), float MaxAngleSpeed = 0f, ELookAtRotateMode RotateMode = ELookAtRotateMode.KeepInitialPitchRoll, EWorldAxisType ForwardDirection = EWorldAxisType.PositiveX, ELookAtInvalidProcess InvalidProcess = ELookAtInvalidProcess.Reset, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddMaxAngleSpeed(builder, MaxAngleSpeed);
		AddRotateNode(builder, RotateNodeOffset);
		AddTarget(builder, TargetOffset);
		AddCondition(builder, ConditionOffset);
		AddNullMask(builder, NullMask);
		AddInvalidProcess(builder, InvalidProcess);
		AddForwardDirection(builder, ForwardDirection);
		AddRotateMode(builder, RotateMode);
		AddTargetType(builder, Target_type);
		AddType(builder, Type);
		return EndIProceduralVisualLookAt(builder);
	}

	public static void StartIProceduralVisualLookAt(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, EProceduralVisualType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TLookAtTarget targetType)
	{
		builder.AddByte(2, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(3, targetOffset, 0);
	}

	public static void AddRotateNode(FlatBufferBuilder builder, StringOffset rotateNodeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, rotateNodeOffset.Value, 0);
	}

	public static void AddMaxAngleSpeed(FlatBufferBuilder builder, float maxAngleSpeed)
	{
		builder.AddFloat(5, maxAngleSpeed, 0.0);
	}

	public static void AddRotateMode(FlatBufferBuilder builder, ELookAtRotateMode rotateMode)
	{
		builder.AddByte(6, (byte)rotateMode, (byte)0);
	}

	public static void AddForwardDirection(FlatBufferBuilder builder, EWorldAxisType forwardDirection)
	{
		builder.AddByte(7, (byte)forwardDirection, (byte)0);
	}

	public static void AddInvalidProcess(FlatBufferBuilder builder, ELookAtInvalidProcess invalidProcess)
	{
		builder.AddByte(8, (byte)invalidProcess, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IProceduralVisualLookAt> EndIProceduralVisualLookAt(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProceduralVisualLookAt>(builder.EndTable());
	}

	public IProceduralVisualLookAtT UnPack()
	{
		IProceduralVisualLookAtT proceduralVisualLookAtT = new IProceduralVisualLookAtT();
		UnPackTo(proceduralVisualLookAtT);
		return proceduralVisualLookAtT;
	}

	public void UnPackTo(IProceduralVisualLookAtT _o)
	{
		_o.Type = Type;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.Target = new TLookAtTargetUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TLookAtTarget.ILookAtTargetEntity:
			_o.Target.Value = (this.Target<ILookAtTargetEntity>().HasValue ? this.Target<ILookAtTargetEntity>().Value.UnPack() : null);
			break;
		case TLookAtTarget.ILookAtTargetPlayer:
			_o.Target.Value = (this.Target<ILookAtTargetPlayer>().HasValue ? this.Target<ILookAtTargetPlayer>().Value.UnPack() : null);
			break;
		}
		_o.RotateNode = RotateNode;
		_o.MaxAngleSpeed = MaxAngleSpeed;
		_o.RotateMode = RotateMode;
		_o.ForwardDirection = ForwardDirection;
		_o.InvalidProcess = InvalidProcess;
		_o.NullMask = NullMask;
	}

	public static Offset<IProceduralVisualLookAt> Pack(FlatBufferBuilder builder, IProceduralVisualLookAtT _o)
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
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		TLookAtTarget target_type = ((_o.Target != null) ? _o.Target.Type : TLookAtTarget.NONE);
		int targetOffset = ((_o.Target != null) ? TLookAtTargetUnion.Pack(builder, _o.Target) : 0);
		StringOffset rotateNodeOffset = ((_o.RotateNode == null) ? default(StringOffset) : builder.CreateString(_o.RotateNode));
		return CreateIProceduralVisualLookAt(builder, _o.Type, conditionOffset, target_type, targetOffset, rotateNodeOffset, _o.MaxAngleSpeed, _o.RotateMode, _o.ForwardDirection, _o.InvalidProcess, _o.NullMask);
	}
}
