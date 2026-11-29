using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IDartThrowStrategy : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int FinalRoundZonesTypeLength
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

	public int FinalRoundZonesLength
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

	public int CatchUpZonesTypeLength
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

	public int CatchUpZonesLength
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

	public int NormalZonesTypeLength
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

	public int NormalZonesLength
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

	public IDartStrategyError? Error
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IDartStrategyError).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDartThrowStrategy GetRootAsIDartThrowStrategy(ByteBuffer _bb)
	{
		return GetRootAsIDartThrowStrategy(_bb, default);
	}

	public static IDartThrowStrategy GetRootAsIDartThrowStrategy(ByteBuffer _bb, IDartThrowStrategy obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDartThrowStrategy __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TDartboardZone FinalRoundZonesType(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return TDartboardZone.NONE;
		}
		return (TDartboardZone)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TDartboardZone> GetFinalRoundZonesTypeBytes()
	{
		return __p.__vector_as_span<TDartboardZone>(4, 1);
	}

	public TDartboardZone[] GetFinalRoundZonesTypeArray()
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TDartboardZone[] array = new TDartboardZone[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TDartboardZone)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? FinalRoundZones<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TDartboardZone CatchUpZonesType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TDartboardZone.NONE;
		}
		return (TDartboardZone)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TDartboardZone> GetCatchUpZonesTypeBytes()
	{
		return __p.__vector_as_span<TDartboardZone>(8, 1);
	}

	public TDartboardZone[] GetCatchUpZonesTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TDartboardZone[] array = new TDartboardZone[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TDartboardZone)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? CatchUpZones<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public TDartboardZone NormalZonesType(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return TDartboardZone.NONE;
		}
		return (TDartboardZone)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TDartboardZone> GetNormalZonesTypeBytes()
	{
		return __p.__vector_as_span<TDartboardZone>(12, 1);
	}

	public TDartboardZone[] GetNormalZonesTypeArray()
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TDartboardZone[] array = new TDartboardZone[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TDartboardZone)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? NormalZones<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IDartThrowStrategy> CreateIDartThrowStrategy(FlatBufferBuilder builder, VectorOffset FinalRoundZones_typeOffset = default(VectorOffset), VectorOffset FinalRoundZonesOffset = default(VectorOffset), VectorOffset CatchUpZones_typeOffset = default(VectorOffset), VectorOffset CatchUpZonesOffset = default(VectorOffset), VectorOffset NormalZones_typeOffset = default(VectorOffset), VectorOffset NormalZonesOffset = default(VectorOffset), Offset<IDartStrategyError> ErrorOffset = default(Offset<IDartStrategyError>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddError(builder, ErrorOffset);
		AddNormalZones(builder, NormalZonesOffset);
		AddNormalZonesType(builder, NormalZones_typeOffset);
		AddCatchUpZones(builder, CatchUpZonesOffset);
		AddCatchUpZonesType(builder, CatchUpZones_typeOffset);
		AddFinalRoundZones(builder, FinalRoundZonesOffset);
		AddFinalRoundZonesType(builder, FinalRoundZones_typeOffset);
		return EndIDartThrowStrategy(builder);
	}

	public static void StartIDartThrowStrategy(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddFinalRoundZonesType(FlatBufferBuilder builder, VectorOffset finalRoundZonesTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, finalRoundZonesTypeOffset.Value, 0);
	}

	public static VectorOffset CreateFinalRoundZonesTypeVector(FlatBufferBuilder builder, TDartboardZone[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFinalRoundZonesTypeVectorBlock(FlatBufferBuilder builder, TDartboardZone[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TDartboardZone>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinalRoundZonesTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TDartboardZone> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TDartboardZone>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinalRoundZonesTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TDartboardZone>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFinalRoundZonesTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddFinalRoundZones(FlatBufferBuilder builder, VectorOffset finalRoundZonesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, finalRoundZonesOffset.Value, 0);
	}

	public static VectorOffset CreateFinalRoundZonesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFinalRoundZonesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinalRoundZonesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFinalRoundZonesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFinalRoundZonesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCatchUpZonesType(FlatBufferBuilder builder, VectorOffset catchUpZonesTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, catchUpZonesTypeOffset.Value, 0);
	}

	public static VectorOffset CreateCatchUpZonesTypeVector(FlatBufferBuilder builder, TDartboardZone[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCatchUpZonesTypeVectorBlock(FlatBufferBuilder builder, TDartboardZone[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TDartboardZone>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCatchUpZonesTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TDartboardZone> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TDartboardZone>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCatchUpZonesTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TDartboardZone>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCatchUpZonesTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddCatchUpZones(FlatBufferBuilder builder, VectorOffset catchUpZonesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, catchUpZonesOffset.Value, 0);
	}

	public static VectorOffset CreateCatchUpZonesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCatchUpZonesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCatchUpZonesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCatchUpZonesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCatchUpZonesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNormalZonesType(FlatBufferBuilder builder, VectorOffset normalZonesTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, normalZonesTypeOffset.Value, 0);
	}

	public static VectorOffset CreateNormalZonesTypeVector(FlatBufferBuilder builder, TDartboardZone[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNormalZonesTypeVectorBlock(FlatBufferBuilder builder, TDartboardZone[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TDartboardZone>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNormalZonesTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TDartboardZone> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TDartboardZone>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNormalZonesTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TDartboardZone>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNormalZonesTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddNormalZones(FlatBufferBuilder builder, VectorOffset normalZonesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, normalZonesOffset.Value, 0);
	}

	public static VectorOffset CreateNormalZonesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNormalZonesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNormalZonesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNormalZonesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNormalZonesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddError(FlatBufferBuilder builder, Offset<IDartStrategyError> errorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, errorOffset.Value, 0);
	}

	public static Offset<IDartThrowStrategy> EndIDartThrowStrategy(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDartThrowStrategy>(builder.EndTable());
	}

	public IDartThrowStrategyT UnPack()
	{
		IDartThrowStrategyT dartThrowStrategyT = new IDartThrowStrategyT();
		UnPackTo(dartThrowStrategyT);
		return dartThrowStrategyT;
	}

	public void UnPackTo(IDartThrowStrategyT _o)
	{
		_o.FinalRoundZones = new List<TDartboardZoneUnion>();
		for (int i = 0; i < FinalRoundZonesLength; i++)
		{
			TDartboardZoneUnion tDartboardZoneUnion = new TDartboardZoneUnion();
			tDartboardZoneUnion.Type = FinalRoundZonesType(i);
			switch (FinalRoundZonesType(i))
			{
			case TDartboardZone.ICenterBullZone:
				tDartboardZoneUnion.Value = (this.FinalRoundZones<ICenterBullZone>(i).HasValue ? this.FinalRoundZones<ICenterBullZone>(i).Value.UnPack() : null);
				break;
			case TDartboardZone.IDoubleScoreZone:
				tDartboardZoneUnion.Value = (this.FinalRoundZones<IDoubleScoreZone>(i).HasValue ? this.FinalRoundZones<IDoubleScoreZone>(i).Value.UnPack() : null);
				break;
			case TDartboardZone.IOuterBullZone:
				tDartboardZoneUnion.Value = (this.FinalRoundZones<IOuterBullZone>(i).HasValue ? this.FinalRoundZones<IOuterBullZone>(i).Value.UnPack() : null);
				break;
			case TDartboardZone.ISingleScoreZone:
				tDartboardZoneUnion.Value = (this.FinalRoundZones<ISingleScoreZone>(i).HasValue ? this.FinalRoundZones<ISingleScoreZone>(i).Value.UnPack() : null);
				break;
			case TDartboardZone.ITripleScoreZone:
				tDartboardZoneUnion.Value = (this.FinalRoundZones<ITripleScoreZone>(i).HasValue ? this.FinalRoundZones<ITripleScoreZone>(i).Value.UnPack() : null);
				break;
			}
			_o.FinalRoundZones.Add(tDartboardZoneUnion);
		}
		_o.CatchUpZones = new List<TDartboardZoneUnion>();
		for (int j = 0; j < CatchUpZonesLength; j++)
		{
			TDartboardZoneUnion tDartboardZoneUnion2 = new TDartboardZoneUnion();
			tDartboardZoneUnion2.Type = CatchUpZonesType(j);
			switch (CatchUpZonesType(j))
			{
			case TDartboardZone.ICenterBullZone:
				tDartboardZoneUnion2.Value = (this.CatchUpZones<ICenterBullZone>(j).HasValue ? this.CatchUpZones<ICenterBullZone>(j).Value.UnPack() : null);
				break;
			case TDartboardZone.IDoubleScoreZone:
				tDartboardZoneUnion2.Value = (this.CatchUpZones<IDoubleScoreZone>(j).HasValue ? this.CatchUpZones<IDoubleScoreZone>(j).Value.UnPack() : null);
				break;
			case TDartboardZone.IOuterBullZone:
				tDartboardZoneUnion2.Value = (this.CatchUpZones<IOuterBullZone>(j).HasValue ? this.CatchUpZones<IOuterBullZone>(j).Value.UnPack() : null);
				break;
			case TDartboardZone.ISingleScoreZone:
				tDartboardZoneUnion2.Value = (this.CatchUpZones<ISingleScoreZone>(j).HasValue ? this.CatchUpZones<ISingleScoreZone>(j).Value.UnPack() : null);
				break;
			case TDartboardZone.ITripleScoreZone:
				tDartboardZoneUnion2.Value = (this.CatchUpZones<ITripleScoreZone>(j).HasValue ? this.CatchUpZones<ITripleScoreZone>(j).Value.UnPack() : null);
				break;
			}
			_o.CatchUpZones.Add(tDartboardZoneUnion2);
		}
		_o.NormalZones = new List<TDartboardZoneUnion>();
		for (int k = 0; k < NormalZonesLength; k++)
		{
			TDartboardZoneUnion tDartboardZoneUnion3 = new TDartboardZoneUnion();
			tDartboardZoneUnion3.Type = NormalZonesType(k);
			switch (NormalZonesType(k))
			{
			case TDartboardZone.ICenterBullZone:
				tDartboardZoneUnion3.Value = (this.NormalZones<ICenterBullZone>(k).HasValue ? this.NormalZones<ICenterBullZone>(k).Value.UnPack() : null);
				break;
			case TDartboardZone.IDoubleScoreZone:
				tDartboardZoneUnion3.Value = (this.NormalZones<IDoubleScoreZone>(k).HasValue ? this.NormalZones<IDoubleScoreZone>(k).Value.UnPack() : null);
				break;
			case TDartboardZone.IOuterBullZone:
				tDartboardZoneUnion3.Value = (this.NormalZones<IOuterBullZone>(k).HasValue ? this.NormalZones<IOuterBullZone>(k).Value.UnPack() : null);
				break;
			case TDartboardZone.ISingleScoreZone:
				tDartboardZoneUnion3.Value = (this.NormalZones<ISingleScoreZone>(k).HasValue ? this.NormalZones<ISingleScoreZone>(k).Value.UnPack() : null);
				break;
			case TDartboardZone.ITripleScoreZone:
				tDartboardZoneUnion3.Value = (this.NormalZones<ITripleScoreZone>(k).HasValue ? this.NormalZones<ITripleScoreZone>(k).Value.UnPack() : null);
				break;
			}
			_o.NormalZones.Add(tDartboardZoneUnion3);
		}
		_o.Error = (Error.HasValue ? Error.Value.UnPack() : null);
	}

	public static Offset<IDartThrowStrategy> Pack(FlatBufferBuilder builder, IDartThrowStrategyT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset finalRoundZones_typeOffset = default;
		if (_o.FinalRoundZones != null)
		{
			TDartboardZone[] array = new TDartboardZone[_o.FinalRoundZones.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.FinalRoundZones[i].Type;
			}
			finalRoundZones_typeOffset = CreateFinalRoundZonesTypeVector(builder, array);
		}
		VectorOffset finalRoundZonesOffset = default;
		if (_o.FinalRoundZones != null)
		{
			int[] array2 = new int[_o.FinalRoundZones.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TDartboardZoneUnion.Pack(builder, _o.FinalRoundZones[j]);
			}
			finalRoundZonesOffset = CreateFinalRoundZonesVector(builder, array2);
		}
		VectorOffset catchUpZones_typeOffset = default;
		if (_o.CatchUpZones != null)
		{
			TDartboardZone[] array3 = new TDartboardZone[_o.CatchUpZones.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = _o.CatchUpZones[k].Type;
			}
			catchUpZones_typeOffset = CreateCatchUpZonesTypeVector(builder, array3);
		}
		VectorOffset catchUpZonesOffset = default;
		if (_o.CatchUpZones != null)
		{
			int[] array4 = new int[_o.CatchUpZones.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = TDartboardZoneUnion.Pack(builder, _o.CatchUpZones[l]);
			}
			catchUpZonesOffset = CreateCatchUpZonesVector(builder, array4);
		}
		VectorOffset normalZones_typeOffset = default;
		if (_o.NormalZones != null)
		{
			TDartboardZone[] array5 = new TDartboardZone[_o.NormalZones.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = _o.NormalZones[m].Type;
			}
			normalZones_typeOffset = CreateNormalZonesTypeVector(builder, array5);
		}
		VectorOffset normalZonesOffset = default;
		if (_o.NormalZones != null)
		{
			int[] array6 = new int[_o.NormalZones.Count];
			for (int n = 0; n < array6.Length; n++)
			{
				array6[n] = TDartboardZoneUnion.Pack(builder, _o.NormalZones[n]);
			}
			normalZonesOffset = CreateNormalZonesVector(builder, array6);
		}
		Offset<IDartStrategyError> errorOffset = ((_o.Error == null) ? default(Offset<IDartStrategyError>) : IDartStrategyError.Pack(builder, _o.Error));
		return CreateIDartThrowStrategy(builder, finalRoundZones_typeOffset, finalRoundZonesOffset, catchUpZones_typeOffset, catchUpZonesOffset, normalZones_typeOffset, normalZonesOffset, errorOffset);
	}
}
