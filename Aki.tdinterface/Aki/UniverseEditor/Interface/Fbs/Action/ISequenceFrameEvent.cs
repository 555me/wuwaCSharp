using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISequenceFrameEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EventKey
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

	public int EventActionsLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISequenceFrameEvent GetRootAsISequenceFrameEvent(ByteBuffer _bb)
	{
		return GetRootAsISequenceFrameEvent(_bb, default);
	}

	public static ISequenceFrameEvent GetRootAsISequenceFrameEvent(ByteBuffer _bb, ISequenceFrameEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISequenceFrameEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEventKeyBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEventKeyArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public IActionInfo? EventActions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISequenceFrameEvent> CreateISequenceFrameEvent(FlatBufferBuilder builder, StringOffset EventKeyOffset = default(StringOffset), VectorOffset EventActionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEventActions(builder, EventActionsOffset);
		AddEventKey(builder, EventKeyOffset);
		return EndISequenceFrameEvent(builder);
	}

	public static void StartISequenceFrameEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEventKey(FlatBufferBuilder builder, StringOffset eventKeyOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, eventKeyOffset.Value, 0);
	}

	public static void AddEventActions(FlatBufferBuilder builder, VectorOffset eventActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, eventActionsOffset.Value, 0);
	}

	public static VectorOffset CreateEventActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEventActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEventActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEventActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEventActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISequenceFrameEvent> EndISequenceFrameEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISequenceFrameEvent>(builder.EndTable());
	}

	public ISequenceFrameEventT UnPack()
	{
		ISequenceFrameEventT sequenceFrameEventT = new ISequenceFrameEventT();
		UnPackTo(sequenceFrameEventT);
		return sequenceFrameEventT;
	}

	public void UnPackTo(ISequenceFrameEventT _o)
	{
		_o.EventKey = EventKey;
		_o.EventActions = new List<IActionInfoT>();
		for (int i = 0; i < EventActionsLength; i++)
		{
			_o.EventActions.Add(EventActions(i).HasValue ? EventActions(i).Value.UnPack() : null);
		}
	}

	public static Offset<ISequenceFrameEvent> Pack(FlatBufferBuilder builder, ISequenceFrameEventT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset eventKeyOffset = ((_o.EventKey == null) ? default(StringOffset) : builder.CreateString(_o.EventKey));
		VectorOffset eventActionsOffset = default;
		if (_o.EventActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.EventActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.EventActions[i]);
			}
			eventActionsOffset = CreateEventActionsVector(builder, array);
		}
		return CreateISequenceFrameEvent(builder, eventKeyOffset, eventActionsOffset);
	}
}
