using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IReasoningQuestionConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int QuestionId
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

	public int ResultConfigsLength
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

	public static IReasoningQuestionConfig GetRootAsIReasoningQuestionConfig(ByteBuffer _bb)
	{
		return GetRootAsIReasoningQuestionConfig(_bb, default);
	}

	public static IReasoningQuestionConfig GetRootAsIReasoningQuestionConfig(ByteBuffer _bb, IReasoningQuestionConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReasoningQuestionConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IReasoningResultConfig? ResultConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IReasoningResultConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IReasoningQuestionConfig> CreateIReasoningQuestionConfig(FlatBufferBuilder builder, int QuestionId = 0, VectorOffset ResultConfigsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddResultConfigs(builder, ResultConfigsOffset);
		AddQuestionId(builder, QuestionId);
		return EndIReasoningQuestionConfig(builder);
	}

	public static void StartIReasoningQuestionConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddQuestionId(FlatBufferBuilder builder, int questionId)
	{
		builder.AddInt(0, questionId, 0);
	}

	public static void AddResultConfigs(FlatBufferBuilder builder, VectorOffset resultConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, resultConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateResultConfigsVector(FlatBufferBuilder builder, Offset<IReasoningResultConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateResultConfigsVectorBlock(FlatBufferBuilder builder, Offset<IReasoningResultConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IReasoningResultConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResultConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IReasoningResultConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IReasoningResultConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateResultConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IReasoningResultConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartResultConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IReasoningQuestionConfig> EndIReasoningQuestionConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReasoningQuestionConfig>(builder.EndTable());
	}

	public IReasoningQuestionConfigT UnPack()
	{
		IReasoningQuestionConfigT reasoningQuestionConfigT = new IReasoningQuestionConfigT();
		UnPackTo(reasoningQuestionConfigT);
		return reasoningQuestionConfigT;
	}

	public void UnPackTo(IReasoningQuestionConfigT _o)
	{
		_o.QuestionId = QuestionId;
		_o.ResultConfigs = new List<IReasoningResultConfigT>();
		for (int i = 0; i < ResultConfigsLength; i++)
		{
			_o.ResultConfigs.Add(ResultConfigs(i).HasValue ? ResultConfigs(i).Value.UnPack() : null);
		}
	}

	public static Offset<IReasoningQuestionConfig> Pack(FlatBufferBuilder builder, IReasoningQuestionConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset resultConfigsOffset = default;
		if (_o.ResultConfigs != null)
		{
			Offset<IReasoningResultConfig>[] array = new Offset<IReasoningResultConfig>[_o.ResultConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IReasoningResultConfig.Pack(builder, _o.ResultConfigs[i]);
			}
			resultConfigsOffset = CreateResultConfigsVector(builder, array);
		}
		return CreateIReasoningQuestionConfig(builder, _o.QuestionId, resultConfigsOffset);
	}
}
