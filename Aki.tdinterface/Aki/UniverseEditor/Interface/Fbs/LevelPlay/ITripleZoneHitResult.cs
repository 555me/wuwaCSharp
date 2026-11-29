using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ITripleZoneHitResult : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDartSkillResultType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDartSkillResultType.NoBust;
			}
			return (EDartSkillResultType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Probability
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

	public int ZonesTypeLength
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

	public int ZonesLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITripleZoneHitResult GetRootAsITripleZoneHitResult(ByteBuffer _bb)
	{
		return GetRootAsITripleZoneHitResult(_bb, default);
	}

	public static ITripleZoneHitResult GetRootAsITripleZoneHitResult(ByteBuffer _bb, ITripleZoneHitResult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITripleZoneHitResult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TDartboardZone ZonesType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TDartboardZone.NONE;
		}
		return (TDartboardZone)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TDartboardZone> GetZonesTypeBytes()
	{
		return __p.__vector_as_span<TDartboardZone>(8, 1);
	}

	public TDartboardZone[] GetZonesTypeArray()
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

	public TTable? Zones<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<ITripleZoneHitResult> CreateITripleZoneHitResult(FlatBufferBuilder builder, EDartSkillResultType Type = EDartSkillResultType.NoBust, int Probability = 0, VectorOffset Zones_typeOffset = default(VectorOffset), VectorOffset ZonesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddZones(builder, ZonesOffset);
		AddZonesType(builder, Zones_typeOffset);
		AddProbability(builder, Probability);
		AddType(builder, Type);
		return EndITripleZoneHitResult(builder);
	}

	public static void StartITripleZoneHitResult(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EDartSkillResultType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddProbability(FlatBufferBuilder builder, int probability)
	{
		builder.AddInt(1, probability, 0);
	}

	public static void AddZonesType(FlatBufferBuilder builder, VectorOffset zonesTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, zonesTypeOffset.Value, 0);
	}

	public static VectorOffset CreateZonesTypeVector(FlatBufferBuilder builder, TDartboardZone[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateZonesTypeVectorBlock(FlatBufferBuilder builder, TDartboardZone[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TDartboardZone>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateZonesTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TDartboardZone> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TDartboardZone>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateZonesTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TDartboardZone>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartZonesTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddZones(FlatBufferBuilder builder, VectorOffset zonesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, zonesOffset.Value, 0);
	}

	public static VectorOffset CreateZonesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateZonesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateZonesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateZonesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartZonesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ITripleZoneHitResult> EndITripleZoneHitResult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITripleZoneHitResult>(builder.EndTable());
	}

	public ITripleZoneHitResultT UnPack()
	{
		ITripleZoneHitResultT tripleZoneHitResultT = new ITripleZoneHitResultT();
		UnPackTo(tripleZoneHitResultT);
		return tripleZoneHitResultT;
	}

	public void UnPackTo(ITripleZoneHitResultT _o)
	{
		_o.Type = Type;
		_o.Probability = Probability;
		_o.Zones = new List<TDartboardZoneUnion>();
		for (int i = 0; i < ZonesLength; i++)
		{
			TDartboardZoneUnion tDartboardZoneUnion = new TDartboardZoneUnion();
			tDartboardZoneUnion.Type = ZonesType(i);
			switch (ZonesType(i))
			{
			case TDartboardZone.ICenterBullZone:
				tDartboardZoneUnion.Value = (this.Zones<ICenterBullZone>(i).HasValue ? this.Zones<ICenterBullZone>(i).Value.UnPack() : null);
				break;
			case TDartboardZone.IDoubleScoreZone:
				tDartboardZoneUnion.Value = (this.Zones<IDoubleScoreZone>(i).HasValue ? this.Zones<IDoubleScoreZone>(i).Value.UnPack() : null);
				break;
			case TDartboardZone.IOuterBullZone:
				tDartboardZoneUnion.Value = (this.Zones<IOuterBullZone>(i).HasValue ? this.Zones<IOuterBullZone>(i).Value.UnPack() : null);
				break;
			case TDartboardZone.ISingleScoreZone:
				tDartboardZoneUnion.Value = (this.Zones<ISingleScoreZone>(i).HasValue ? this.Zones<ISingleScoreZone>(i).Value.UnPack() : null);
				break;
			case TDartboardZone.ITripleScoreZone:
				tDartboardZoneUnion.Value = (this.Zones<ITripleScoreZone>(i).HasValue ? this.Zones<ITripleScoreZone>(i).Value.UnPack() : null);
				break;
			}
			_o.Zones.Add(tDartboardZoneUnion);
		}
	}

	public static Offset<ITripleZoneHitResult> Pack(FlatBufferBuilder builder, ITripleZoneHitResultT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset zones_typeOffset = default;
		if (_o.Zones != null)
		{
			TDartboardZone[] array = new TDartboardZone[_o.Zones.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.Zones[i].Type;
			}
			zones_typeOffset = CreateZonesTypeVector(builder, array);
		}
		VectorOffset zonesOffset = default;
		if (_o.Zones != null)
		{
			int[] array2 = new int[_o.Zones.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TDartboardZoneUnion.Pack(builder, _o.Zones[j]);
			}
			zonesOffset = CreateZonesVector(builder, array2);
		}
		return CreateITripleZoneHitResult(builder, _o.Type, _o.Probability, zones_typeOffset, zonesOffset);
	}
}
