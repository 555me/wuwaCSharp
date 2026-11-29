using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneItemSequenceEventData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string SeqGuid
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

	public string SeqPath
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

	public int EventCallbacksTypeLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int EventCallbacksLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISceneItemSequenceEventData GetRootAsISceneItemSequenceEventData(ByteBuffer _bb)
	{
		return GetRootAsISceneItemSequenceEventData(_bb, default);
	}

	public static ISceneItemSequenceEventData GetRootAsISceneItemSequenceEventData(ByteBuffer _bb, ISceneItemSequenceEventData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemSequenceEventData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSeqGuidBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetSeqGuidArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetSeqPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSeqPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TSceneItemSeqEventCbType EventCallbacksType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TSceneItemSeqEventCbType.NONE;
		}
		return (TSceneItemSeqEventCbType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TSceneItemSeqEventCbType> GetEventCallbacksTypeBytes()
	{
		return __p.__vector_as_span<TSceneItemSeqEventCbType>(8, 1);
	}

	public TSceneItemSeqEventCbType[] GetEventCallbacksTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TSceneItemSeqEventCbType[] array = new TSceneItemSeqEventCbType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TSceneItemSeqEventCbType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? EventCallbacks<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ISceneItemSequenceEventData> CreateISceneItemSequenceEventData(FlatBufferBuilder builder, StringOffset SeqGuidOffset = default(StringOffset), StringOffset SeqPathOffset = default(StringOffset), VectorOffset EventCallbacks_typeOffset = default(VectorOffset), VectorOffset EventCallbacksOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEventCallbacks(builder, EventCallbacksOffset);
		AddEventCallbacksType(builder, EventCallbacks_typeOffset);
		AddSeqPath(builder, SeqPathOffset);
		AddSeqGuid(builder, SeqGuidOffset);
		return EndISceneItemSequenceEventData(builder);
	}

	public static void StartISceneItemSequenceEventData(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddSeqGuid(FlatBufferBuilder builder, StringOffset seqGuidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, seqGuidOffset.Value, 0);
	}

	public static void AddSeqPath(FlatBufferBuilder builder, StringOffset seqPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, seqPathOffset.Value, 0);
	}

	public static void AddEventCallbacksType(FlatBufferBuilder builder, VectorOffset eventCallbacksTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, eventCallbacksTypeOffset.Value, 0);
	}

	public static VectorOffset CreateEventCallbacksTypeVector(FlatBufferBuilder builder, TSceneItemSeqEventCbType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEventCallbacksTypeVectorBlock(FlatBufferBuilder builder, TSceneItemSeqEventCbType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TSceneItemSeqEventCbType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEventCallbacksTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TSceneItemSeqEventCbType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TSceneItemSeqEventCbType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEventCallbacksTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TSceneItemSeqEventCbType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEventCallbacksTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddEventCallbacks(FlatBufferBuilder builder, VectorOffset eventCallbacksOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, eventCallbacksOffset.Value, 0);
	}

	public static VectorOffset CreateEventCallbacksVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEventCallbacksVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEventCallbacksVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEventCallbacksVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEventCallbacksVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ISceneItemSequenceEventData> EndISceneItemSequenceEventData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneItemSequenceEventData>(builder.EndTable());
	}

	public ISceneItemSequenceEventDataT UnPack()
	{
		ISceneItemSequenceEventDataT sceneItemSequenceEventDataT = new ISceneItemSequenceEventDataT();
		UnPackTo(sceneItemSequenceEventDataT);
		return sceneItemSequenceEventDataT;
	}

	public void UnPackTo(ISceneItemSequenceEventDataT _o)
	{
		_o.SeqGuid = SeqGuid;
		_o.SeqPath = SeqPath;
		_o.EventCallbacks = new List<TSceneItemSeqEventCbTypeUnion>();
		for (int i = 0; i < EventCallbacksLength; i++)
		{
			TSceneItemSeqEventCbTypeUnion tSceneItemSeqEventCbTypeUnion = new TSceneItemSeqEventCbTypeUnion();
			tSceneItemSeqEventCbTypeUnion.Type = EventCallbacksType(i);
			switch (EventCallbacksType(i))
			{
			case TSceneItemSeqEventCbType.IAnEvent:
				tSceneItemSeqEventCbTypeUnion.Value = (this.EventCallbacks<IAnEvent>(i).HasValue ? this.EventCallbacks<IAnEvent>(i).Value.UnPack() : null);
				break;
			case TSceneItemSeqEventCbType.IAnsEvent:
				tSceneItemSeqEventCbTypeUnion.Value = (this.EventCallbacks<IAnsEvent>(i).HasValue ? this.EventCallbacks<IAnsEvent>(i).Value.UnPack() : null);
				break;
			}
			_o.EventCallbacks.Add(tSceneItemSeqEventCbTypeUnion);
		}
	}

	public static Offset<ISceneItemSequenceEventData> Pack(FlatBufferBuilder builder, ISceneItemSequenceEventDataT _o)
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
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset seqGuidOffset = ((_o.SeqGuid == null) ? default(StringOffset) : builder.CreateString(_o.SeqGuid));
		StringOffset seqPathOffset = ((_o.SeqPath == null) ? default(StringOffset) : builder.CreateString(_o.SeqPath));
		VectorOffset eventCallbacks_typeOffset = default;
		if (_o.EventCallbacks != null)
		{
			TSceneItemSeqEventCbType[] array = new TSceneItemSeqEventCbType[_o.EventCallbacks.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.EventCallbacks[i].Type;
			}
			eventCallbacks_typeOffset = CreateEventCallbacksTypeVector(builder, array);
		}
		VectorOffset eventCallbacksOffset = default;
		if (_o.EventCallbacks != null)
		{
			int[] array2 = new int[_o.EventCallbacks.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TSceneItemSeqEventCbTypeUnion.Pack(builder, _o.EventCallbacks[j]);
			}
			eventCallbacksOffset = CreateEventCallbacksVector(builder, array2);
		}
		return CreateISceneItemSequenceEventData(builder, seqGuidOffset, seqPathOffset, eventCallbacks_typeOffset, eventCallbacksOffset);
	}
}
