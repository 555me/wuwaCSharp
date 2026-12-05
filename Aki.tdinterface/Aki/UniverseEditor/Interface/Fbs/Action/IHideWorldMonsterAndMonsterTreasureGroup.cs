using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHideWorldMonsterAndMonsterTreasureGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHideType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHideType.WorldMonsterAndMonsterTreasure;
			}
			return (EHideType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int HideRangeEntitiesLength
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

	public static IHideWorldMonsterAndMonsterTreasureGroup GetRootAsIHideWorldMonsterAndMonsterTreasureGroup(ByteBuffer _bb)
	{
		return GetRootAsIHideWorldMonsterAndMonsterTreasureGroup(_bb, default);
	}

	public static IHideWorldMonsterAndMonsterTreasureGroup GetRootAsIHideWorldMonsterAndMonsterTreasureGroup(ByteBuffer _bb, IHideWorldMonsterAndMonsterTreasureGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideWorldMonsterAndMonsterTreasureGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int HideRangeEntities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetHideRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetHideRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IHideWorldMonsterAndMonsterTreasureGroup> CreateIHideWorldMonsterAndMonsterTreasureGroup(FlatBufferBuilder builder, EHideType Type = EHideType.WorldMonsterAndMonsterTreasure, VectorOffset HideRangeEntitiesOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddHideRangeEntities(builder, HideRangeEntitiesOffset);
		AddType(builder, Type);
		return EndIHideWorldMonsterAndMonsterTreasureGroup(builder);
	}

	public static void StartIHideWorldMonsterAndMonsterTreasureGroup(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EHideType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddHideRangeEntities(FlatBufferBuilder builder, VectorOffset hideRangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, hideRangeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateHideRangeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateHideRangeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartHideRangeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IHideWorldMonsterAndMonsterTreasureGroup> EndIHideWorldMonsterAndMonsterTreasureGroup(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHideWorldMonsterAndMonsterTreasureGroup>(builder.EndTable());
	}

	public IHideWorldMonsterAndMonsterTreasureGroupT UnPack()
	{
		IHideWorldMonsterAndMonsterTreasureGroupT hideWorldMonsterAndMonsterTreasureGroupT = new IHideWorldMonsterAndMonsterTreasureGroupT();
		UnPackTo(hideWorldMonsterAndMonsterTreasureGroupT);
		return hideWorldMonsterAndMonsterTreasureGroupT;
	}

	public void UnPackTo(IHideWorldMonsterAndMonsterTreasureGroupT _o)
	{
		_o.Type = Type;
		_o.HideRangeEntities = new List<int>();
		for (int i = 0; i < HideRangeEntitiesLength; i++)
		{
			_o.HideRangeEntities.Add(HideRangeEntities(i));
		}
	}

	public static Offset<IHideWorldMonsterAndMonsterTreasureGroup> Pack(FlatBufferBuilder builder, IHideWorldMonsterAndMonsterTreasureGroupT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset hideRangeEntitiesOffset = default;
		if (_o.HideRangeEntities != null)
		{
			int[] data = _o.HideRangeEntities.ToArray();
			hideRangeEntitiesOffset = CreateHideRangeEntitiesVector(builder, data);
		}
		return CreateIHideWorldMonsterAndMonsterTreasureGroup(builder, _o.Type, hideRangeEntitiesOffset);
	}
}
