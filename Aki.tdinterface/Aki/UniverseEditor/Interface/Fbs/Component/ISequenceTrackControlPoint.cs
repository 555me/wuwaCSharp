using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISequenceTrackControlPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Mark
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISequenceTrackControlPoint GetRootAsISequenceTrackControlPoint(ByteBuffer _bb)
	{
		return GetRootAsISequenceTrackControlPoint(_bb, default);
	}

	public static ISequenceTrackControlPoint GetRootAsISequenceTrackControlPoint(ByteBuffer _bb, ISequenceTrackControlPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISequenceTrackControlPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMarkBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetMarkArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public static Offset<ISequenceTrackControlPoint> CreateISequenceTrackControlPoint(FlatBufferBuilder builder, StringOffset MarkOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddMark(builder, MarkOffset);
		return EndISequenceTrackControlPoint(builder);
	}

	public static void StartISequenceTrackControlPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddMark(FlatBufferBuilder builder, StringOffset markOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, markOffset.Value, 0);
	}

	public static Offset<ISequenceTrackControlPoint> EndISequenceTrackControlPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISequenceTrackControlPoint>(builder.EndTable());
	}

	public ISequenceTrackControlPointT UnPack()
	{
		ISequenceTrackControlPointT sequenceTrackControlPointT = new ISequenceTrackControlPointT();
		UnPackTo(sequenceTrackControlPointT);
		return sequenceTrackControlPointT;
	}

	public void UnPackTo(ISequenceTrackControlPointT _o)
	{
		_o.Mark = Mark;
	}

	public static Offset<ISequenceTrackControlPoint> Pack(FlatBufferBuilder builder, ISequenceTrackControlPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset markOffset = ((_o.Mark == null) ? default(StringOffset) : builder.CreateString(_o.Mark));
		return CreateISequenceTrackControlPoint(builder, markOffset);
	}
}
