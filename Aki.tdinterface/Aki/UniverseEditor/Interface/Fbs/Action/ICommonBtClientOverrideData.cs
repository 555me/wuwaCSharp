using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICommonBtClientOverrideData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TaskId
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

	public string Data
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

	public static ICommonBtClientOverrideData GetRootAsICommonBtClientOverrideData(ByteBuffer _bb)
	{
		return GetRootAsICommonBtClientOverrideData(_bb, default);
	}

	public static ICommonBtClientOverrideData GetRootAsICommonBtClientOverrideData(ByteBuffer _bb, ICommonBtClientOverrideData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICommonBtClientOverrideData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetDataBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetDataArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ICommonBtClientOverrideData> CreateICommonBtClientOverrideData(FlatBufferBuilder builder, int TaskId = 0, StringOffset DataOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddData(builder, DataOffset);
		AddTaskId(builder, TaskId);
		return EndICommonBtClientOverrideData(builder);
	}

	public static void StartICommonBtClientOverrideData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTaskId(FlatBufferBuilder builder, int taskId)
	{
		builder.AddInt(0, taskId, 0);
	}

	public static void AddData(FlatBufferBuilder builder, StringOffset dataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, dataOffset.Value, 0);
	}

	public static Offset<ICommonBtClientOverrideData> EndICommonBtClientOverrideData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICommonBtClientOverrideData>(builder.EndTable());
	}

	public ICommonBtClientOverrideDataT UnPack()
	{
		ICommonBtClientOverrideDataT commonBtClientOverrideDataT = new ICommonBtClientOverrideDataT();
		UnPackTo(commonBtClientOverrideDataT);
		return commonBtClientOverrideDataT;
	}

	public void UnPackTo(ICommonBtClientOverrideDataT _o)
	{
		_o.TaskId = TaskId;
		_o.Data = Data;
	}

	public static Offset<ICommonBtClientOverrideData> Pack(FlatBufferBuilder builder, ICommonBtClientOverrideDataT _o)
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
		StringOffset dataOffset = ((_o.Data == null) ? default(StringOffset) : builder.CreateString(_o.Data));
		return CreateICommonBtClientOverrideData(builder, _o.TaskId, dataOffset);
	}
}
