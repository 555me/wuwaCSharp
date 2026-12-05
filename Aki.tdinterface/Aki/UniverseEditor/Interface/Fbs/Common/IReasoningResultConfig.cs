using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IReasoningResultConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ClueCombinationLength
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

	public int ReasoningStateIdLength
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

	public int ResultDescLength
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

	public int NextQuestionId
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

	public int CaseProgressId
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

	public int EndingId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IReasoningResultConfig GetRootAsIReasoningResultConfig(ByteBuffer _bb)
	{
		return GetRootAsIReasoningResultConfig(_bb, default);
	}

	public static IReasoningResultConfig GetRootAsIReasoningResultConfig(ByteBuffer _bb, IReasoningResultConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReasoningResultConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ClueCombination(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetClueCombinationBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetClueCombinationArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public string ReasoningStateId(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public string ResultDesc(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IReasoningResultConfig> CreateIReasoningResultConfig(FlatBufferBuilder builder, VectorOffset ClueCombinationOffset = default(VectorOffset), VectorOffset ReasoningStateIdOffset = default(VectorOffset), VectorOffset ResultDescOffset = default(VectorOffset), int NextQuestionId = 0, int CaseProgressId = 0, int EndingId = 0, byte NullMask = 0)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddEndingId(builder, EndingId);
		AddCaseProgressId(builder, CaseProgressId);
		AddNextQuestionId(builder, NextQuestionId);
		AddResultDesc(builder, ResultDescOffset);
		AddReasoningStateId(builder, ReasoningStateIdOffset);
		AddClueCombination(builder, ClueCombinationOffset);
		AddNullMask(builder, NullMask);
		return EndIReasoningResultConfig(builder);
	}

	public static void StartIReasoningResultConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddClueCombination(FlatBufferBuilder builder, VectorOffset clueCombinationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, clueCombinationOffset.Value, 0);
	}

	public static VectorOffset CreateClueCombinationVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateClueCombinationVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClueCombinationVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateClueCombinationVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartClueCombinationVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddReasoningStateId(FlatBufferBuilder builder, VectorOffset reasoningStateIdOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, reasoningStateIdOffset.Value, 0);
	}

	public static VectorOffset CreateReasoningStateIdVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateReasoningStateIdVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReasoningStateIdVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateReasoningStateIdVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartReasoningStateIdVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddResultDesc(FlatBufferBuilder builder, VectorOffset resultDescOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, resultDescOffset.Value, 0);
	}

	public static VectorOffset CreateResultDescVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateResultDescVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResultDescVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResultDescVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartResultDescVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNextQuestionId(FlatBufferBuilder builder, int nextQuestionId)
	{
		builder.AddInt(3, nextQuestionId, 0);
	}

	public static void AddCaseProgressId(FlatBufferBuilder builder, int caseProgressId)
	{
		builder.AddInt(4, caseProgressId, 0);
	}

	public static void AddEndingId(FlatBufferBuilder builder, int endingId)
	{
		builder.AddInt(5, endingId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IReasoningResultConfig> EndIReasoningResultConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReasoningResultConfig>(builder.EndTable());
	}

	public IReasoningResultConfigT UnPack()
	{
		IReasoningResultConfigT reasoningResultConfigT = new IReasoningResultConfigT();
		UnPackTo(reasoningResultConfigT);
		return reasoningResultConfigT;
	}

	public void UnPackTo(IReasoningResultConfigT _o)
	{
		_o.ClueCombination = new List<int>();
		for (int i = 0; i < ClueCombinationLength; i++)
		{
			_o.ClueCombination.Add(ClueCombination(i));
		}
		_o.ReasoningStateId = new List<string>();
		for (int j = 0; j < ReasoningStateIdLength; j++)
		{
			_o.ReasoningStateId.Add(ReasoningStateId(j));
		}
		_o.ResultDesc = new List<string>();
		for (int k = 0; k < ResultDescLength; k++)
		{
			_o.ResultDesc.Add(ResultDesc(k));
		}
		_o.NextQuestionId = NextQuestionId;
		_o.CaseProgressId = CaseProgressId;
		_o.EndingId = EndingId;
		_o.NullMask = NullMask;
	}

	public static Offset<IReasoningResultConfig> Pack(FlatBufferBuilder builder, IReasoningResultConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset clueCombinationOffset = default;
		if (_o.ClueCombination != null)
		{
			int[] data = _o.ClueCombination.ToArray();
			clueCombinationOffset = CreateClueCombinationVector(builder, data);
		}
		VectorOffset reasoningStateIdOffset = default;
		if (_o.ReasoningStateId != null)
		{
			StringOffset[] array = new StringOffset[_o.ReasoningStateId.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.ReasoningStateId[i]);
			}
			reasoningStateIdOffset = CreateReasoningStateIdVector(builder, array);
		}
		VectorOffset resultDescOffset = default;
		if (_o.ResultDesc != null)
		{
			StringOffset[] array2 = new StringOffset[_o.ResultDesc.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = builder.CreateString(_o.ResultDesc[j]);
			}
			resultDescOffset = CreateResultDescVector(builder, array2);
		}
		return CreateIReasoningResultConfig(builder, clueCombinationOffset, reasoningStateIdOffset, resultDescOffset, _o.NextQuestionId, _o.CaseProgressId, _o.EndingId, _o.NullMask);
	}
}
