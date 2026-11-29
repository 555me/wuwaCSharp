using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorLookAt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ActorIndex
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TActorLookAtData TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TActorLookAtData.NONE;
			}
			return (TActorLookAtData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float DelayTime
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

	public float LookAtSpeedRate
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static IActorLookAt GetRootAsIActorLookAt(ByteBuffer _bb)
	{
		return GetRootAsIActorLookAt(_bb, default);
	}

	public static IActorLookAt GetRootAsIActorLookAt(ByteBuffer _bb, IActorLookAt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorLookAt __assign(int _i, ByteBuffer _bb)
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

	public IActorLookAtEmptyData TargetAsIActorLookAtEmptyData()
	{
		return this.Target<IActorLookAtEmptyData>().Value;
	}

	public IActorLookAtEntityData TargetAsIActorLookAtEntityData()
	{
		return this.Target<IActorLookAtEntityData>().Value;
	}

	public IActorLookAtOtherActor TargetAsIActorLookAtOtherActor()
	{
		return this.Target<IActorLookAtOtherActor>().Value;
	}

	public IActorLookAtPlayerData TargetAsIActorLookAtPlayerData()
	{
		return this.Target<IActorLookAtPlayerData>().Value;
	}

	public IActorLookAtPositionData TargetAsIActorLookAtPositionData()
	{
		return this.Target<IActorLookAtPositionData>().Value;
	}

	public IActorLookAtTalkerData TargetAsIActorLookAtTalkerData()
	{
		return this.Target<IActorLookAtTalkerData>().Value;
	}

	public IActorLookAtUnLock TargetAsIActorLookAtUnLock()
	{
		return this.Target<IActorLookAtUnLock>().Value;
	}

	public static Offset<IActorLookAt> CreateIActorLookAt(FlatBufferBuilder builder, int ActorIndex = 0, TActorLookAtData Target_type = TActorLookAtData.NONE, int TargetOffset = 0, float DelayTime = 0f, float LookAtSpeedRate = 0f, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddLookAtSpeedRate(builder, LookAtSpeedRate);
		AddDelayTime(builder, DelayTime);
		AddTarget(builder, TargetOffset);
		AddActorIndex(builder, ActorIndex);
		AddNullMask(builder, NullMask);
		AddTargetType(builder, Target_type);
		return EndIActorLookAt(builder);
	}

	public static void StartIActorLookAt(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddActorIndex(FlatBufferBuilder builder, int actorIndex)
	{
		builder.AddInt(0, actorIndex, 0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TActorLookAtData targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(3, delayTime, 0.0);
	}

	public static void AddLookAtSpeedRate(FlatBufferBuilder builder, float lookAtSpeedRate)
	{
		builder.AddFloat(4, lookAtSpeedRate, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IActorLookAt> EndIActorLookAt(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorLookAt>(builder.EndTable());
	}

	public IActorLookAtT UnPack()
	{
		IActorLookAtT actorLookAtT = new IActorLookAtT();
		UnPackTo(actorLookAtT);
		return actorLookAtT;
	}

	public void UnPackTo(IActorLookAtT _o)
	{
		_o.ActorIndex = ActorIndex;
		_o.Target = new TActorLookAtDataUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TActorLookAtData.IActorLookAtEmptyData:
			_o.Target.Value = (this.Target<IActorLookAtEmptyData>().HasValue ? this.Target<IActorLookAtEmptyData>().Value.UnPack() : null);
			break;
		case TActorLookAtData.IActorLookAtEntityData:
			_o.Target.Value = (this.Target<IActorLookAtEntityData>().HasValue ? this.Target<IActorLookAtEntityData>().Value.UnPack() : null);
			break;
		case TActorLookAtData.IActorLookAtOtherActor:
			_o.Target.Value = (this.Target<IActorLookAtOtherActor>().HasValue ? this.Target<IActorLookAtOtherActor>().Value.UnPack() : null);
			break;
		case TActorLookAtData.IActorLookAtPlayerData:
			_o.Target.Value = (this.Target<IActorLookAtPlayerData>().HasValue ? this.Target<IActorLookAtPlayerData>().Value.UnPack() : null);
			break;
		case TActorLookAtData.IActorLookAtPositionData:
			_o.Target.Value = (this.Target<IActorLookAtPositionData>().HasValue ? this.Target<IActorLookAtPositionData>().Value.UnPack() : null);
			break;
		case TActorLookAtData.IActorLookAtTalkerData:
			_o.Target.Value = (this.Target<IActorLookAtTalkerData>().HasValue ? this.Target<IActorLookAtTalkerData>().Value.UnPack() : null);
			break;
		case TActorLookAtData.IActorLookAtUnLock:
			_o.Target.Value = (this.Target<IActorLookAtUnLock>().HasValue ? this.Target<IActorLookAtUnLock>().Value.UnPack() : null);
			break;
		}
		_o.DelayTime = DelayTime;
		_o.LookAtSpeedRate = LookAtSpeedRate;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorLookAt> Pack(FlatBufferBuilder builder, IActorLookAtT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TActorLookAtData target_type = ((_o.Target != null) ? _o.Target.Type : TActorLookAtData.NONE);
		int targetOffset = ((_o.Target != null) ? TActorLookAtDataUnion.Pack(builder, _o.Target) : 0);
		return CreateIActorLookAt(builder, _o.ActorIndex, target_type, targetOffset, _o.DelayTime, _o.LookAtSpeedRate, _o.NullMask);
	}
}
