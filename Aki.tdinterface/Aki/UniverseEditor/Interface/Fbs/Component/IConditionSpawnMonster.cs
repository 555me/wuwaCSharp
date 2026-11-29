using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IConditionSpawnMonster : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? EndCondition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool Loop
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int BatchConfigsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IConditionSpawnMonster GetRootAsIConditionSpawnMonster(ByteBuffer _bb)
	{
		return GetRootAsIConditionSpawnMonster(_bb, default);
	}

	public static IConditionSpawnMonster GetRootAsIConditionSpawnMonster(ByteBuffer _bb, IConditionSpawnMonster obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IConditionSpawnMonster __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDynamicSpawnMonsterConfig? BatchConfigs(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IDynamicSpawnMonsterConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IConditionSpawnMonster> CreateIConditionSpawnMonster(FlatBufferBuilder builder, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), Offset<IConditionGroup> EndConditionOffset = default(Offset<IConditionGroup>), bool Loop = false, VectorOffset BatchConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddBatchConfigs(builder, BatchConfigsOffset);
		AddEndCondition(builder, EndConditionOffset);
		AddCondition(builder, ConditionOffset);
		AddNullMask(builder, NullMask);
		AddLoop(builder, Loop);
		return EndIConditionSpawnMonster(builder);
	}

	public static void StartIConditionSpawnMonster(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, conditionOffset.Value, 0);
	}

	public static void AddEndCondition(FlatBufferBuilder builder, Offset<IConditionGroup> endConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, endConditionOffset.Value, 0);
	}

	public static void AddLoop(FlatBufferBuilder builder, bool loop)
	{
		builder.AddBool(2, loop, false);
	}

	public static void AddBatchConfigs(FlatBufferBuilder builder, VectorOffset batchConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, batchConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateBatchConfigsVector(FlatBufferBuilder builder, Offset<IDynamicSpawnMonsterConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateBatchConfigsVectorBlock(FlatBufferBuilder builder, Offset<IDynamicSpawnMonsterConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDynamicSpawnMonsterConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBatchConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDynamicSpawnMonsterConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDynamicSpawnMonsterConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateBatchConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDynamicSpawnMonsterConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartBatchConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IConditionSpawnMonster> EndIConditionSpawnMonster(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IConditionSpawnMonster>(builder.EndTable());
	}

	public IConditionSpawnMonsterT UnPack()
	{
		IConditionSpawnMonsterT conditionSpawnMonsterT = new IConditionSpawnMonsterT();
		UnPackTo(conditionSpawnMonsterT);
		return conditionSpawnMonsterT;
	}

	public void UnPackTo(IConditionSpawnMonsterT _o)
	{
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.EndCondition = (EndCondition.HasValue ? EndCondition.Value.UnPack() : null);
		_o.Loop = Loop;
		_o.BatchConfigs = new List<IDynamicSpawnMonsterConfigT>();
		for (int i = 0; i < BatchConfigsLength; i++)
		{
			_o.BatchConfigs.Add(BatchConfigs(i).HasValue ? BatchConfigs(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IConditionSpawnMonster> Pack(FlatBufferBuilder builder, IConditionSpawnMonsterT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		Offset<IConditionGroup> endConditionOffset = ((_o.EndCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.EndCondition));
		VectorOffset batchConfigsOffset = default;
		if (_o.BatchConfigs != null)
		{
			Offset<IDynamicSpawnMonsterConfig>[] array = new Offset<IDynamicSpawnMonsterConfig>[_o.BatchConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDynamicSpawnMonsterConfig.Pack(builder, _o.BatchConfigs[i]);
			}
			batchConfigsOffset = CreateBatchConfigsVector(builder, array);
		}
		return CreateIConditionSpawnMonster(builder, conditionOffset, endConditionOffset, _o.Loop, batchConfigsOffset, _o.NullMask);
	}
}
