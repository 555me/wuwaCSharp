using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IFishFollowState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFishState Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFishState.Idle;
			}
			return (EFishState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetType TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetType.NONE;
			}
			return (TTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool FollowOffsetInTargetSpace
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float MaxSpeed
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

	public float StopDistance
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float FollowDistanceGraceTime
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float NiagaraFollowStrength
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IFishFollowState GetRootAsIFishFollowState(ByteBuffer _bb)
	{
		return GetRootAsIFishFollowState(_bb, default);
	}

	public static IFishFollowState GetRootAsIFishFollowState(ByteBuffer _bb, IFishFollowState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFishFollowState __assign(int _i, ByteBuffer _bb)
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

	public ITargetLevelEntity TargetAsITargetLevelEntity()
	{
		return this.Target<ITargetLevelEntity>().Value;
	}

	public ITargetPlay TargetAsITargetPlay()
	{
		return this.Target<ITargetPlay>().Value;
	}

	public static Offset<IFishFollowState> CreateIFishFollowState(FlatBufferBuilder builder, EFishState Type = EFishState.Idle, TTargetType Target_type = TTargetType.NONE, int TargetOffset = 0, Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), bool FollowOffsetInTargetSpace = false, float MaxSpeed = 0f, float StopDistance = 0f, float FollowDistanceGraceTime = 0f, float NiagaraFollowStrength = 0f, byte NullMask = 0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddNiagaraFollowStrength(builder, NiagaraFollowStrength);
		AddFollowDistanceGraceTime(builder, FollowDistanceGraceTime);
		AddStopDistance(builder, StopDistance);
		AddMaxSpeed(builder, MaxSpeed);
		AddOffset(builder, OffsetOffset);
		AddTarget(builder, TargetOffset);
		AddNullMask(builder, NullMask);
		AddFollowOffsetInTargetSpace(builder, FollowOffsetInTargetSpace);
		AddTargetType(builder, Target_type);
		AddType(builder, Type);
		return EndIFishFollowState(builder);
	}

	public static void StartIFishFollowState(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, EFishState type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TTargetType targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, offsetOffset.Value, 0);
	}

	public static void AddFollowOffsetInTargetSpace(FlatBufferBuilder builder, bool followOffsetInTargetSpace)
	{
		builder.AddBool(4, followOffsetInTargetSpace, false);
	}

	public static void AddMaxSpeed(FlatBufferBuilder builder, float maxSpeed)
	{
		builder.AddFloat(5, maxSpeed, 0.0);
	}

	public static void AddStopDistance(FlatBufferBuilder builder, float stopDistance)
	{
		builder.AddFloat(6, stopDistance, 0.0);
	}

	public static void AddFollowDistanceGraceTime(FlatBufferBuilder builder, float followDistanceGraceTime)
	{
		builder.AddFloat(7, followDistanceGraceTime, 0.0);
	}

	public static void AddNiagaraFollowStrength(FlatBufferBuilder builder, float niagaraFollowStrength)
	{
		builder.AddFloat(8, niagaraFollowStrength, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<IFishFollowState> EndIFishFollowState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFishFollowState>(builder.EndTable());
	}

	public IFishFollowStateT UnPack()
	{
		IFishFollowStateT fishFollowStateT = new IFishFollowStateT();
		UnPackTo(fishFollowStateT);
		return fishFollowStateT;
	}

	public void UnPackTo(IFishFollowStateT _o)
	{
		_o.Type = Type;
		_o.Target = new TTargetTypeUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TTargetType.ITargetLevelEntity:
			_o.Target.Value = (this.Target<ITargetLevelEntity>().HasValue ? this.Target<ITargetLevelEntity>().Value.UnPack() : null);
			break;
		case TTargetType.ITargetPlay:
			_o.Target.Value = (this.Target<ITargetPlay>().HasValue ? this.Target<ITargetPlay>().Value.UnPack() : null);
			break;
		}
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.FollowOffsetInTargetSpace = FollowOffsetInTargetSpace;
		_o.MaxSpeed = MaxSpeed;
		_o.StopDistance = StopDistance;
		_o.FollowDistanceGraceTime = FollowDistanceGraceTime;
		_o.NiagaraFollowStrength = NiagaraFollowStrength;
		_o.NullMask = NullMask;
	}

	public static Offset<IFishFollowState> Pack(FlatBufferBuilder builder, IFishFollowStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetType target_type = ((_o.Target != null) ? _o.Target.Type : TTargetType.NONE);
		int targetOffset = ((_o.Target != null) ? TTargetTypeUnion.Pack(builder, _o.Target) : 0);
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		return CreateIFishFollowState(builder, _o.Type, target_type, targetOffset, offsetOffset, _o.FollowOffsetInTargetSpace, _o.MaxSpeed, _o.StopDistance, _o.FollowDistanceGraceTime, _o.NiagaraFollowStrength, _o.NullMask);
	}
}
