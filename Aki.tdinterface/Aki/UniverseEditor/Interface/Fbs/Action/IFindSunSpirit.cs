using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFindSunSpirit : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESimpleGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESimpleGameplayType.Cipher;
			}
			return (ESimpleGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Id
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

	public IVectorInfo? Pos
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Direction
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SunSpiritEntityIdsLength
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

	public int TargetLocationIdsLength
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

	public ISunSpiritDifficultyReduction? DifficultyReductionConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(ISunSpiritDifficultyReduction).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFindSunSpirit GetRootAsIFindSunSpirit(ByteBuffer _bb)
	{
		return GetRootAsIFindSunSpirit(_bb, default);
	}

	public static IFindSunSpirit GetRootAsIFindSunSpirit(ByteBuffer _bb, IFindSunSpirit obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFindSunSpirit __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SunSpiritEntityIds(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSunSpiritEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetSunSpiritEntityIdsArray()
	{
		return __p.__vector_as_array<int>(12);
	}

	public int TargetLocationIds(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTargetLocationIdsBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetTargetLocationIdsArray()
	{
		return __p.__vector_as_array<int>(14);
	}

	public static Offset<IFindSunSpirit> CreateIFindSunSpirit(FlatBufferBuilder builder, ESimpleGameplayType Type = ESimpleGameplayType.Cipher, int Id = 0, Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> DirectionOffset = default(Offset<IVectorInfo>), VectorOffset SunSpiritEntityIdsOffset = default(VectorOffset), VectorOffset TargetLocationIdsOffset = default(VectorOffset), Offset<ISunSpiritDifficultyReduction> DifficultyReductionConfigOffset = default(Offset<ISunSpiritDifficultyReduction>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddDifficultyReductionConfig(builder, DifficultyReductionConfigOffset);
		AddTargetLocationIds(builder, TargetLocationIdsOffset);
		AddSunSpiritEntityIds(builder, SunSpiritEntityIdsOffset);
		AddDirection(builder, DirectionOffset);
		AddPos(builder, PosOffset);
		AddId(builder, Id);
		AddType(builder, Type);
		return EndIFindSunSpirit(builder);
	}

	public static void StartIFindSunSpirit(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddType(FlatBufferBuilder builder, ESimpleGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddId(FlatBufferBuilder builder, int id)
	{
		builder.AddInt(1, id, 0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, posOffset.Value, 0);
	}

	public static void AddDirection(FlatBufferBuilder builder, Offset<IVectorInfo> directionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, directionOffset.Value, 0);
	}

	public static void AddSunSpiritEntityIds(FlatBufferBuilder builder, VectorOffset sunSpiritEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, sunSpiritEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateSunSpiritEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSunSpiritEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSunSpiritEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSunSpiritEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSunSpiritEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTargetLocationIds(FlatBufferBuilder builder, VectorOffset targetLocationIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, targetLocationIdsOffset.Value, 0);
	}

	public static VectorOffset CreateTargetLocationIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetLocationIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetLocationIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTargetLocationIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTargetLocationIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddDifficultyReductionConfig(FlatBufferBuilder builder, Offset<ISunSpiritDifficultyReduction> difficultyReductionConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, difficultyReductionConfigOffset.Value, 0);
	}

	public static Offset<IFindSunSpirit> EndIFindSunSpirit(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFindSunSpirit>(builder.EndTable());
	}

	public IFindSunSpiritT UnPack()
	{
		IFindSunSpiritT findSunSpiritT = new IFindSunSpiritT();
		UnPackTo(findSunSpiritT);
		return findSunSpiritT;
	}

	public void UnPackTo(IFindSunSpiritT _o)
	{
		_o.Type = Type;
		_o.Id = Id;
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
		_o.Direction = (Direction.HasValue ? Direction.Value.UnPack() : null);
		_o.SunSpiritEntityIds = new List<int>();
		for (int i = 0; i < SunSpiritEntityIdsLength; i++)
		{
			_o.SunSpiritEntityIds.Add(SunSpiritEntityIds(i));
		}
		_o.TargetLocationIds = new List<int>();
		for (int j = 0; j < TargetLocationIdsLength; j++)
		{
			_o.TargetLocationIds.Add(TargetLocationIds(j));
		}
		_o.DifficultyReductionConfig = (DifficultyReductionConfig.HasValue ? DifficultyReductionConfig.Value.UnPack() : null);
	}

	public static Offset<IFindSunSpirit> Pack(FlatBufferBuilder builder, IFindSunSpiritT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		Offset<IVectorInfo> directionOffset = ((_o.Direction == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Direction));
		VectorOffset sunSpiritEntityIdsOffset = default;
		if (_o.SunSpiritEntityIds != null)
		{
			int[] data = _o.SunSpiritEntityIds.ToArray();
			sunSpiritEntityIdsOffset = CreateSunSpiritEntityIdsVector(builder, data);
		}
		VectorOffset targetLocationIdsOffset = default;
		if (_o.TargetLocationIds != null)
		{
			int[] data2 = _o.TargetLocationIds.ToArray();
			targetLocationIdsOffset = CreateTargetLocationIdsVector(builder, data2);
		}
		Offset<ISunSpiritDifficultyReduction> difficultyReductionConfigOffset = ((_o.DifficultyReductionConfig == null) ? default(Offset<ISunSpiritDifficultyReduction>) : ISunSpiritDifficultyReduction.Pack(builder, _o.DifficultyReductionConfig));
		return CreateIFindSunSpirit(builder, _o.Type, _o.Id, posOffset, directionOffset, sunSpiritEntityIdsOffset, targetLocationIdsOffset, difficultyReductionConfigOffset);
	}
}
