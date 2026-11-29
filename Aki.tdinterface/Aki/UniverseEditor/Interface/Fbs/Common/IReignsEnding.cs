using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IReignsEnding : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsSuccess
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IReignsEndingCondition? Conditions
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IReignsEndingCondition).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CardId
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

	public int CardIdsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IReignsEnding GetRootAsIReignsEnding(ByteBuffer _bb)
	{
		return GetRootAsIReignsEnding(_bb, default);
	}

	public static IReignsEnding GetRootAsIReignsEnding(ByteBuffer _bb, IReignsEnding obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IReignsEnding __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int CardIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetCardIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetCardIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IReignsEnding> CreateIReignsEnding(FlatBufferBuilder builder, bool IsSuccess = false, Offset<IReignsEndingCondition> ConditionsOffset = default(Offset<IReignsEndingCondition>), int CardId = 0, VectorOffset CardIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCardIds(builder, CardIdsOffset);
		AddCardId(builder, CardId);
		AddConditions(builder, ConditionsOffset);
		AddIsSuccess(builder, IsSuccess);
		return EndIReignsEnding(builder);
	}

	public static void StartIReignsEnding(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddIsSuccess(FlatBufferBuilder builder, bool isSuccess)
	{
		builder.AddBool(0, isSuccess, false);
	}

	public static void AddConditions(FlatBufferBuilder builder, Offset<IReignsEndingCondition> conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionsOffset.Value, 0);
	}

	public static void AddCardId(FlatBufferBuilder builder, int cardId)
	{
		builder.AddInt(2, cardId, 0);
	}

	public static void AddCardIds(FlatBufferBuilder builder, VectorOffset cardIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, cardIdsOffset.Value, 0);
	}

	public static VectorOffset CreateCardIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCardIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCardIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCardIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCardIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IReignsEnding> EndIReignsEnding(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IReignsEnding>(builder.EndTable());
	}

	public IReignsEndingT UnPack()
	{
		IReignsEndingT reignsEndingT = new IReignsEndingT();
		UnPackTo(reignsEndingT);
		return reignsEndingT;
	}

	public void UnPackTo(IReignsEndingT _o)
	{
		_o.IsSuccess = IsSuccess;
		_o.Conditions = (Conditions.HasValue ? Conditions.Value.UnPack() : null);
		_o.CardId = CardId;
		_o.CardIds = new List<int>();
		for (int i = 0; i < CardIdsLength; i++)
		{
			_o.CardIds.Add(CardIds(i));
		}
	}

	public static Offset<IReignsEnding> Pack(FlatBufferBuilder builder, IReignsEndingT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IReignsEndingCondition> conditionsOffset = ((_o.Conditions == null) ? default(Offset<IReignsEndingCondition>) : IReignsEndingCondition.Pack(builder, _o.Conditions));
		VectorOffset cardIdsOffset = default;
		if (_o.CardIds != null)
		{
			int[] data = _o.CardIds.ToArray();
			cardIdsOffset = CreateCardIdsVector(builder, data);
		}
		return CreateIReignsEnding(builder, _o.IsSuccess, conditionsOffset, _o.CardId, cardIdsOffset);
	}
}
