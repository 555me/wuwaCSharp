using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct TCsvTrapDefenseMonsterGroupData : IFlatbufferObject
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

	public int MonstersLength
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

	public static TCsvTrapDefenseMonsterGroupData GetRootAsTCsvTrapDefenseMonsterGroupData(ByteBuffer _bb)
	{
		return GetRootAsTCsvTrapDefenseMonsterGroupData(_bb, default);
	}

	public static TCsvTrapDefenseMonsterGroupData GetRootAsTCsvTrapDefenseMonsterGroupData(ByteBuffer _bb, TCsvTrapDefenseMonsterGroupData obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public TCsvTrapDefenseMonsterGroupData __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ITrapDefenseMonsterGroup? Monsters(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ITrapDefenseMonsterGroup).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<TCsvTrapDefenseMonsterGroupData> CreateTCsvTrapDefenseMonsterGroupData(FlatBufferBuilder builder, int Id = 0, VectorOffset MonstersOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddMonsters(builder, MonstersOffset);
		AddId(builder, Id);
		return EndTCsvTrapDefenseMonsterGroupData(builder);
	}

	public static void StartTCsvTrapDefenseMonsterGroupData(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(0, id, 0);
	}

	public static void AddMonsters(FlatBufferBuilder builder, VectorOffset monstersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, monstersOffset.Value, 0);
	}

	public static VectorOffset CreateMonstersVector(FlatBufferBuilder builder, Offset<ITrapDefenseMonsterGroup>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMonstersVectorBlock(FlatBufferBuilder builder, Offset<ITrapDefenseMonsterGroup>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ITrapDefenseMonsterGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMonstersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ITrapDefenseMonsterGroup>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ITrapDefenseMonsterGroup>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMonstersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ITrapDefenseMonsterGroup>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMonstersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<TCsvTrapDefenseMonsterGroupData> EndTCsvTrapDefenseMonsterGroupData(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<TCsvTrapDefenseMonsterGroupData>(builder.EndTable());
	}

	public TCsvTrapDefenseMonsterGroupDataT UnPack()
	{
		TCsvTrapDefenseMonsterGroupDataT tCsvTrapDefenseMonsterGroupDataT = new TCsvTrapDefenseMonsterGroupDataT();
		UnPackTo(tCsvTrapDefenseMonsterGroupDataT);
		return tCsvTrapDefenseMonsterGroupDataT;
	}

	public void UnPackTo(TCsvTrapDefenseMonsterGroupDataT _o)
	{
		_o.Id = Id;
		_o.Monsters = new List<ITrapDefenseMonsterGroupT>();
		for (int i = 0; i < MonstersLength; i++)
		{
			_o.Monsters.Add(Monsters(i).HasValue ? Monsters(i).Value.UnPack() : null);
		}
	}

	public static Offset<TCsvTrapDefenseMonsterGroupData> Pack(FlatBufferBuilder builder, TCsvTrapDefenseMonsterGroupDataT _o)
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
		VectorOffset monstersOffset = default;
		if (_o.Monsters != null)
		{
			Offset<ITrapDefenseMonsterGroup>[] array = new Offset<ITrapDefenseMonsterGroup>[_o.Monsters.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ITrapDefenseMonsterGroup.Pack(builder, _o.Monsters[i]);
			}
			monstersOffset = CreateMonstersVector(builder, array);
		}
		return CreateTCsvTrapDefenseMonsterGroupData(builder, _o.Id, monstersOffset);
	}
}
