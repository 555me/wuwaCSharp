using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimelineTrackControlComponent : IFlatbufferObject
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

	public int ControlGroupsLength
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

	public static ITimelineTrackControlComponent GetRootAsITimelineTrackControlComponent(ByteBuffer _bb)
	{
		return GetRootAsITimelineTrackControlComponent(_bb, default);
	}

	public static ITimelineTrackControlComponent GetRootAsITimelineTrackControlComponent(ByteBuffer _bb, ITimelineTrackControlComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimelineTrackControlComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITimelineControlGroup? ControlGroups(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ITimelineControlGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ITimelineTrackControlComponent> CreateITimelineTrackControlComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset ControlGroupsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddControlGroups(builder, ControlGroupsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndITimelineTrackControlComponent(builder);
	}

	public static void StartITimelineTrackControlComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddControlGroups(FlatBufferBuilder builder, VectorOffset controlGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, controlGroupsOffset.Value, 0);
	}

	public static VectorOffset CreateControlGroupsVector(FlatBufferBuilder builder, Offset<ITimelineControlGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateControlGroupsVectorBlock(FlatBufferBuilder builder, Offset<ITimelineControlGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITimelineControlGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateControlGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITimelineControlGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITimelineControlGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateControlGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITimelineControlGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartControlGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ITimelineTrackControlComponent> EndITimelineTrackControlComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimelineTrackControlComponent>(builder.EndTable());
	}

	public ITimelineTrackControlComponentT UnPack()
	{
		ITimelineTrackControlComponentT timelineTrackControlComponentT = new ITimelineTrackControlComponentT();
		UnPackTo(timelineTrackControlComponentT);
		return timelineTrackControlComponentT;
	}

	public void UnPackTo(ITimelineTrackControlComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.ControlGroups = new List<ITimelineControlGroupT>();
		for (int i = 0; i < ControlGroupsLength; i++)
		{
			_o.ControlGroups.Add(ControlGroups(i).HasValue ? ControlGroups(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ITimelineTrackControlComponent> Pack(FlatBufferBuilder builder, ITimelineTrackControlComponentT _o)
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
		VectorOffset controlGroupsOffset = default;
		if (_o.ControlGroups != null)
		{
			Offset<ITimelineControlGroup>[] array = new Offset<ITimelineControlGroup>[_o.ControlGroups.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITimelineControlGroup.Pack(builder, _o.ControlGroups[i]);
			}
			controlGroupsOffset = CreateControlGroupsVector(builder, array);
		}
		return CreateITimelineTrackControlComponent(builder, _o.Disabled, controlGroupsOffset, _o.NullMask);
	}
}
