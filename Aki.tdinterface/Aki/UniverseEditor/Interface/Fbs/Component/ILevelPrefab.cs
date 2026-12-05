using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ILevelPrefab : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EModelType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EModelType.LevelPrefab;
			}
			return (EModelType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ELevelPrefabBpType BlueprintPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ELevelPrefabBpType.Item;
			}
			return (ELevelPrefabBpType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string PrefabPath
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int NameOffsetZ
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PrefabStateListLength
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

	public int EffectStateListLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static ILevelPrefab GetRootAsILevelPrefab(ByteBuffer _bb)
	{
		return GetRootAsILevelPrefab(_bb, default);
	}

	public static ILevelPrefab GetRootAsILevelPrefab(ByteBuffer _bb, ILevelPrefab obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPrefab __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetPrefabPathBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPrefabPathArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public IPrefabStateConfig? PrefabStateList(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IPrefabStateConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IPrefabEffectConfig? EffectStateList(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IPrefabEffectConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ILevelPrefab> CreateILevelPrefab(FlatBufferBuilder builder, EModelType Type = EModelType.LevelPrefab, ELevelPrefabBpType BlueprintPath = ELevelPrefabBpType.Item, StringOffset PrefabPathOffset = default(StringOffset), int NameOffsetZ = 0, VectorOffset PrefabStateListOffset = default(VectorOffset), VectorOffset EffectStateListOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddEffectStateList(builder, EffectStateListOffset);
		AddPrefabStateList(builder, PrefabStateListOffset);
		AddNameOffsetZ(builder, NameOffsetZ);
		AddPrefabPath(builder, PrefabPathOffset);
		AddNullMask(builder, NullMask);
		AddBlueprintPath(builder, BlueprintPath);
		AddType(builder, Type);
		return EndILevelPrefab(builder);
	}

	public static void StartILevelPrefab(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, EModelType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBlueprintPath(FlatBufferBuilder builder, ELevelPrefabBpType blueprintPath)
	{
		builder.AddByte(1, (byte)blueprintPath, (byte)0);
	}

	public static void AddPrefabPath(FlatBufferBuilder builder, StringOffset prefabPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, prefabPathOffset.Value, 0);
	}

	public static void AddNameOffsetZ(FlatBufferBuilder builder, int nameOffsetZ)
	{
		builder.AddInt(3, nameOffsetZ, 0);
	}

	public static void AddPrefabStateList(FlatBufferBuilder builder, VectorOffset prefabStateListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, prefabStateListOffset.Value, 0);
	}

	public static VectorOffset CreatePrefabStateListVector(FlatBufferBuilder builder, Offset<IPrefabStateConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePrefabStateListVectorBlock(FlatBufferBuilder builder, Offset<IPrefabStateConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPrefabStateConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePrefabStateListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPrefabStateConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPrefabStateConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePrefabStateListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPrefabStateConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPrefabStateListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEffectStateList(FlatBufferBuilder builder, VectorOffset effectStateListOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, effectStateListOffset.Value, 0);
	}

	public static VectorOffset CreateEffectStateListVector(FlatBufferBuilder builder, Offset<IPrefabEffectConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectStateListVectorBlock(FlatBufferBuilder builder, Offset<IPrefabEffectConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPrefabEffectConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectStateListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPrefabEffectConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPrefabEffectConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEffectStateListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPrefabEffectConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEffectStateListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<ILevelPrefab> EndILevelPrefab(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPrefab>(builder.EndTable());
	}

	public ILevelPrefabT UnPack()
	{
		ILevelPrefabT levelPrefabT = new ILevelPrefabT();
		UnPackTo(levelPrefabT);
		return levelPrefabT;
	}

	public void UnPackTo(ILevelPrefabT _o)
	{
		_o.Type = Type;
		_o.BlueprintPath = BlueprintPath;
		_o.PrefabPath = PrefabPath;
		_o.NameOffsetZ = NameOffsetZ;
		_o.PrefabStateList = new List<IPrefabStateConfigT>();
		for (int i = 0; i < PrefabStateListLength; i++)
		{
			_o.PrefabStateList.Add(PrefabStateList(i).HasValue ? PrefabStateList(i).Value.UnPack() : null);
		}
		_o.EffectStateList = new List<IPrefabEffectConfigT>();
		for (int j = 0; j < EffectStateListLength; j++)
		{
			_o.EffectStateList.Add(EffectStateList(j).HasValue ? EffectStateList(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelPrefab> Pack(FlatBufferBuilder builder, ILevelPrefabT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset prefabPathOffset = ((_o.PrefabPath == null) ? default(StringOffset) : builder.CreateString(_o.PrefabPath));
		VectorOffset prefabStateListOffset = default;
		if (_o.PrefabStateList != null)
		{
			Offset<IPrefabStateConfig>[] array = new Offset<IPrefabStateConfig>[_o.PrefabStateList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPrefabStateConfig.Pack(builder, _o.PrefabStateList[i]);
			}
			prefabStateListOffset = CreatePrefabStateListVector(builder, array);
		}
		VectorOffset effectStateListOffset = default;
		if (_o.EffectStateList != null)
		{
			Offset<IPrefabEffectConfig>[] array2 = new Offset<IPrefabEffectConfig>[_o.EffectStateList.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IPrefabEffectConfig.Pack(builder, _o.EffectStateList[j]);
			}
			effectStateListOffset = CreateEffectStateListVector(builder, array2);
		}
		return CreateILevelPrefab(builder, _o.Type, _o.BlueprintPath, prefabPathOffset, _o.NameOffsetZ, prefabStateListOffset, effectStateListOffset, _o.NullMask);
	}
}
