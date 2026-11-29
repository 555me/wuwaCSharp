using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILiftFloorSeqMark : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Floor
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

	public string Mark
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

	public static ILiftFloorSeqMark GetRootAsILiftFloorSeqMark(ByteBuffer _bb)
	{
		return GetRootAsILiftFloorSeqMark(_bb, default);
	}

	public static ILiftFloorSeqMark GetRootAsILiftFloorSeqMark(ByteBuffer _bb, ILiftFloorSeqMark obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiftFloorSeqMark __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMarkBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMarkArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ILiftFloorSeqMark> CreateILiftFloorSeqMark(FlatBufferBuilder builder, int Floor = 0, StringOffset MarkOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMark(builder, MarkOffset);
		AddFloor(builder, Floor);
		return EndILiftFloorSeqMark(builder);
	}

	public static void StartILiftFloorSeqMark(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFloor(FlatBufferBuilder builder, int floor)
	{
		builder.AddInt(0, floor, 0);
	}

	public static void AddMark(FlatBufferBuilder builder, StringOffset markOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, markOffset.Value, 0);
	}

	public static Offset<ILiftFloorSeqMark> EndILiftFloorSeqMark(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiftFloorSeqMark>(builder.EndTable());
	}

	public ILiftFloorSeqMarkT UnPack()
	{
		ILiftFloorSeqMarkT liftFloorSeqMarkT = new ILiftFloorSeqMarkT();
		UnPackTo(liftFloorSeqMarkT);
		return liftFloorSeqMarkT;
	}

	public void UnPackTo(ILiftFloorSeqMarkT _o)
	{
		_o.Floor = Floor;
		_o.Mark = Mark;
	}

	public static Offset<ILiftFloorSeqMark> Pack(FlatBufferBuilder builder, ILiftFloorSeqMarkT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset markOffset = ((_o.Mark == null) ? default(StringOffset) : builder.CreateString(_o.Mark));
		return CreateILiftFloorSeqMark(builder, _o.Floor, markOffset);
	}
}
