using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IRunningConditionData : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RequestId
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

	public int ResultLength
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

	public static IRunningConditionData GetRootAsIRunningConditionData(ByteBuffer _bb)
	{
		return GetRootAsIRunningConditionData(_bb, default);
	}

	public static IRunningConditionData GetRootAsIRunningConditionData(ByteBuffer _bb, IRunningConditionData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRunningConditionData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public bool Result(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return false;
		}
		return __p.bb.Get(__p.__vector(num) + j) != 0;
	}

	public Span<bool> GetResultBytes()
	{
		return __p.__vector_as_span<bool>(6, 1);
	}

	public bool[] GetResultArray()
	{
		return __p.__vector_as_array<bool>(6);
	}

	public static Offset<IRunningConditionData> CreateIRunningConditionData(FlatBufferBuilder builder, int RequestId = 0, VectorOffset ResultOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddResult(builder, ResultOffset);
		AddRequestId(builder, RequestId);
		return EndIRunningConditionData(builder);
	}

	public static void StartIRunningConditionData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRequestId(FlatBufferBuilder builder, int requestId)
	{
		builder.AddInt(0, requestId, 0);
	}

	public static void AddResult(FlatBufferBuilder builder, VectorOffset resultOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, resultOffset.Value, 0);
	}

	public static VectorOffset CreateResultVector(FlatBufferBuilder builder, bool[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddBool(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateResultVectorBlock(FlatBufferBuilder builder, bool[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<bool>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResultVectorBlock(FlatBufferBuilder builder, ArraySegment<bool> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<bool>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResultVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<bool>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartResultVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static Offset<IRunningConditionData> EndIRunningConditionData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRunningConditionData>(builder.EndTable());
	}

	public IRunningConditionDataT UnPack()
	{
		IRunningConditionDataT runningConditionDataT = new IRunningConditionDataT();
		UnPackTo(runningConditionDataT);
		return runningConditionDataT;
	}

	public void UnPackTo(IRunningConditionDataT _o)
	{
		_o.RequestId = RequestId;
		_o.Result = new List<bool>();
		for (int i = 0; i < ResultLength; i++)
		{
			_o.Result.Add(Result(i));
		}
	}

	public static Offset<IRunningConditionData> Pack(FlatBufferBuilder builder, IRunningConditionDataT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset resultOffset = default;
		if (_o.Result != null)
		{
			bool[] data = _o.Result.ToArray();
			resultOffset = CreateResultVector(builder, data);
		}
		return CreateIRunningConditionData(builder, _o.RequestId, resultOffset);
	}
}
