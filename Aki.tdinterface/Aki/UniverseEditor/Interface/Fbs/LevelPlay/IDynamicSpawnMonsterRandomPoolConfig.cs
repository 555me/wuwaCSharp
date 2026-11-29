using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDynamicSpawnMonsterRandomPoolConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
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

	public EMonsterSourceType MonsterSource
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EMonsterSourceType.EntityTemplate;
			}
			return (EMonsterSourceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MonsterGroupLength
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

	public static IDynamicSpawnMonsterRandomPoolConfig GetRootAsIDynamicSpawnMonsterRandomPoolConfig(ByteBuffer _bb)
	{
		return GetRootAsIDynamicSpawnMonsterRandomPoolConfig(_bb, default);
	}

	public static IDynamicSpawnMonsterRandomPoolConfig GetRootAsIDynamicSpawnMonsterRandomPoolConfig(ByteBuffer _bb, IDynamicSpawnMonsterRandomPoolConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicSpawnMonsterRandomPoolConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDynamicSpawnMonsterGroup? MonsterGroup(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IDynamicSpawnMonsterGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IDynamicSpawnMonsterRandomPoolConfig> CreateIDynamicSpawnMonsterRandomPoolConfig(FlatBufferBuilder builder, int Id = 0, EMonsterSourceType MonsterSource = EMonsterSourceType.EntityTemplate, VectorOffset MonsterGroupOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMonsterGroup(builder, MonsterGroupOffset);
		AddId(builder, Id);
		AddMonsterSource(builder, MonsterSource);
		return EndIDynamicSpawnMonsterRandomPoolConfig(builder);
	}

	public static void StartIDynamicSpawnMonsterRandomPoolConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddMonsterSource(FlatBufferBuilder builder, EMonsterSourceType monsterSource)
	{
		builder.AddByte(1, (byte)monsterSource, (byte)0);
	}

	public static void AddMonsterGroup(FlatBufferBuilder builder, VectorOffset monsterGroupOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, monsterGroupOffset.Value, 0);
	}

	public static VectorOffset CreateMonsterGroupVector(FlatBufferBuilder builder, Offset<IDynamicSpawnMonsterGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterGroupVectorBlock(FlatBufferBuilder builder, Offset<IDynamicSpawnMonsterGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDynamicSpawnMonsterGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterGroupVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDynamicSpawnMonsterGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDynamicSpawnMonsterGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterGroupVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDynamicSpawnMonsterGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMonsterGroupVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IDynamicSpawnMonsterRandomPoolConfig> EndIDynamicSpawnMonsterRandomPoolConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicSpawnMonsterRandomPoolConfig>(builder.EndTable());
	}

	public IDynamicSpawnMonsterRandomPoolConfigT UnPack()
	{
		IDynamicSpawnMonsterRandomPoolConfigT dynamicSpawnMonsterRandomPoolConfigT = new IDynamicSpawnMonsterRandomPoolConfigT();
		UnPackTo(dynamicSpawnMonsterRandomPoolConfigT);
		return dynamicSpawnMonsterRandomPoolConfigT;
	}

	public void UnPackTo(IDynamicSpawnMonsterRandomPoolConfigT _o)
	{
		_o.Id = Id;
		_o.MonsterSource = MonsterSource;
		_o.MonsterGroup = new List<IDynamicSpawnMonsterGroupT>();
		for (int i = 0; i < MonsterGroupLength; i++)
		{
			_o.MonsterGroup.Add(MonsterGroup(i).HasValue ? MonsterGroup(i).Value.UnPack() : null);
		}
	}

	public static Offset<IDynamicSpawnMonsterRandomPoolConfig> Pack(FlatBufferBuilder builder, IDynamicSpawnMonsterRandomPoolConfigT _o)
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
		VectorOffset monsterGroupOffset = default;
		if (_o.MonsterGroup != null)
		{
			Offset<IDynamicSpawnMonsterGroup>[] array = new Offset<IDynamicSpawnMonsterGroup>[_o.MonsterGroup.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDynamicSpawnMonsterGroup.Pack(builder, _o.MonsterGroup[i]);
			}
			monsterGroupOffset = CreateMonsterGroupVector(builder, array);
		}
		return CreateIDynamicSpawnMonsterRandomPoolConfig(builder, _o.Id, _o.MonsterSource, monsterGroupOffset);
	}
}
