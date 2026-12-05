using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterGachaBaseComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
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

	public int MonsterEntityIdsLength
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

	public int ConfigLength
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

	public int FormationLength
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

	public static IMonsterGachaBaseComponent GetRootAsIMonsterGachaBaseComponent(ByteBuffer _bb)
	{
		return GetRootAsIMonsterGachaBaseComponent(_bb, default);
	}

	public static IMonsterGachaBaseComponent GetRootAsIMonsterGachaBaseComponent(ByteBuffer _bb, IMonsterGachaBaseComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterGachaBaseComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int MonsterEntityIds(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMonsterEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetMonsterEntityIdsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public IMonsterGachaSlot? Config(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IMonsterGachaSlot).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IMonsterFormation? Formation(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IMonsterFormation).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IMonsterGachaBaseComponent> CreateIMonsterGachaBaseComponent(FlatBufferBuilder builder, bool Disabled = false, VectorOffset MonsterEntityIdsOffset = default(VectorOffset), VectorOffset ConfigOffset = default(VectorOffset), VectorOffset FormationOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddFormation(builder, FormationOffset);
		AddConfig(builder, ConfigOffset);
		AddMonsterEntityIds(builder, MonsterEntityIdsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIMonsterGachaBaseComponent(builder);
	}

	public static void StartIMonsterGachaBaseComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddMonsterEntityIds(FlatBufferBuilder builder, VectorOffset monsterEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, monsterEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateMonsterEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMonsterEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMonsterEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddConfig(FlatBufferBuilder builder, VectorOffset configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, configOffset.Value, 0);
	}

	public static VectorOffset CreateConfigVector(FlatBufferBuilder builder, Offset<IMonsterGachaSlot>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigVectorBlock(FlatBufferBuilder builder, Offset<IMonsterGachaSlot>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMonsterGachaSlot>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMonsterGachaSlot>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMonsterGachaSlot>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMonsterGachaSlot>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFormation(FlatBufferBuilder builder, VectorOffset formationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, formationOffset.Value, 0);
	}

	public static VectorOffset CreateFormationVector(FlatBufferBuilder builder, Offset<IMonsterFormation>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFormationVectorBlock(FlatBufferBuilder builder, Offset<IMonsterFormation>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IMonsterFormation>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFormationVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IMonsterFormation>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IMonsterFormation>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFormationVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IMonsterFormation>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFormationVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IMonsterGachaBaseComponent> EndIMonsterGachaBaseComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterGachaBaseComponent>(builder.EndTable());
	}

	public IMonsterGachaBaseComponentT UnPack()
	{
		IMonsterGachaBaseComponentT monsterGachaBaseComponentT = new IMonsterGachaBaseComponentT();
		UnPackTo(monsterGachaBaseComponentT);
		return monsterGachaBaseComponentT;
	}

	public void UnPackTo(IMonsterGachaBaseComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.MonsterEntityIds = new List<int>();
		for (int i = 0; i < MonsterEntityIdsLength; i++)
		{
			_o.MonsterEntityIds.Add(MonsterEntityIds(i));
		}
		_o.Config = new List<IMonsterGachaSlotT>();
		for (int j = 0; j < ConfigLength; j++)
		{
			_o.Config.Add(Config(j).HasValue ? Config(j).Value.UnPack() : null);
		}
		_o.Formation = new List<IMonsterFormationT>();
		for (int k = 0; k < FormationLength; k++)
		{
			_o.Formation.Add(Formation(k).HasValue ? Formation(k).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IMonsterGachaBaseComponent> Pack(FlatBufferBuilder builder, IMonsterGachaBaseComponentT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset monsterEntityIdsOffset = default;
		if (_o.MonsterEntityIds != null)
		{
			int[] data = _o.MonsterEntityIds.ToArray();
			monsterEntityIdsOffset = CreateMonsterEntityIdsVector(builder, data);
		}
		VectorOffset configOffset = default;
		if (_o.Config != null)
		{
			Offset<IMonsterGachaSlot>[] array = new Offset<IMonsterGachaSlot>[_o.Config.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IMonsterGachaSlot.Pack(builder, _o.Config[i]);
			}
			configOffset = CreateConfigVector(builder, array);
		}
		VectorOffset formationOffset = default;
		if (_o.Formation != null)
		{
			Offset<IMonsterFormation>[] array2 = new Offset<IMonsterFormation>[_o.Formation.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IMonsterFormation.Pack(builder, _o.Formation[j]);
			}
			formationOffset = CreateFormationVector(builder, array2);
		}
		return CreateIMonsterGachaBaseComponent(builder, _o.Disabled, monsterEntityIdsOffset, configOffset, formationOffset, _o.NullMask);
	}
}
