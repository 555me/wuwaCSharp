using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineTrack : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FramesLength
	{
		get
		{
			int num = __p.__offset(4);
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

	public static IShowTimelineTrack GetRootAsIShowTimelineTrack(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineTrack(_bb, default);
	}

	public static IShowTimelineTrack GetRootAsIShowTimelineTrack(ByteBuffer _bb, IShowTimelineTrack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineTrack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IShowTimelineFrame? Frames(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IShowTimelineFrame).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IShowTimelineTrack> CreateIShowTimelineTrack(FlatBufferBuilder builder, VectorOffset FramesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddFrames(builder, FramesOffset);
		return EndIShowTimelineTrack(builder);
	}

	public static void StartIShowTimelineTrack(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddFrames(FlatBufferBuilder builder, VectorOffset framesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, framesOffset.Value, 0);
	}

	public static VectorOffset CreateFramesVector(FlatBufferBuilder builder, Offset<IShowTimelineFrame>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFramesVectorBlock(FlatBufferBuilder builder, Offset<IShowTimelineFrame>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IShowTimelineFrame>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFramesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IShowTimelineFrame>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IShowTimelineFrame>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFramesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IShowTimelineFrame>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFramesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IShowTimelineTrack> EndIShowTimelineTrack(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IShowTimelineTrack>(builder.EndTable());
	}

	public IShowTimelineTrackT UnPack()
	{
		IShowTimelineTrackT showTimelineTrackT = new IShowTimelineTrackT();
		UnPackTo(showTimelineTrackT);
		return showTimelineTrackT;
	}

	public void UnPackTo(IShowTimelineTrackT _o)
	{
		_o.Frames = new List<IShowTimelineFrameT>();
		for (int i = 0; i < FramesLength; i++)
		{
			_o.Frames.Add(Frames(i).HasValue ? Frames(i).Value.UnPack() : null);
		}
	}

	public static Offset<IShowTimelineTrack> Pack(FlatBufferBuilder builder, IShowTimelineTrackT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset framesOffset = default;
		if (_o.Frames != null)
		{
			Offset<IShowTimelineFrame>[] array = new Offset<IShowTimelineFrame>[_o.Frames.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IShowTimelineFrame.Pack(builder, _o.Frames[i]);
			}
			framesOffset = CreateFramesVector(builder, array);
		}
		return CreateIShowTimelineTrack(builder, framesOffset);
	}
}
