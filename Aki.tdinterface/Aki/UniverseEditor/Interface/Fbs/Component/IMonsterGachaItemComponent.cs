using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMonsterGachaItemComponent : IFlatbufferObject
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

	public string MaterialDataPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public EMonsterMatchType MonsterType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EMonsterMatchType.Normal;
			}
			return (EMonsterMatchType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MonsterEntityIdsLength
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

	public static IMonsterGachaItemComponent GetRootAsIMonsterGachaItemComponent(ByteBuffer _bb)
	{
		return GetRootAsIMonsterGachaItemComponent(_bb, default);
	}

	public static IMonsterGachaItemComponent GetRootAsIMonsterGachaItemComponent(ByteBuffer _bb, IMonsterGachaItemComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMonsterGachaItemComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMaterialDataPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMaterialDataPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public int MonsterEntityIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetMonsterEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetMonsterEntityIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IMonsterGachaItemComponent> CreateIMonsterGachaItemComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset MaterialDataPathOffset = default(StringOffset), EMonsterMatchType MonsterType = EMonsterMatchType.Normal, VectorOffset MonsterEntityIdsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMonsterEntityIds(builder, MonsterEntityIdsOffset);
		AddMaterialDataPath(builder, MaterialDataPathOffset);
		AddNullMask(builder, NullMask);
		AddMonsterType(builder, MonsterType);
		AddDisabled(builder, Disabled);
		return EndIMonsterGachaItemComponent(builder);
	}

	public static void StartIMonsterGachaItemComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddMaterialDataPath(FlatBufferBuilder builder, StringOffset materialDataPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, materialDataPathOffset.Value, 0);
	}

	public static void AddMonsterType(FlatBufferBuilder builder, EMonsterMatchType monsterType)
	{
		builder.AddByte(2, (byte)monsterType, (byte)0);
	}

	public static void AddMonsterEntityIds(FlatBufferBuilder builder, VectorOffset monsterEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, monsterEntityIdsOffset.Value, 0);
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

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IMonsterGachaItemComponent> EndIMonsterGachaItemComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMonsterGachaItemComponent>(builder.EndTable());
	}

	public IMonsterGachaItemComponentT UnPack()
	{
		IMonsterGachaItemComponentT monsterGachaItemComponentT = new IMonsterGachaItemComponentT();
		UnPackTo(monsterGachaItemComponentT);
		return monsterGachaItemComponentT;
	}

	public void UnPackTo(IMonsterGachaItemComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.MaterialDataPath = MaterialDataPath;
		_o.MonsterType = MonsterType;
		_o.MonsterEntityIds = new List<int>();
		for (int i = 0; i < MonsterEntityIdsLength; i++)
		{
			_o.MonsterEntityIds.Add(MonsterEntityIds(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IMonsterGachaItemComponent> Pack(FlatBufferBuilder builder, IMonsterGachaItemComponentT _o)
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
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset materialDataPathOffset = ((_o.MaterialDataPath == null) ? default(StringOffset) : builder.CreateString(_o.MaterialDataPath));
		VectorOffset monsterEntityIdsOffset = default;
		if (_o.MonsterEntityIds != null)
		{
			int[] data = _o.MonsterEntityIds.ToArray();
			monsterEntityIdsOffset = CreateMonsterEntityIdsVector(builder, data);
		}
		return CreateIMonsterGachaItemComponent(builder, _o.Disabled, materialDataPathOffset, _o.MonsterType, monsterEntityIdsOffset, _o.NullMask);
	}
}
