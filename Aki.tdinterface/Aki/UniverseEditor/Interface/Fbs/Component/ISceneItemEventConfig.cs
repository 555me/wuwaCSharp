using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneItemEventConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string EntityStateTagName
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

	public int SequenceEventsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ISceneItemEventConfig GetRootAsISceneItemEventConfig(ByteBuffer _bb)
	{
		return GetRootAsISceneItemEventConfig(_bb, default);
	}

	public static ISceneItemEventConfig GetRootAsISceneItemEventConfig(ByteBuffer _bb, ISceneItemEventConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemEventConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEntityStateTagNameBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetEntityStateTagNameArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public ISceneItemSequenceEventData? SequenceEvents(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISceneItemSequenceEventData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISceneItemEventConfig> CreateISceneItemEventConfig(FlatBufferBuilder builder, StringOffset EntityStateTagNameOffset = default(StringOffset), VectorOffset SequenceEventsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSequenceEvents(builder, SequenceEventsOffset);
		AddEntityStateTagName(builder, EntityStateTagNameOffset);
		AddNullMask(builder, NullMask);
		return EndISceneItemEventConfig(builder);
	}

	public static void StartISceneItemEventConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddEntityStateTagName(FlatBufferBuilder builder, StringOffset entityStateTagNameOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entityStateTagNameOffset.Value, 0);
	}

	public static void AddSequenceEvents(FlatBufferBuilder builder, VectorOffset sequenceEventsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, sequenceEventsOffset.Value, 0);
	}

	public static VectorOffset CreateSequenceEventsVector(FlatBufferBuilder builder, Offset<ISceneItemSequenceEventData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSequenceEventsVectorBlock(FlatBufferBuilder builder, Offset<ISceneItemSequenceEventData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISceneItemSequenceEventData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSequenceEventsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISceneItemSequenceEventData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISceneItemSequenceEventData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSequenceEventsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISceneItemSequenceEventData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSequenceEventsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISceneItemEventConfig> EndISceneItemEventConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneItemEventConfig>(builder.EndTable());
	}

	public ISceneItemEventConfigT UnPack()
	{
		ISceneItemEventConfigT sceneItemEventConfigT = new ISceneItemEventConfigT();
		UnPackTo(sceneItemEventConfigT);
		return sceneItemEventConfigT;
	}

	public void UnPackTo(ISceneItemEventConfigT _o)
	{
		_o.EntityStateTagName = EntityStateTagName;
		_o.SequenceEvents = new List<ISceneItemSequenceEventDataT>();
		for (int i = 0; i < SequenceEventsLength; i++)
		{
			_o.SequenceEvents.Add(SequenceEvents(i).HasValue ? SequenceEvents(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISceneItemEventConfig> Pack(FlatBufferBuilder builder, ISceneItemEventConfigT _o)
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
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset entityStateTagNameOffset = ((_o.EntityStateTagName == null) ? default(StringOffset) : builder.CreateString(_o.EntityStateTagName));
		VectorOffset sequenceEventsOffset = default;
		if (_o.SequenceEvents != null)
		{
			Offset<ISceneItemSequenceEventData>[] array = new Offset<ISceneItemSequenceEventData>[_o.SequenceEvents.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISceneItemSequenceEventData.Pack(builder, _o.SequenceEvents[i]);
			}
			sequenceEventsOffset = CreateSequenceEventsVector(builder, array);
		}
		return CreateISceneItemEventConfig(builder, entityStateTagNameOffset, sequenceEventsOffset, _o.NullMask);
	}
}
