using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneItemEventListenerComponent : IFlatbufferObject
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

	public int EventsLength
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

	public static ISceneItemEventListenerComponent GetRootAsISceneItemEventListenerComponent(ByteBuffer _bb)
	{
		return GetRootAsISceneItemEventListenerComponent(_bb, default);
	}

	public static ISceneItemEventListenerComponent GetRootAsISceneItemEventListenerComponent(ByteBuffer _bb, ISceneItemEventListenerComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneItemEventListenerComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISceneItemEventConfig? Events(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISceneItemEventConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ISceneItemEventListenerComponent> CreateISceneItemEventListenerComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset EventsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEvents(builder, EventsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndISceneItemEventListenerComponent(builder);
	}

	public static void StartISceneItemEventListenerComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddEvents(FlatBufferBuilder builder, VectorOffset eventsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, eventsOffset.Value, 0);
	}

	public static VectorOffset CreateEventsVector(FlatBufferBuilder builder, Offset<ISceneItemEventConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEventsVectorBlock(FlatBufferBuilder builder, Offset<ISceneItemEventConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISceneItemEventConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEventsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISceneItemEventConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISceneItemEventConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEventsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISceneItemEventConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEventsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISceneItemEventListenerComponent> EndISceneItemEventListenerComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneItemEventListenerComponent>(builder.EndTable());
	}

	public ISceneItemEventListenerComponentT UnPack()
	{
		ISceneItemEventListenerComponentT sceneItemEventListenerComponentT = new ISceneItemEventListenerComponentT();
		UnPackTo(sceneItemEventListenerComponentT);
		return sceneItemEventListenerComponentT;
	}

	public void UnPackTo(ISceneItemEventListenerComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Events = new List<ISceneItemEventConfigT>();
		for (int i = 0; i < EventsLength; i++)
		{
			_o.Events.Add(Events(i).HasValue ? Events(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISceneItemEventListenerComponent> Pack(FlatBufferBuilder builder, ISceneItemEventListenerComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset eventsOffset = default;
		if (_o.Events != null)
		{
			Offset<ISceneItemEventConfig>[] array = new Offset<ISceneItemEventConfig>[_o.Events.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISceneItemEventConfig.Pack(builder, _o.Events[i]);
			}
			eventsOffset = CreateEventsVector(builder, array);
		}
		return CreateISceneItemEventListenerComponent(builder, _o.Disabled, eventsOffset, _o.NullMask);
	}
}
