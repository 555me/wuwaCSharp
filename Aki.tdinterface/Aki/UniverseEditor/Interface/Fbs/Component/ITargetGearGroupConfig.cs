using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITargetGearGroupConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntitysLength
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

	public TTargetGearGroupSuccessCondition SuccessConditionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetGearGroupSuccessCondition.NONE;
			}
			return (TTargetGearGroupSuccessCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int FailureConditionsTypeLength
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

	public int FailureConditionsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CheckGearsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TGroupFinishConfig FinishConfigType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return TGroupFinishConfig.NONE;
			}
			return (TGroupFinishConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static ITargetGearGroupConfig GetRootAsITargetGearGroupConfig(ByteBuffer _bb)
	{
		return GetRootAsITargetGearGroupConfig(_bb, default);
	}

	public static ITargetGearGroupConfig GetRootAsITargetGearGroupConfig(ByteBuffer _bb, ITargetGearGroupConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITargetGearGroupConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Entitys(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntitysBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetEntitysArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public TTable? SuccessCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISuccessConditionCountDownState SuccessConditionAsISuccessConditionCountDownState()
	{
		return this.SuccessCondition<ISuccessConditionCountDownState>().Value;
	}

	public ISuccessConditionSameArbitraryState SuccessConditionAsISuccessConditionSameArbitraryState()
	{
		return this.SuccessCondition<ISuccessConditionSameArbitraryState>().Value;
	}

	public ISuccessConditionSameSpecificState SuccessConditionAsISuccessConditionSameSpecificState()
	{
		return this.SuccessCondition<ISuccessConditionSameSpecificState>().Value;
	}

	public ISuccessConditionSpecificTargetState SuccessConditionAsISuccessConditionSpecificTargetState()
	{
		return this.SuccessCondition<ISuccessConditionSpecificTargetState>().Value;
	}

	public TTargetGearGroupFailureCondition FailureConditionsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TTargetGearGroupFailureCondition.NONE;
		}
		return (TTargetGearGroupFailureCondition)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TTargetGearGroupFailureCondition> GetFailureConditionsTypeBytes()
	{
		return __p.__vector_as_span<TTargetGearGroupFailureCondition>(10, 1);
	}

	public TTargetGearGroupFailureCondition[] GetFailureConditionsTypeArray()
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TTargetGearGroupFailureCondition[] array = new TTargetGearGroupFailureCondition[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TTargetGearGroupFailureCondition)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? FailureConditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public ICheckGearHit? CheckGears(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(ICheckGearHit).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? FinishConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGroupFinishDestroy FinishConfigAsIGroupFinishDestroy()
	{
		return this.FinishConfig<IGroupFinishDestroy>().Value;
	}

	public IGroupFinishSilence FinishConfigAsIGroupFinishSilence()
	{
		return this.FinishConfig<IGroupFinishSilence>().Value;
	}

	public static Offset<ITargetGearGroupConfig> CreateITargetGearGroupConfig(FlatBufferBuilder builder, VectorOffset EntitysOffset = default(VectorOffset), TTargetGearGroupSuccessCondition SuccessCondition_type = TTargetGearGroupSuccessCondition.NONE, int SuccessConditionOffset = 0, VectorOffset FailureConditions_typeOffset = default(VectorOffset), VectorOffset FailureConditionsOffset = default(VectorOffset), VectorOffset CheckGearsOffset = default(VectorOffset), TGroupFinishConfig FinishConfig_type = TGroupFinishConfig.NONE, int FinishConfigOffset = 0, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddFinishConfig(builder, FinishConfigOffset);
		AddCheckGears(builder, CheckGearsOffset);
		AddFailureConditions(builder, FailureConditionsOffset);
		AddFailureConditionsType(builder, FailureConditions_typeOffset);
		AddSuccessCondition(builder, SuccessConditionOffset);
		AddEntitys(builder, EntitysOffset);
		AddNullMask(builder, NullMask);
		AddFinishConfigType(builder, FinishConfig_type);
		AddSuccessConditionType(builder, SuccessCondition_type);
		return EndITargetGearGroupConfig(builder);
	}

	public static void StartITargetGearGroupConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddEntitys(FlatBufferBuilder builder, VectorOffset entitysOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, entitysOffset.Value, 0);
	}

	public static VectorOffset CreateEntitysVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitysVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitysVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntitysVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntitysVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSuccessConditionType(FlatBufferBuilder builder, TTargetGearGroupSuccessCondition successConditionType)
	{
		builder.AddByte(1, (byte)successConditionType, (byte)0);
	}

	public static void AddSuccessCondition(FlatBufferBuilder builder, int successConditionOffset)
	{
		builder.AddOffset(2, successConditionOffset, 0);
	}

	public static void AddFailureConditionsType(FlatBufferBuilder builder, VectorOffset failureConditionsTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, failureConditionsTypeOffset.Value, 0);
	}

	public static VectorOffset CreateFailureConditionsTypeVector(FlatBufferBuilder builder, TTargetGearGroupFailureCondition[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFailureConditionsTypeVectorBlock(FlatBufferBuilder builder, TTargetGearGroupFailureCondition[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TTargetGearGroupFailureCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFailureConditionsTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TTargetGearGroupFailureCondition> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TTargetGearGroupFailureCondition>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFailureConditionsTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TTargetGearGroupFailureCondition>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFailureConditionsTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddFailureConditions(FlatBufferBuilder builder, VectorOffset failureConditionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, failureConditionsOffset.Value, 0);
	}

	public static VectorOffset CreateFailureConditionsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFailureConditionsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFailureConditionsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFailureConditionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFailureConditionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCheckGears(FlatBufferBuilder builder, VectorOffset checkGearsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, checkGearsOffset.Value, 0);
	}

	public static VectorOffset CreateCheckGearsVector(FlatBufferBuilder builder, Offset<ICheckGearHit>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckGearsVectorBlock(FlatBufferBuilder builder, Offset<ICheckGearHit>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICheckGearHit>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckGearsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICheckGearHit>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICheckGearHit>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCheckGearsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICheckGearHit>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCheckGearsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFinishConfigType(FlatBufferBuilder builder, TGroupFinishConfig finishConfigType)
	{
		builder.AddByte(6, (byte)finishConfigType, (byte)0);
	}

	public static void AddFinishConfig(FlatBufferBuilder builder, int finishConfigOffset)
	{
		builder.AddOffset(7, finishConfigOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<ITargetGearGroupConfig> EndITargetGearGroupConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITargetGearGroupConfig>(builder.EndTable());
	}

	public ITargetGearGroupConfigT UnPack()
	{
		ITargetGearGroupConfigT targetGearGroupConfigT = new ITargetGearGroupConfigT();
		UnPackTo(targetGearGroupConfigT);
		return targetGearGroupConfigT;
	}

	public void UnPackTo(ITargetGearGroupConfigT _o)
	{
		_o.Entitys = new List<int>();
		for (int i = 0; i < EntitysLength; i++)
		{
			_o.Entitys.Add(Entitys(i));
		}
		_o.SuccessCondition = new TTargetGearGroupSuccessConditionUnion();
		_o.SuccessCondition.Type = SuccessConditionType;
		switch (SuccessConditionType)
		{
		case TTargetGearGroupSuccessCondition.ISuccessConditionCountDownState:
			_o.SuccessCondition.Value = (this.SuccessCondition<ISuccessConditionCountDownState>().HasValue ? this.SuccessCondition<ISuccessConditionCountDownState>().Value.UnPack() : null);
			break;
		case TTargetGearGroupSuccessCondition.ISuccessConditionSameArbitraryState:
			_o.SuccessCondition.Value = (this.SuccessCondition<ISuccessConditionSameArbitraryState>().HasValue ? this.SuccessCondition<ISuccessConditionSameArbitraryState>().Value.UnPack() : null);
			break;
		case TTargetGearGroupSuccessCondition.ISuccessConditionSameSpecificState:
			_o.SuccessCondition.Value = (this.SuccessCondition<ISuccessConditionSameSpecificState>().HasValue ? this.SuccessCondition<ISuccessConditionSameSpecificState>().Value.UnPack() : null);
			break;
		case TTargetGearGroupSuccessCondition.ISuccessConditionSpecificTargetState:
			_o.SuccessCondition.Value = (this.SuccessCondition<ISuccessConditionSpecificTargetState>().HasValue ? this.SuccessCondition<ISuccessConditionSpecificTargetState>().Value.UnPack() : null);
			break;
		}
		_o.FailureConditions = new List<TTargetGearGroupFailureConditionUnion>();
		for (int j = 0; j < FailureConditionsLength; j++)
		{
			TTargetGearGroupFailureConditionUnion tTargetGearGroupFailureConditionUnion = new TTargetGearGroupFailureConditionUnion();
			tTargetGearGroupFailureConditionUnion.Type = FailureConditionsType(j);
			switch (FailureConditionsType(j))
			{
			case TTargetGearGroupFailureCondition.IFailureConditionArbitraryState:
				tTargetGearGroupFailureConditionUnion.Value = (this.FailureConditions<IFailureConditionArbitraryState>(j).HasValue ? this.FailureConditions<IFailureConditionArbitraryState>(j).Value.UnPack() : null);
				break;
			case TTargetGearGroupFailureCondition.IFailureConditionHitTargetEntity:
				tTargetGearGroupFailureConditionUnion.Value = (this.FailureConditions<IFailureConditionHitTargetEntity>(j).HasValue ? this.FailureConditions<IFailureConditionHitTargetEntity>(j).Value.UnPack() : null);
				break;
			case TTargetGearGroupFailureCondition.IFailureConditionSequentialState:
				tTargetGearGroupFailureConditionUnion.Value = (this.FailureConditions<IFailureConditionSequentialState>(j).HasValue ? this.FailureConditions<IFailureConditionSequentialState>(j).Value.UnPack() : null);
				break;
			}
			_o.FailureConditions.Add(tTargetGearGroupFailureConditionUnion);
		}
		_o.CheckGears = new List<ICheckGearHitT>();
		for (int k = 0; k < CheckGearsLength; k++)
		{
			_o.CheckGears.Add(CheckGears(k).HasValue ? CheckGears(k).Value.UnPack() : null);
		}
		_o.FinishConfig = new TGroupFinishConfigUnion();
		_o.FinishConfig.Type = FinishConfigType;
		switch (FinishConfigType)
		{
		case TGroupFinishConfig.IGroupFinishDestroy:
			_o.FinishConfig.Value = (this.FinishConfig<IGroupFinishDestroy>().HasValue ? this.FinishConfig<IGroupFinishDestroy>().Value.UnPack() : null);
			break;
		case TGroupFinishConfig.IGroupFinishSilence:
			_o.FinishConfig.Value = (this.FinishConfig<IGroupFinishSilence>().HasValue ? this.FinishConfig<IGroupFinishSilence>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ITargetGearGroupConfig> Pack(FlatBufferBuilder builder, ITargetGearGroupConfigT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset entitysOffset = default;
		if (_o.Entitys != null)
		{
			int[] data = _o.Entitys.ToArray();
			entitysOffset = CreateEntitysVector(builder, data);
		}
		TTargetGearGroupSuccessCondition successCondition_type = ((_o.SuccessCondition != null) ? _o.SuccessCondition.Type : TTargetGearGroupSuccessCondition.NONE);
		int successConditionOffset = ((_o.SuccessCondition != null) ? TTargetGearGroupSuccessConditionUnion.Pack(builder, _o.SuccessCondition) : 0);
		VectorOffset failureConditions_typeOffset = default;
		if (_o.FailureConditions != null)
		{
			TTargetGearGroupFailureCondition[] array = new TTargetGearGroupFailureCondition[_o.FailureConditions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.FailureConditions[i].Type;
			}
			failureConditions_typeOffset = CreateFailureConditionsTypeVector(builder, array);
		}
		VectorOffset failureConditionsOffset = default;
		if (_o.FailureConditions != null)
		{
			int[] array2 = new int[_o.FailureConditions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TTargetGearGroupFailureConditionUnion.Pack(builder, _o.FailureConditions[j]);
			}
			failureConditionsOffset = CreateFailureConditionsVector(builder, array2);
		}
		VectorOffset checkGearsOffset = default;
		if (_o.CheckGears != null)
		{
			Offset<ICheckGearHit>[] array3 = new Offset<ICheckGearHit>[_o.CheckGears.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = ICheckGearHit.Pack(builder, _o.CheckGears[k]);
			}
			checkGearsOffset = CreateCheckGearsVector(builder, array3);
		}
		TGroupFinishConfig finishConfig_type = ((_o.FinishConfig != null) ? _o.FinishConfig.Type : TGroupFinishConfig.NONE);
		int finishConfigOffset = ((_o.FinishConfig != null) ? TGroupFinishConfigUnion.Pack(builder, _o.FinishConfig) : 0);
		return CreateITargetGearGroupConfig(builder, entitysOffset, successCondition_type, successConditionOffset, failureConditions_typeOffset, failureConditionsOffset, checkGearsOffset, finishConfig_type, finishConfigOffset, _o.NullMask);
	}
}
