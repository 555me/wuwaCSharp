using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimelineControlGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string TidContent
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

	public float SegmentTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int ControlConfigsTypeLength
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

	public int ControlConfigsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ControlPointEventsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string Description
	{
		get
		{
			int num = __p.__offset(16);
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
			int num = __p.__offset(18);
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

	public static ITimelineControlGroup GetRootAsITimelineControlGroup(ByteBuffer _bb)
	{
		return GetRootAsITimelineControlGroup(_bb, default);
	}

	public static ITimelineControlGroup GetRootAsITimelineControlGroup(ByteBuffer _bb, ITimelineControlGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimelineControlGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTidContentBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetTidContentArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTimelineTrackControlConfig ControlConfigsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TTimelineTrackControlConfig.NONE;
		}
		return (TTimelineTrackControlConfig)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TTimelineTrackControlConfig> GetControlConfigsTypeBytes()
	{
		return __p.__vector_as_span<TTimelineTrackControlConfig>(10, 1);
	}

	public TTimelineTrackControlConfig[] GetControlConfigsTypeArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TTimelineTrackControlConfig[] array = new TTimelineTrackControlConfig[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TTimelineTrackControlConfig)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? ControlConfigs<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public IControlPointEventConfig? ControlPointEvents(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IControlPointEventConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetDescriptionBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetDescriptionArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public static Offset<ITimelineControlGroup> CreateITimelineControlGroup(FlatBufferBuilder builder, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), StringOffset TidContentOffset = default(StringOffset), float SegmentTime = 0f, VectorOffset ControlConfigs_typeOffset = default(VectorOffset), VectorOffset ControlConfigsOffset = default(VectorOffset), VectorOffset ControlPointEventsOffset = default(VectorOffset), StringOffset DescriptionOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddDescription(builder, DescriptionOffset);
		AddControlPointEvents(builder, ControlPointEventsOffset);
		AddControlConfigs(builder, ControlConfigsOffset);
		AddControlConfigsType(builder, ControlConfigs_typeOffset);
		AddSegmentTime(builder, SegmentTime);
		AddTidContent(builder, TidContentOffset);
		AddCondition(builder, ConditionOffset);
		AddNullMask(builder, NullMask);
		return EndITimelineControlGroup(builder);
	}

	public static void StartITimelineControlGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionOffset.Value, 0);
	}

	public static void AddTidContent(FlatBufferBuilder builder, StringOffset tidContentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tidContentOffset.Value, 0);
	}

	public static void AddSegmentTime(FlatBufferBuilder builder, float segmentTime)
	{
		builder.AddFloat(2, segmentTime, 0.0);
	}

	public static void AddControlConfigsType(FlatBufferBuilder builder, VectorOffset controlConfigsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, controlConfigsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateControlConfigsTypeVector(FlatBufferBuilder builder, TTimelineTrackControlConfig[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateControlConfigsTypeVectorBlock(FlatBufferBuilder builder, TTimelineTrackControlConfig[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TTimelineTrackControlConfig>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateControlConfigsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TTimelineTrackControlConfig> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TTimelineTrackControlConfig>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateControlConfigsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TTimelineTrackControlConfig>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartControlConfigsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddControlConfigs(FlatBufferBuilder builder, VectorOffset controlConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, controlConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateControlConfigsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateControlConfigsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateControlConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateControlConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartControlConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddControlPointEvents(FlatBufferBuilder builder, VectorOffset controlPointEventsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, controlPointEventsOffset.Value, 0);
	}

	public static VectorOffset CreateControlPointEventsVector(FlatBufferBuilder builder, Offset<IControlPointEventConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateControlPointEventsVectorBlock(FlatBufferBuilder builder, Offset<IControlPointEventConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IControlPointEventConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateControlPointEventsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IControlPointEventConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IControlPointEventConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateControlPointEventsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IControlPointEventConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartControlPointEventsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDescription(FlatBufferBuilder builder, StringOffset descriptionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, descriptionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ITimelineControlGroup> EndITimelineControlGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimelineControlGroup>(builder.EndTable());
	}

	public ITimelineControlGroupT UnPack()
	{
		ITimelineControlGroupT timelineControlGroupT = new ITimelineControlGroupT();
		UnPackTo(timelineControlGroupT);
		return timelineControlGroupT;
	}

	public void UnPackTo(ITimelineControlGroupT _o)
	{
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.TidContent = TidContent;
		_o.SegmentTime = SegmentTime;
		_o.ControlConfigs = new List<TTimelineTrackControlConfigUnion>();
		for (int i = 0; i < ControlConfigsLength; i++)
		{
			TTimelineTrackControlConfigUnion tTimelineTrackControlConfigUnion = new TTimelineTrackControlConfigUnion();
			tTimelineTrackControlConfigUnion.Type = ControlConfigsType(i);
			switch (ControlConfigsType(i))
			{
			case TTimelineTrackControlConfig.IEntityTrackControl:
				tTimelineTrackControlConfigUnion.Value = (this.ControlConfigs<IEntityTrackControl>(i).HasValue ? this.ControlConfigs<IEntityTrackControl>(i).Value.UnPack() : null);
				break;
			case TTimelineTrackControlConfig.ISequenceTrackControl:
				tTimelineTrackControlConfigUnion.Value = (this.ControlConfigs<ISequenceTrackControl>(i).HasValue ? this.ControlConfigs<ISequenceTrackControl>(i).Value.UnPack() : null);
				break;
			}
			_o.ControlConfigs.Add(tTimelineTrackControlConfigUnion);
		}
		_o.ControlPointEvents = new List<IControlPointEventConfigT>();
		for (int j = 0; j < ControlPointEventsLength; j++)
		{
			_o.ControlPointEvents.Add(ControlPointEvents(j).HasValue ? ControlPointEvents(j).Value.UnPack() : null);
		}
		_o.Description = Description;
		_o.NullMask = NullMask;
	}

	public static Offset<ITimelineControlGroup> Pack(FlatBufferBuilder builder, ITimelineControlGroupT _o)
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
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		StringOffset tidContentOffset = ((_o.TidContent == null) ? default(StringOffset) : builder.CreateString(_o.TidContent));
		VectorOffset controlConfigs_typeOffset = default;
		if (_o.ControlConfigs != null)
		{
			TTimelineTrackControlConfig[] array = new TTimelineTrackControlConfig[_o.ControlConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.ControlConfigs[i].Type;
			}
			controlConfigs_typeOffset = CreateControlConfigsTypeVector(builder, array);
		}
		VectorOffset controlConfigsOffset = default;
		if (_o.ControlConfigs != null)
		{
			int[] array2 = new int[_o.ControlConfigs.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TTimelineTrackControlConfigUnion.Pack(builder, _o.ControlConfigs[j]);
			}
			controlConfigsOffset = CreateControlConfigsVector(builder, array2);
		}
		VectorOffset controlPointEventsOffset = default;
		if (_o.ControlPointEvents != null)
		{
			Offset<IControlPointEventConfig>[] array3 = new Offset<IControlPointEventConfig>[_o.ControlPointEvents.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IControlPointEventConfig.Pack(builder, _o.ControlPointEvents[k]);
			}
			controlPointEventsOffset = CreateControlPointEventsVector(builder, array3);
		}
		StringOffset descriptionOffset = ((_o.Description == null) ? default(StringOffset) : builder.CreateString(_o.Description));
		return CreateITimelineControlGroup(builder, conditionOffset, tidContentOffset, _o.SegmentTime, controlConfigs_typeOffset, controlConfigsOffset, controlPointEventsOffset, descriptionOffset, _o.NullMask);
	}
}
