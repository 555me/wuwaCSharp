using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct ICompareVarConditionInQuestFailed : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConditionCount Count
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConditionCount.All;
			}
			return (EConditionCount)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ConditionsLength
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

	public static ICompareVarConditionInQuestFailed GetRootAsICompareVarConditionInQuestFailed(ByteBuffer _bb)
	{
		return GetRootAsICompareVarConditionInQuestFailed(_bb, default);
	}

	public static ICompareVarConditionInQuestFailed GetRootAsICompareVarConditionInQuestFailed(ByteBuffer _bb, ICompareVarConditionInQuestFailed obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareVarConditionInQuestFailed __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICompareVarInChildQuest? Conditions(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ICompareVarInChildQuest).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ICompareVarConditionInQuestFailed> CreateICompareVarConditionInQuestFailed(FlatBufferBuilder builder, EConditionCount Count = EConditionCount.All, VectorOffset ConditionsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddConditions(builder, ConditionsOffset);
		AddCount(builder, Count);
		return EndICompareVarConditionInQuestFailed(builder);
	}

	public static void StartICompareVarConditionInQuestFailed(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddCount(FlatBufferBuilder builder, EConditionCount count)
	{
		builder.AddByte(0, (byte)count, (byte)0);
	}

	public static void AddConditions(FlatBufferBuilder builder, VectorOffset conditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionsOffset.Value, 0);
	}

	public static VectorOffset CreateConditionsVector(FlatBufferBuilder builder, Offset<ICompareVarInChildQuest>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, Offset<ICompareVarInChildQuest>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICompareVarInChildQuest>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICompareVarInChildQuest>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICompareVarInChildQuest>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICompareVarInChildQuest>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICompareVarConditionInQuestFailed> EndICompareVarConditionInQuestFailed(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareVarConditionInQuestFailed>(builder.EndTable());
	}

	public ICompareVarConditionInQuestFailedT UnPack()
	{
		ICompareVarConditionInQuestFailedT compareVarConditionInQuestFailedT = new ICompareVarConditionInQuestFailedT();
		UnPackTo(compareVarConditionInQuestFailedT);
		return compareVarConditionInQuestFailedT;
	}

	public void UnPackTo(ICompareVarConditionInQuestFailedT _o)
	{
		_o.Count = Count;
		_o.Conditions = new List<ICompareVarInChildQuestT>();
		for (int i = 0; i < ConditionsLength; i++)
		{
			_o.Conditions.Add(Conditions(i).HasValue ? Conditions(i).Value.UnPack() : null);
		}
	}

	public static Offset<ICompareVarConditionInQuestFailed> Pack(FlatBufferBuilder builder, ICompareVarConditionInQuestFailedT _o)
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
		VectorOffset conditionsOffset = default;
		if (_o.Conditions != null)
		{
			Offset<ICompareVarInChildQuest>[] array = new Offset<ICompareVarInChildQuest>[_o.Conditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICompareVarInChildQuest.Pack(builder, _o.Conditions[i]);
			}
			conditionsOffset = CreateConditionsVector(builder, array);
		}
		return CreateICompareVarConditionInQuestFailed(builder, _o.Count, conditionsOffset);
	}
}
