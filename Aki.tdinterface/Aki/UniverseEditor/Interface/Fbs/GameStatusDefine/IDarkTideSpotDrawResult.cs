using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.GameStatusDefine;

public struct IDarkTideSpotDrawResult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SpotsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int PoisonCircleGroupsLength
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

	public int Seed
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideSpotDrawResult GetRootAsIDarkTideSpotDrawResult(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideSpotDrawResult(_bb, default);
	}

	public static IDarkTideSpotDrawResult GetRootAsIDarkTideSpotDrawResult(ByteBuffer _bb, IDarkTideSpotDrawResult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideSpotDrawResult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IDarkTideSpotDrawSpot? Spots(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IDarkTideSpotDrawSpot).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public int PoisonCircleGroups(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPoisonCircleGroupsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetPoisonCircleGroupsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IDarkTideSpotDrawResult> CreateIDarkTideSpotDrawResult(FlatBufferBuilder builder, VectorOffset SpotsOffset = default(VectorOffset), VectorOffset PoisonCircleGroupsOffset = default(VectorOffset), int Seed = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSeed(builder, Seed);
		AddPoisonCircleGroups(builder, PoisonCircleGroupsOffset);
		AddSpots(builder, SpotsOffset);
		return EndIDarkTideSpotDrawResult(builder);
	}

	public static void StartIDarkTideSpotDrawResult(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSpots(FlatBufferBuilder builder, VectorOffset spotsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, spotsOffset.Value, 0);
	}

	public static VectorOffset CreateSpotsVector(FlatBufferBuilder builder, Offset<IDarkTideSpotDrawSpot>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSpotsVectorBlock(FlatBufferBuilder builder, Offset<IDarkTideSpotDrawSpot>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IDarkTideSpotDrawSpot>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpotsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IDarkTideSpotDrawSpot>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IDarkTideSpotDrawSpot>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpotsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IDarkTideSpotDrawSpot>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSpotsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPoisonCircleGroups(FlatBufferBuilder builder, VectorOffset poisonCircleGroupsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, poisonCircleGroupsOffset.Value, 0);
	}

	public static VectorOffset CreatePoisonCircleGroupsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePoisonCircleGroupsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePoisonCircleGroupsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePoisonCircleGroupsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPoisonCircleGroupsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSeed(FlatBufferBuilder builder, int seed)
	{
		builder.AddInt(2, seed, 0);
	}

	public static Offset<IDarkTideSpotDrawResult> EndIDarkTideSpotDrawResult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideSpotDrawResult>(builder.EndTable());
	}

	public IDarkTideSpotDrawResultT UnPack()
	{
		IDarkTideSpotDrawResultT darkTideSpotDrawResultT = new IDarkTideSpotDrawResultT();
		UnPackTo(darkTideSpotDrawResultT);
		return darkTideSpotDrawResultT;
	}

	public void UnPackTo(IDarkTideSpotDrawResultT _o)
	{
		_o.Spots = new List<IDarkTideSpotDrawSpotT>();
		for (int i = 0; i < SpotsLength; i++)
		{
			_o.Spots.Add(Spots(i).HasValue ? Spots(i).Value.UnPack() : null);
		}
		_o.PoisonCircleGroups = new List<int>();
		for (int j = 0; j < PoisonCircleGroupsLength; j++)
		{
			_o.PoisonCircleGroups.Add(PoisonCircleGroups(j));
		}
		_o.Seed = Seed;
	}

	public static Offset<IDarkTideSpotDrawResult> Pack(FlatBufferBuilder builder, IDarkTideSpotDrawResultT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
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
		VectorOffset spotsOffset = default;
		if (_o.Spots != null)
		{
			Offset<IDarkTideSpotDrawSpot>[] array = new Offset<IDarkTideSpotDrawSpot>[_o.Spots.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IDarkTideSpotDrawSpot.Pack(builder, _o.Spots[i]);
			}
			spotsOffset = CreateSpotsVector(builder, array);
		}
		VectorOffset poisonCircleGroupsOffset = default;
		if (_o.PoisonCircleGroups != null)
		{
			int[] data = _o.PoisonCircleGroups.ToArray();
			poisonCircleGroupsOffset = CreatePoisonCircleGroupsVector(builder, data);
		}
		return CreateIDarkTideSpotDrawResult(builder, spotsOffset, poisonCircleGroupsOffset, _o.Seed);
	}
}
