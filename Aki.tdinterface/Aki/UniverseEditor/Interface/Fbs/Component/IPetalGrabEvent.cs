using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPetalGrabEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPetalGrabEventType EventType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPetalGrabEventType.Grabbed;
			}
			return (EPetalGrabEventType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string State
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPetalGrabEvent GetRootAsIPetalGrabEvent(ByteBuffer _bb)
	{
		return GetRootAsIPetalGrabEvent(_bb, default);
	}

	public static IPetalGrabEvent GetRootAsIPetalGrabEvent(ByteBuffer _bb, IPetalGrabEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPetalGrabEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetStateBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetStateArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IPetalGrabEvent> CreateIPetalGrabEvent(FlatBufferBuilder builder, EPetalGrabEventType EventType = EPetalGrabEventType.Grabbed, StringOffset StateOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddState(builder, StateOffset);
		AddEventType(builder, EventType);
		return EndIPetalGrabEvent(builder);
	}

	public static void StartIPetalGrabEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEventType(FlatBufferBuilder builder, EPetalGrabEventType eventType)
	{
		builder.AddByte(0, (byte)eventType, (byte)0);
	}

	public static void AddState(FlatBufferBuilder builder, StringOffset stateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateOffset.Value, 0);
	}

	public static Offset<IPetalGrabEvent> EndIPetalGrabEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPetalGrabEvent>(builder.EndTable());
	}

	public IPetalGrabEventT UnPack()
	{
		IPetalGrabEventT petalGrabEventT = new IPetalGrabEventT();
		UnPackTo(petalGrabEventT);
		return petalGrabEventT;
	}

	public void UnPackTo(IPetalGrabEventT _o)
	{
		_o.EventType = EventType;
		_o.State = State;
	}

	public static Offset<IPetalGrabEvent> Pack(FlatBufferBuilder builder, IPetalGrabEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset stateOffset = ((_o.State == null) ? default(StringOffset) : builder.CreateString(_o.State));
		return CreateIPetalGrabEvent(builder, _o.EventType, stateOffset);
	}
}
