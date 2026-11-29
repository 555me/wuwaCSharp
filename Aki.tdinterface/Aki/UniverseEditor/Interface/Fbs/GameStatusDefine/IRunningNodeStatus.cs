using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IRunningNodeStatus : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public int InstId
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

	public int Status
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ChildQuestStatus
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CurActionIdx
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EndActionIdx
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int OptionGuidsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ErrActionIdx
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public string CurActionGuid
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string EndActionGuid
	{
		get
		{
			int num = __p.__offset(22);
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
			int num = __p.__offset(24);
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

	public static IRunningNodeStatus GetRootAsIRunningNodeStatus(ByteBuffer _bb)
	{
		return GetRootAsIRunningNodeStatus(_bb, default);
	}

	public static IRunningNodeStatus GetRootAsIRunningNodeStatus(ByteBuffer _bb, IRunningNodeStatus obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRunningNodeStatus __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string OptionGuids(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetCurActionGuidBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetCurActionGuidArray()
	{
		return __p.__vector_as_array<byte>(20);
	}

	public Span<byte> GetEndActionGuidBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetEndActionGuidArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public static Offset<IRunningNodeStatus> CreateIRunningNodeStatus(FlatBufferBuilder builder, int Id = 0, int InstId = 0, int Status = 0, int ChildQuestStatus = 0, int CurActionIdx = 0, int EndActionIdx = 0, VectorOffset OptionGuidsOffset = default(VectorOffset), int ErrActionIdx = 0, StringOffset CurActionGuidOffset = default(StringOffset), StringOffset EndActionGuidOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddEndActionGuid(builder, EndActionGuidOffset);
		AddCurActionGuid(builder, CurActionGuidOffset);
		AddErrActionIdx(builder, ErrActionIdx);
		AddOptionGuids(builder, OptionGuidsOffset);
		AddEndActionIdx(builder, EndActionIdx);
		AddCurActionIdx(builder, CurActionIdx);
		AddChildQuestStatus(builder, ChildQuestStatus);
		AddStatus(builder, Status);
		AddInstId(builder, InstId);
		AddId(builder, Id);
		AddNullMask(builder, NullMask);
		return EndIRunningNodeStatus(builder);
	}

	public static void StartIRunningNodeStatus(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddInstId(FlatBufferBuilder builder, int instId)
	{
		builder.AddInt(1, instId, 0);
	}

	public static void AddStatus(FlatBufferBuilder builder, int status)
	{
		builder.AddInt(2, status, 0);
	}

	public static void AddChildQuestStatus(FlatBufferBuilder builder, int childQuestStatus)
	{
		builder.AddInt(3, childQuestStatus, 0);
	}

	public static void AddCurActionIdx(FlatBufferBuilder builder, int curActionIdx)
	{
		builder.AddInt(4, curActionIdx, 0);
	}

	public static void AddEndActionIdx(FlatBufferBuilder builder, int endActionIdx)
	{
		builder.AddInt(5, endActionIdx, 0);
	}

	public static void AddOptionGuids(FlatBufferBuilder builder, VectorOffset optionGuidsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, optionGuidsOffset.Value, 0);
	}

	public static VectorOffset CreateOptionGuidsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionGuidsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionGuidsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOptionGuidsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOptionGuidsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddErrActionIdx(FlatBufferBuilder builder, int errActionIdx)
	{
		builder.AddInt(7, errActionIdx, 0);
	}

	public static void AddCurActionGuid(FlatBufferBuilder builder, StringOffset curActionGuidOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, curActionGuidOffset.Value, 0);
	}

	public static void AddEndActionGuid(FlatBufferBuilder builder, StringOffset endActionGuidOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, endActionGuidOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<IRunningNodeStatus> EndIRunningNodeStatus(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRunningNodeStatus>(builder.EndTable());
	}

	public IRunningNodeStatusT UnPack()
	{
		IRunningNodeStatusT runningNodeStatusT = new IRunningNodeStatusT();
		UnPackTo(runningNodeStatusT);
		return runningNodeStatusT;
	}

	public void UnPackTo(IRunningNodeStatusT _o)
	{
		_o.Id = Id;
		_o.InstId = InstId;
		_o.Status = Status;
		_o.ChildQuestStatus = ChildQuestStatus;
		_o.CurActionIdx = CurActionIdx;
		_o.EndActionIdx = EndActionIdx;
		_o.OptionGuids = new List<string>();
		for (int i = 0; i < OptionGuidsLength; i++)
		{
			_o.OptionGuids.Add(OptionGuids(i));
		}
		_o.ErrActionIdx = ErrActionIdx;
		_o.CurActionGuid = CurActionGuid;
		_o.EndActionGuid = EndActionGuid;
		_o.NullMask = NullMask;
	}

	public static Offset<IRunningNodeStatus> Pack(FlatBufferBuilder builder, IRunningNodeStatusT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset optionGuidsOffset = default;
		if (_o.OptionGuids != null)
		{
			StringOffset[] array = new StringOffset[_o.OptionGuids.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.OptionGuids[i]);
			}
			optionGuidsOffset = CreateOptionGuidsVector(builder, array);
		}
		StringOffset curActionGuidOffset = ((_o.CurActionGuid == null) ? default(StringOffset) : builder.CreateString(_o.CurActionGuid));
		StringOffset endActionGuidOffset = ((_o.EndActionGuid == null) ? default(StringOffset) : builder.CreateString(_o.EndActionGuid));
		return CreateIRunningNodeStatus(builder, _o.Id, _o.InstId, _o.Status, _o.ChildQuestStatus, _o.CurActionIdx, _o.EndActionIdx, optionGuidsOffset, _o.ErrActionIdx, curActionGuidOffset, endActionGuidOffset, _o.NullMask);
	}
}
