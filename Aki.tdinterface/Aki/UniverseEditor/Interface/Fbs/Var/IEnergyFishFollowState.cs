using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IEnergyFishFollowState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EEnergyFishState Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EEnergyFishState.Spline;
			}
			return (EEnergyFishState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ActorKey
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

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float MaxSpeed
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

	public float NiagaraFollowStrength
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

	public static IEnergyFishFollowState GetRootAsIEnergyFishFollowState(ByteBuffer _bb)
	{
		return GetRootAsIEnergyFishFollowState(_bb, default);
	}

	public static IEnergyFishFollowState GetRootAsIEnergyFishFollowState(ByteBuffer _bb, IEnergyFishFollowState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEnergyFishFollowState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetActorKeyBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetActorKeyArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IEnergyFishFollowState> CreateIEnergyFishFollowState(FlatBufferBuilder builder, EEnergyFishState Type = EEnergyFishState.Spline, StringOffset ActorKeyOffset = default(StringOffset), Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), float MaxSpeed = 0f, float NiagaraFollowStrength = 0f, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddNiagaraFollowStrength(builder, NiagaraFollowStrength);
		AddMaxSpeed(builder, MaxSpeed);
		AddOffset(builder, OffsetOffset);
		AddActorKey(builder, ActorKeyOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIEnergyFishFollowState(builder);
	}

	public static void StartIEnergyFishFollowState(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EEnergyFishState type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddActorKey(FlatBufferBuilder builder, StringOffset actorKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, actorKeyOffset.Value, 0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, offsetOffset.Value, 0);
	}

	public static void AddMaxSpeed(FlatBufferBuilder builder, float maxSpeed)
	{
		builder.AddFloat(3, maxSpeed, 0.0);
	}

	public static void AddNiagaraFollowStrength(FlatBufferBuilder builder, float niagaraFollowStrength)
	{
		builder.AddFloat(4, niagaraFollowStrength, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IEnergyFishFollowState> EndIEnergyFishFollowState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEnergyFishFollowState>(builder.EndTable());
	}

	public IEnergyFishFollowStateT UnPack()
	{
		IEnergyFishFollowStateT energyFishFollowStateT = new IEnergyFishFollowStateT();
		UnPackTo(energyFishFollowStateT);
		return energyFishFollowStateT;
	}

	public void UnPackTo(IEnergyFishFollowStateT _o)
	{
		_o.Type = Type;
		_o.ActorKey = ActorKey;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.MaxSpeed = MaxSpeed;
		_o.NiagaraFollowStrength = NiagaraFollowStrength;
		_o.NullMask = NullMask;
	}

	public static Offset<IEnergyFishFollowState> Pack(FlatBufferBuilder builder, IEnergyFishFollowStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset actorKeyOffset = ((_o.ActorKey == null) ? default(StringOffset) : builder.CreateString(_o.ActorKey));
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		return CreateIEnergyFishFollowState(builder, _o.Type, actorKeyOffset, offsetOffset, _o.MaxSpeed, _o.NiagaraFollowStrength, _o.NullMask);
	}
}
