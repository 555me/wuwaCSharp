using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckSubLevelState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EConditionCount ConditionCount
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EConditionCount.All;
			}
			return (EConditionCount)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CheckListLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckSubLevelState GetRootAsICheckSubLevelState(ByteBuffer _bb)
	{
		return GetRootAsICheckSubLevelState(_bb, default);
	}

	public static ICheckSubLevelState GetRootAsICheckSubLevelState(ByteBuffer _bb, ICheckSubLevelState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckSubLevelState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICheckSubLevelStateConfig? CheckList(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(ICheckSubLevelStateConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ICheckSubLevelState> CreateICheckSubLevelState(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, EConditionCount ConditionCount = EConditionCount.All, VectorOffset CheckListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCheckList(builder, CheckListOffset);
		AddConditionCount(builder, ConditionCount);
		AddType(builder, Type);
		return EndICheckSubLevelState(builder);
	}

	public static void StartICheckSubLevelState(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConditionCount(FlatBufferBuilder builder, EConditionCount conditionCount)
	{
		builder.AddByte(1, (byte)conditionCount, (byte)0);
	}

	public static void AddCheckList(FlatBufferBuilder builder, VectorOffset checkListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, checkListOffset.Value, 0);
	}

	public static VectorOffset CreateCheckListVector(FlatBufferBuilder builder, Offset<ICheckSubLevelStateConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckListVectorBlock(FlatBufferBuilder builder, Offset<ICheckSubLevelStateConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICheckSubLevelStateConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICheckSubLevelStateConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICheckSubLevelStateConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICheckSubLevelStateConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCheckListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICheckSubLevelState> EndICheckSubLevelState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckSubLevelState>(builder.EndTable());
	}

	public ICheckSubLevelStateT UnPack()
	{
		ICheckSubLevelStateT checkSubLevelStateT = new ICheckSubLevelStateT();
		UnPackTo(checkSubLevelStateT);
		return checkSubLevelStateT;
	}

	public void UnPackTo(ICheckSubLevelStateT _o)
	{
		_o.Type = Type;
		_o.ConditionCount = ConditionCount;
		_o.CheckList = new List<ICheckSubLevelStateConfigT>();
		for (int i = 0; i < CheckListLength; i++)
		{
			_o.CheckList.Add(CheckList(i).HasValue ? CheckList(i).Value.UnPack() : null);
		}
	}

	public static Offset<ICheckSubLevelState> Pack(FlatBufferBuilder builder, ICheckSubLevelStateT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset checkListOffset = default;
		if (_o.CheckList != null)
		{
			Offset<ICheckSubLevelStateConfig>[] array = new Offset<ICheckSubLevelStateConfig>[_o.CheckList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICheckSubLevelStateConfig.Pack(builder, _o.CheckList[i]);
			}
			checkListOffset = CreateCheckListVector(builder, array);
		}
		return CreateICheckSubLevelState(builder, _o.Type, _o.ConditionCount, checkListOffset);
	}
}
