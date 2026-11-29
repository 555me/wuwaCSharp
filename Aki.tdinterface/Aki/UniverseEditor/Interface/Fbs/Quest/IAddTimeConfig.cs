using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IAddTimeConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IKillMonster? MonsterConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IKillMonster).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int StateConfigLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IAddTimeConfig GetRootAsIAddTimeConfig(ByteBuffer _bb)
	{
		return GetRootAsIAddTimeConfig(_bb, default);
	}

	public static IAddTimeConfig GetRootAsIAddTimeConfig(ByteBuffer _bb, IAddTimeConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAddTimeConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IAddTimeStateCondition? StateConfig(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IAddTimeStateCondition).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IAddTimeConfig> CreateIAddTimeConfig(FlatBufferBuilder builder, Offset<IKillMonster> MonsterConfigOffset = default(Offset<IKillMonster>), VectorOffset StateConfigOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStateConfig(builder, StateConfigOffset);
		AddMonsterConfig(builder, MonsterConfigOffset);
		AddNullMask(builder, NullMask);
		return EndIAddTimeConfig(builder);
	}

	public static void StartIAddTimeConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddMonsterConfig(FlatBufferBuilder builder, Offset<IKillMonster> monsterConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, monsterConfigOffset.Value, 0);
	}

	public static void AddStateConfig(FlatBufferBuilder builder, VectorOffset stateConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, stateConfigOffset.Value, 0);
	}

	public static VectorOffset CreateStateConfigVector(FlatBufferBuilder builder, Offset<IAddTimeStateCondition>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateStateConfigVectorBlock(FlatBufferBuilder builder, Offset<IAddTimeStateCondition>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IAddTimeStateCondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IAddTimeStateCondition>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IAddTimeStateCondition>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateStateConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IAddTimeStateCondition>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartStateConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IAddTimeConfig> EndIAddTimeConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAddTimeConfig>(builder.EndTable());
	}

	public IAddTimeConfigT UnPack()
	{
		IAddTimeConfigT addTimeConfigT = new IAddTimeConfigT();
		UnPackTo(addTimeConfigT);
		return addTimeConfigT;
	}

	public void UnPackTo(IAddTimeConfigT _o)
	{
		_o.MonsterConfig = (MonsterConfig.HasValue ? MonsterConfig.Value.UnPack() : null);
		_o.StateConfig = new List<IAddTimeStateConditionT>();
		for (int i = 0; i < StateConfigLength; i++)
		{
			_o.StateConfig.Add(StateConfig(i).HasValue ? StateConfig(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IAddTimeConfig> Pack(FlatBufferBuilder builder, IAddTimeConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IKillMonster> monsterConfigOffset = ((_o.MonsterConfig == null) ? default(Offset<IKillMonster>) : IKillMonster.Pack(builder, _o.MonsterConfig));
		VectorOffset stateConfigOffset = default;
		if (_o.StateConfig != null)
		{
			Offset<IAddTimeStateCondition>[] array = new Offset<IAddTimeStateCondition>[_o.StateConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IAddTimeStateCondition.Pack(builder, _o.StateConfig[i]);
			}
			stateConfigOffset = CreateStateConfigVector(builder, array);
		}
		return CreateIAddTimeConfig(builder, monsterConfigOffset, stateConfigOffset, _o.NullMask);
	}
}
