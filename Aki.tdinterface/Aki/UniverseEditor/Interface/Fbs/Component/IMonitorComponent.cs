using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonitorComponent : IFlatbufferObject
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

	public IConeTriggerShape? Range
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConeTriggerShape).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string AttachPoint
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int AvailableStatesLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string StateAfterTriggered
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

	public string StateAfterLeaved
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static IMonitorComponent GetRootAsIMonitorComponent(ByteBuffer _bb)
	{
		return GetRootAsIMonitorComponent(_bb, default);
	}

	public static IMonitorComponent GetRootAsIMonitorComponent(ByteBuffer _bb, IMonitorComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonitorComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetAttachPointBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetAttachPointArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public string AvailableStates(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetStateAfterTriggeredBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetStateAfterTriggeredArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetStateAfterLeavedBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetStateAfterLeavedArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public static Offset<IMonitorComponent> CreateIMonitorComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IConeTriggerShape> RangeOffset = default(Offset<IConeTriggerShape>), StringOffset AttachPointOffset = default(StringOffset), VectorOffset AvailableStatesOffset = default(VectorOffset), StringOffset StateAfterTriggeredOffset = default(StringOffset), StringOffset StateAfterLeavedOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddStateAfterLeaved(builder, StateAfterLeavedOffset);
		AddStateAfterTriggered(builder, StateAfterTriggeredOffset);
		AddAvailableStates(builder, AvailableStatesOffset);
		AddAttachPoint(builder, AttachPointOffset);
		AddRange(builder, RangeOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIMonitorComponent(builder);
	}

	public static void StartIMonitorComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddRange(FlatBufferBuilder builder, Offset<IConeTriggerShape> rangeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rangeOffset.Value, 0);
	}

	public static void AddAttachPoint(FlatBufferBuilder builder, StringOffset attachPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, attachPointOffset.Value, 0);
	}

	public static void AddAvailableStates(FlatBufferBuilder builder, VectorOffset availableStatesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, availableStatesOffset.Value, 0);
	}

	public static VectorOffset CreateAvailableStatesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAvailableStatesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAvailableStatesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAvailableStatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAvailableStatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddStateAfterTriggered(FlatBufferBuilder builder, StringOffset stateAfterTriggeredOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, stateAfterTriggeredOffset.Value, 0);
	}

	public static void AddStateAfterLeaved(FlatBufferBuilder builder, StringOffset stateAfterLeavedOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, stateAfterLeavedOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IMonitorComponent> EndIMonitorComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonitorComponent>(builder.EndTable());
	}

	public IMonitorComponentT UnPack()
	{
		IMonitorComponentT monitorComponentT = new IMonitorComponentT();
		UnPackTo(monitorComponentT);
		return monitorComponentT;
	}

	public void UnPackTo(IMonitorComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Range = (Range.HasValue ? Range.Value.UnPack() : null);
		_o.AttachPoint = AttachPoint;
		_o.AvailableStates = new List<string>();
		for (int i = 0; i < AvailableStatesLength; i++)
		{
			_o.AvailableStates.Add(AvailableStates(i));
		}
		_o.StateAfterTriggered = StateAfterTriggered;
		_o.StateAfterLeaved = StateAfterLeaved;
		_o.NullMask = NullMask;
	}

	public static Offset<IMonitorComponent> Pack(FlatBufferBuilder builder, IMonitorComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConeTriggerShape> rangeOffset = ((_o.Range == null) ? default(Offset<IConeTriggerShape>) : IConeTriggerShape.Pack(builder, _o.Range));
		StringOffset attachPointOffset = ((_o.AttachPoint == null) ? default(StringOffset) : builder.CreateString(_o.AttachPoint));
		VectorOffset availableStatesOffset = default;
		if (_o.AvailableStates != null)
		{
			StringOffset[] array = new StringOffset[_o.AvailableStates.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.AvailableStates[i]);
			}
			availableStatesOffset = CreateAvailableStatesVector(builder, array);
		}
		StringOffset stateAfterTriggeredOffset = ((_o.StateAfterTriggered == null) ? default(StringOffset) : builder.CreateString(_o.StateAfterTriggered));
		StringOffset stateAfterLeavedOffset = ((_o.StateAfterLeaved == null) ? default(StringOffset) : builder.CreateString(_o.StateAfterLeaved));
		return CreateIMonitorComponent(builder, _o.Disabled, rangeOffset, attachPointOffset, availableStatesOffset, stateAfterTriggeredOffset, stateAfterLeavedOffset, _o.NullMask);
	}
}
