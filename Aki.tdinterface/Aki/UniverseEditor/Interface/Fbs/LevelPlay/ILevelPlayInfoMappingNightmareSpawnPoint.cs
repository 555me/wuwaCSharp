using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayInfoMappingNightmareSpawnPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELevelPlayInfoMappingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELevelPlayInfoMappingType.PunishReport;
			}
			return (ELevelPlayInfoMappingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LevelPlayId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int VarsLength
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

	public int DefaultValuesLength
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

	public static ILevelPlayInfoMappingNightmareSpawnPoint GetRootAsILevelPlayInfoMappingNightmareSpawnPoint(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayInfoMappingNightmareSpawnPoint(_bb, default);
	}

	public static ILevelPlayInfoMappingNightmareSpawnPoint GetRootAsILevelPlayInfoMappingNightmareSpawnPoint(ByteBuffer _bb, ILevelPlayInfoMappingNightmareSpawnPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayInfoMappingNightmareSpawnPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Vars(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public int DefaultValues(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDefaultValuesBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetDefaultValuesArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<ILevelPlayInfoMappingNightmareSpawnPoint> CreateILevelPlayInfoMappingNightmareSpawnPoint(FlatBufferBuilder builder, ELevelPlayInfoMappingType Type = ELevelPlayInfoMappingType.PunishReport, int LevelPlayId = 0, VectorOffset VarsOffset = default(VectorOffset), VectorOffset DefaultValuesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddDefaultValues(builder, DefaultValuesOffset);
		AddVars(builder, VarsOffset);
		AddLevelPlayId(builder, LevelPlayId);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndILevelPlayInfoMappingNightmareSpawnPoint(builder);
	}

	public static void StartILevelPlayInfoMappingNightmareSpawnPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ELevelPlayInfoMappingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelPlayId(FlatBufferBuilder builder, int levelPlayId)
	{
		builder.AddInt(1, levelPlayId, 0);
	}

	public static void AddVars(FlatBufferBuilder builder, VectorOffset varsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, varsOffset.Value, 0);
	}

	public static VectorOffset CreateVarsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVarsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVarsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDefaultValues(FlatBufferBuilder builder, VectorOffset defaultValuesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, defaultValuesOffset.Value, 0);
	}

	public static VectorOffset CreateDefaultValuesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultValuesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultValuesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultValuesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDefaultValuesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ILevelPlayInfoMappingNightmareSpawnPoint> EndILevelPlayInfoMappingNightmareSpawnPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILevelPlayInfoMappingNightmareSpawnPoint>(builder.EndTable());
	}

	public ILevelPlayInfoMappingNightmareSpawnPointT UnPack()
	{
		ILevelPlayInfoMappingNightmareSpawnPointT levelPlayInfoMappingNightmareSpawnPointT = new ILevelPlayInfoMappingNightmareSpawnPointT();
		UnPackTo(levelPlayInfoMappingNightmareSpawnPointT);
		return levelPlayInfoMappingNightmareSpawnPointT;
	}

	public void UnPackTo(ILevelPlayInfoMappingNightmareSpawnPointT _o)
	{
		_o.Type = Type;
		_o.LevelPlayId = LevelPlayId;
		_o.Vars = new List<string>();
		for (int i = 0; i < VarsLength; i++)
		{
			_o.Vars.Add(Vars(i));
		}
		_o.DefaultValues = new List<int>();
		for (int j = 0; j < DefaultValuesLength; j++)
		{
			_o.DefaultValues.Add(DefaultValues(j));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ILevelPlayInfoMappingNightmareSpawnPoint> Pack(FlatBufferBuilder builder, ILevelPlayInfoMappingNightmareSpawnPointT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset varsOffset = default;
		if (_o.Vars != null)
		{
			StringOffset[] array = new StringOffset[_o.Vars.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Vars[i]);
			}
			varsOffset = CreateVarsVector(builder, array);
		}
		VectorOffset defaultValuesOffset = default;
		if (_o.DefaultValues != null)
		{
			int[] data = _o.DefaultValues.ToArray();
			defaultValuesOffset = CreateDefaultValuesVector(builder, data);
		}
		return CreateILevelPlayInfoMappingNightmareSpawnPoint(builder, _o.Type, _o.LevelPlayId, varsOffset, defaultValuesOffset, _o.NullMask);
	}
}
