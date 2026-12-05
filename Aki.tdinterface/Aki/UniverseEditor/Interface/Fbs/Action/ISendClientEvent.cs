using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISendClientEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EventName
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

	public TClientEvent TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TClientEvent.NONE;
			}
			return (TClientEvent)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISendClientEvent GetRootAsISendClientEvent(ByteBuffer _bb)
	{
		return GetRootAsISendClientEvent(_bb, default);
	}

	public static ISendClientEvent GetRootAsISendClientEvent(ByteBuffer _bb, ISendClientEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISendClientEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEventNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEventNameArray()
	{
		return __p.__vector_as_array<byte>(4);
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

	public IClientUiEvent TargetAsIClientUiEvent()
	{
		return this.Target<IClientUiEvent>().Value;
	}

	public ISelfClientEvent TargetAsISelfClientEvent()
	{
		return this.Target<ISelfClientEvent>().Value;
	}

	public static Offset<ISendClientEvent> CreateISendClientEvent(FlatBufferBuilder builder, StringOffset EventNameOffset = default(StringOffset), TClientEvent Target_type = TClientEvent.NONE, int TargetOffset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTarget(builder, TargetOffset);
		AddEventName(builder, EventNameOffset);
		AddTargetType(builder, Target_type);
		return EndISendClientEvent(builder);
	}

	public static void StartISendClientEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEventName(FlatBufferBuilder builder, StringOffset eventNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, eventNameOffset.Value, 0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TClientEvent targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static Offset<ISendClientEvent> EndISendClientEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISendClientEvent>(builder.EndTable());
	}

	public ISendClientEventT UnPack()
	{
		ISendClientEventT sendClientEventT = new ISendClientEventT();
		UnPackTo(sendClientEventT);
		return sendClientEventT;
	}

	public void UnPackTo(ISendClientEventT _o)
	{
		_o.EventName = EventName;
		_o.Target = new TClientEventUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TClientEvent.IClientUiEvent:
			_o.Target.Value = (this.Target<IClientUiEvent>().HasValue ? this.Target<IClientUiEvent>().Value.UnPack() : null);
			break;
		case TClientEvent.ISelfClientEvent:
			_o.Target.Value = (this.Target<ISelfClientEvent>().HasValue ? this.Target<ISelfClientEvent>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ISendClientEvent> Pack(FlatBufferBuilder builder, ISendClientEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset eventNameOffset = ((_o.EventName == null) ? default(StringOffset) : builder.CreateString(_o.EventName));
		TClientEvent target_type = ((_o.Target != null) ? _o.Target.Type : TClientEvent.NONE);
		int targetOffset = ((_o.Target != null) ? TClientEventUnion.Pack(builder, _o.Target) : 0);
		return CreateISendClientEvent(builder, eventNameOffset, target_type, targetOffset);
	}
}
