using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineFrame : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Frame
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int FrameInterval
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EntriesTypeLength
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

	public int EntriesLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IShowTimelineFrame GetRootAsIShowTimelineFrame(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineFrame(_bb, default);
	}

	public static IShowTimelineFrame GetRootAsIShowTimelineFrame(ByteBuffer _bb, IShowTimelineFrame obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineFrame __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TShowTimeline EntriesType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TShowTimeline.NONE;
		}
		return (TShowTimeline)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TShowTimeline> GetEntriesTypeBytes()
	{
		return __p.__vector_as_span<TShowTimeline>(8, 1);
	}

	public TShowTimeline[] GetEntriesTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TShowTimeline[] array = new TShowTimeline[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TShowTimeline)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? Entries<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IShowTimelineFrame> CreateIShowTimelineFrame(FlatBufferBuilder builder, int Frame = 0, int FrameInterval = 0, VectorOffset Entries_typeOffset = default(VectorOffset), VectorOffset EntriesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddEntries(builder, EntriesOffset);
		AddEntriesType(builder, Entries_typeOffset);
		AddFrameInterval(builder, FrameInterval);
		AddFrame(builder, Frame);
		AddNullMask(builder, NullMask);
		return EndIShowTimelineFrame(builder);
	}

	public static void StartIShowTimelineFrame(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddFrame(FlatBufferBuilder builder, int frame)
	{
		builder.AddInt(0, frame, 0);
	}

	public static void AddFrameInterval(FlatBufferBuilder builder, int frameInterval)
	{
		builder.AddInt(1, frameInterval, 0);
	}

	public static void AddEntriesType(FlatBufferBuilder builder, VectorOffset entriesTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, entriesTypeOffset.Value, 0);
	}

	public static VectorOffset CreateEntriesTypeVector(FlatBufferBuilder builder, TShowTimeline[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntriesTypeVectorBlock(FlatBufferBuilder builder, TShowTimeline[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TShowTimeline>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntriesTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TShowTimeline> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TShowTimeline>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntriesTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TShowTimeline>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntriesTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddEntries(FlatBufferBuilder builder, VectorOffset entriesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, entriesOffset.Value, 0);
	}

	public static VectorOffset CreateEntriesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntriesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntriesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntriesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntriesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IShowTimelineFrame> EndIShowTimelineFrame(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTimelineFrame>(builder.EndTable());
	}

	public IShowTimelineFrameT UnPack()
	{
		IShowTimelineFrameT showTimelineFrameT = new IShowTimelineFrameT();
		UnPackTo(showTimelineFrameT);
		return showTimelineFrameT;
	}

	public void UnPackTo(IShowTimelineFrameT _o)
	{
		_o.Frame = Frame;
		_o.FrameInterval = FrameInterval;
		_o.Entries = new List<TShowTimelineUnion>();
		for (int i = 0; i < EntriesLength; i++)
		{
			TShowTimelineUnion tShowTimelineUnion = new TShowTimelineUnion();
			tShowTimelineUnion.Type = EntriesType(i);
			switch (EntriesType(i))
			{
			case TShowTimeline.IShowTimelineAction:
				tShowTimelineUnion.Value = (this.Entries<IShowTimelineAction>(i).HasValue ? this.Entries<IShowTimelineAction>(i).Value.UnPack() : null);
				break;
			case TShowTimeline.IShowTimelineBuff:
				tShowTimelineUnion.Value = (this.Entries<IShowTimelineBuff>(i).HasValue ? this.Entries<IShowTimelineBuff>(i).Value.UnPack() : null);
				break;
			case TShowTimeline.IShowTimelineCheckpoint:
				tShowTimelineUnion.Value = (this.Entries<IShowTimelineCheckpoint>(i).HasValue ? this.Entries<IShowTimelineCheckpoint>(i).Value.UnPack() : null);
				break;
			case TShowTimeline.IShowTimelineGuide:
				tShowTimelineUnion.Value = (this.Entries<IShowTimelineGuide>(i).HasValue ? this.Entries<IShowTimelineGuide>(i).Value.UnPack() : null);
				break;
			case TShowTimeline.IShowTimelineInput:
				tShowTimelineUnion.Value = (this.Entries<IShowTimelineInput>(i).HasValue ? this.Entries<IShowTimelineInput>(i).Value.UnPack() : null);
				break;
			}
			_o.Entries.Add(tShowTimelineUnion);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IShowTimelineFrame> Pack(FlatBufferBuilder builder, IShowTimelineFrameT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entries_typeOffset = default;
		if (_o.Entries != null)
		{
			TShowTimeline[] array = new TShowTimeline[_o.Entries.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Entries[i].Type;
			}
			entries_typeOffset = CreateEntriesTypeVector(builder, array);
		}
		VectorOffset entriesOffset = default;
		if (_o.Entries != null)
		{
			int[] array2 = new int[_o.Entries.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TShowTimelineUnion.Pack(builder, _o.Entries[j]);
			}
			entriesOffset = CreateEntriesVector(builder, array2);
		}
		return CreateIShowTimelineFrame(builder, _o.Frame, _o.FrameInterval, entries_typeOffset, entriesOffset, _o.NullMask);
	}
}
