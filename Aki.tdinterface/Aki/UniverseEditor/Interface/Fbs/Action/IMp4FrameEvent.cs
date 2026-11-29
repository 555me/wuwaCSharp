using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMp4FrameEvent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Second
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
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

	public static IMp4FrameEvent GetRootAsIMp4FrameEvent(ByteBuffer _bb)
	{
		return GetRootAsIMp4FrameEvent(_bb, default);
	}

	public static IMp4FrameEvent GetRootAsIMp4FrameEvent(ByteBuffer _bb, IMp4FrameEvent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMp4FrameEvent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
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

	public static Offset<IMp4FrameEvent> CreateIMp4FrameEvent(FlatBufferBuilder builder, float Second = 0f, VectorOffset EventActionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEventActions(builder, EventActionsOffset);
		AddSecond(builder, Second);
		return EndIMp4FrameEvent(builder);
	}

	public static void StartIMp4FrameEvent(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSecond(FlatBufferBuilder builder, float second)
	{
		builder.AddFloat(0, second, 0.0);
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

	public static Offset<IMp4FrameEvent> EndIMp4FrameEvent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMp4FrameEvent>(builder.EndTable());
	}

	public IMp4FrameEventT UnPack()
	{
		IMp4FrameEventT mp4FrameEventT = new IMp4FrameEventT();
		UnPackTo(mp4FrameEventT);
		return mp4FrameEventT;
	}

	public void UnPackTo(IMp4FrameEventT _o)
	{
		_o.Second = Second;
		_o.EventActions = new List<IActionInfoT>();
		for (int i = 0; i < EventActionsLength; i++)
		{
			_o.EventActions.Add(EventActions(i).HasValue ? EventActions(i).Value.UnPack() : null);
		}
	}

	public static Offset<IMp4FrameEvent> Pack(FlatBufferBuilder builder, IMp4FrameEventT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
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
		return CreateIMp4FrameEvent(builder, _o.Second, eventActionsOffset);
	}
}
