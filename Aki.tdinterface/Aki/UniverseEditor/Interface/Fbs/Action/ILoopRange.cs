using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILoopRange : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string LeftMark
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

	public string RightMark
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILoopRange GetRootAsILoopRange(ByteBuffer _bb)
	{
		return GetRootAsILoopRange(_bb, default);
	}

	public static ILoopRange GetRootAsILoopRange(ByteBuffer _bb, ILoopRange obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILoopRange __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLeftMarkBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetLeftMarkArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public Span<byte> GetRightMarkBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetRightMarkArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ILoopRange> CreateILoopRange(FlatBufferBuilder builder, StringOffset LeftMarkOffset = default(StringOffset), StringOffset RightMarkOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRightMark(builder, RightMarkOffset);
		AddLeftMark(builder, LeftMarkOffset);
		return EndILoopRange(builder);
	}

	public static void StartILoopRange(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddLeftMark(FlatBufferBuilder builder, StringOffset leftMarkOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, leftMarkOffset.Value, 0);
	}

	public static void AddRightMark(FlatBufferBuilder builder, StringOffset rightMarkOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rightMarkOffset.Value, 0);
	}

	public static Offset<ILoopRange> EndILoopRange(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILoopRange>(builder.EndTable());
	}

	public ILoopRangeT UnPack()
	{
		ILoopRangeT loopRangeT = new ILoopRangeT();
		UnPackTo(loopRangeT);
		return loopRangeT;
	}

	public void UnPackTo(ILoopRangeT _o)
	{
		_o.LeftMark = LeftMark;
		_o.RightMark = RightMark;
	}

	public static Offset<ILoopRange> Pack(FlatBufferBuilder builder, ILoopRangeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset leftMarkOffset = ((_o.LeftMark == null) ? default(StringOffset) : builder.CreateString(_o.LeftMark));
		StringOffset rightMarkOffset = ((_o.RightMark == null) ? default(StringOffset) : builder.CreateString(_o.RightMark));
		return CreateILoopRange(builder, leftMarkOffset, rightMarkOffset);
	}
}
