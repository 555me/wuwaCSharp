using System;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IOnDollGrabDeliveryPerform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EventMontage
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string StandByMontage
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

	public IPlayFlow? Flow
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float PerformDuration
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

	public static IOnDollGrabDeliveryPerform GetRootAsIOnDollGrabDeliveryPerform(ByteBuffer _bb)
	{
		return GetRootAsIOnDollGrabDeliveryPerform(_bb, default);
	}

	public static IOnDollGrabDeliveryPerform GetRootAsIOnDollGrabDeliveryPerform(ByteBuffer _bb, IOnDollGrabDeliveryPerform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOnDollGrabDeliveryPerform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEventMontageBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEventMontageArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetStandByMontageBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStandByMontageArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IOnDollGrabDeliveryPerform> CreateIOnDollGrabDeliveryPerform(FlatBufferBuilder builder, StringOffset EventMontageOffset = default(StringOffset), StringOffset StandByMontageOffset = default(StringOffset), Offset<IPlayFlow> FlowOffset = default(Offset<IPlayFlow>), float PerformDuration = 0f, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddPerformDuration(builder, PerformDuration);
		AddFlow(builder, FlowOffset);
		AddStandByMontage(builder, StandByMontageOffset);
		AddEventMontage(builder, EventMontageOffset);
		AddNullMask(builder, NullMask);
		return EndIOnDollGrabDeliveryPerform(builder);
	}

	public static void StartIOnDollGrabDeliveryPerform(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddEventMontage(FlatBufferBuilder builder, StringOffset eventMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, eventMontageOffset.Value, 0);
	}

	public static void AddStandByMontage(FlatBufferBuilder builder, StringOffset standByMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, standByMontageOffset.Value, 0);
	}

	public static void AddFlow(FlatBufferBuilder builder, Offset<IPlayFlow> flowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, flowOffset.Value, 0);
	}

	public static void AddPerformDuration(FlatBufferBuilder builder, float performDuration)
	{
		builder.AddFloat(3, performDuration, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IOnDollGrabDeliveryPerform> EndIOnDollGrabDeliveryPerform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOnDollGrabDeliveryPerform>(builder.EndTable());
	}

	public IOnDollGrabDeliveryPerformT UnPack()
	{
		IOnDollGrabDeliveryPerformT onDollGrabDeliveryPerformT = new IOnDollGrabDeliveryPerformT();
		UnPackTo(onDollGrabDeliveryPerformT);
		return onDollGrabDeliveryPerformT;
	}

	public void UnPackTo(IOnDollGrabDeliveryPerformT _o)
	{
		_o.EventMontage = EventMontage;
		_o.StandByMontage = StandByMontage;
		_o.Flow = (Flow.HasValue ? Flow.Value.UnPack() : null);
		_o.PerformDuration = PerformDuration;
		_o.NullMask = NullMask;
	}

	public static Offset<IOnDollGrabDeliveryPerform> Pack(FlatBufferBuilder builder, IOnDollGrabDeliveryPerformT _o)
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
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset eventMontageOffset = ((_o.EventMontage == null) ? default(StringOffset) : builder.CreateString(_o.EventMontage));
		StringOffset standByMontageOffset = ((_o.StandByMontage == null) ? default(StringOffset) : builder.CreateString(_o.StandByMontage));
		Offset<IPlayFlow> flowOffset = ((_o.Flow == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.Flow));
		return CreateIOnDollGrabDeliveryPerform(builder, eventMontageOffset, standByMontageOffset, flowOffset, _o.PerformDuration, _o.NullMask);
	}
}
