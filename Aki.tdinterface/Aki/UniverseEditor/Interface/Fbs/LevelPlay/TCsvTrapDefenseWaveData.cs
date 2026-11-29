using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct TCsvTrapDefenseWaveData : IFlatbufferObject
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

	public int SpawnMonstersLength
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

	public static TCsvTrapDefenseWaveData GetRootAsTCsvTrapDefenseWaveData(ByteBuffer _bb)
	{
		return GetRootAsTCsvTrapDefenseWaveData(_bb, default);
	}

	public static TCsvTrapDefenseWaveData GetRootAsTCsvTrapDefenseWaveData(ByteBuffer _bb, TCsvTrapDefenseWaveData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvTrapDefenseWaveData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITrapDefenseSpawnMonster? SpawnMonsters(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ITrapDefenseSpawnMonster).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<TCsvTrapDefenseWaveData> CreateTCsvTrapDefenseWaveData(FlatBufferBuilder builder, int Id = 0, VectorOffset SpawnMonstersOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSpawnMonsters(builder, SpawnMonstersOffset);
		AddId(builder, Id);
		return EndTCsvTrapDefenseWaveData(builder);
	}

	public static void StartTCsvTrapDefenseWaveData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddSpawnMonsters(FlatBufferBuilder builder, VectorOffset spawnMonstersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, spawnMonstersOffset.Value, 0);
	}

	public static VectorOffset CreateSpawnMonstersVector(FlatBufferBuilder builder, Offset<ITrapDefenseSpawnMonster>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSpawnMonstersVectorBlock(FlatBufferBuilder builder, Offset<ITrapDefenseSpawnMonster>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITrapDefenseSpawnMonster>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpawnMonstersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITrapDefenseSpawnMonster>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITrapDefenseSpawnMonster>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpawnMonstersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITrapDefenseSpawnMonster>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSpawnMonstersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<TCsvTrapDefenseWaveData> EndTCsvTrapDefenseWaveData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<TCsvTrapDefenseWaveData>(builder.EndTable());
	}

	public TCsvTrapDefenseWaveDataT UnPack()
	{
		TCsvTrapDefenseWaveDataT tCsvTrapDefenseWaveDataT = new TCsvTrapDefenseWaveDataT();
		UnPackTo(tCsvTrapDefenseWaveDataT);
		return tCsvTrapDefenseWaveDataT;
	}

	public void UnPackTo(TCsvTrapDefenseWaveDataT _o)
	{
		_o.Id = Id;
		_o.SpawnMonsters = new List<ITrapDefenseSpawnMonsterT>();
		for (int i = 0; i < SpawnMonstersLength; i++)
		{
			_o.SpawnMonsters.Add(SpawnMonsters(i).HasValue ? SpawnMonsters(i).Value.UnPack() : null);
		}
	}

	public static Offset<TCsvTrapDefenseWaveData> Pack(FlatBufferBuilder builder, TCsvTrapDefenseWaveDataT _o)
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
		VectorOffset spawnMonstersOffset = default;
		if (_o.SpawnMonsters != null)
		{
			Offset<ITrapDefenseSpawnMonster>[] array = new Offset<ITrapDefenseSpawnMonster>[_o.SpawnMonsters.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITrapDefenseSpawnMonster.Pack(builder, _o.SpawnMonsters[i]);
			}
			spawnMonstersOffset = CreateSpawnMonstersVector(builder, array);
		}
		return CreateTCsvTrapDefenseWaveData(builder, _o.Id, spawnMonstersOffset);
	}
}
