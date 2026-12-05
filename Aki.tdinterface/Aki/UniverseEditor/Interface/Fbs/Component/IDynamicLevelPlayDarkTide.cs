using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicLevelPlayDarkTide : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDynamicLevelPlayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDynamicLevelPlayType.DarkTide;
			}
			return (EDynamicLevelPlayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SpotTagsLength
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

	public static IDynamicLevelPlayDarkTide GetRootAsIDynamicLevelPlayDarkTide(ByteBuffer _bb)
	{
		return GetRootAsIDynamicLevelPlayDarkTide(_bb, default);
	}

	public static IDynamicLevelPlayDarkTide GetRootAsIDynamicLevelPlayDarkTide(ByteBuffer _bb, IDynamicLevelPlayDarkTide obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicLevelPlayDarkTide __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int SpotTags(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetSpotTagsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetSpotTagsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IDynamicLevelPlayDarkTide> CreateIDynamicLevelPlayDarkTide(FlatBufferBuilder builder, EDynamicLevelPlayType Type = EDynamicLevelPlayType.DarkTide, VectorOffset SpotTagsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSpotTags(builder, SpotTagsOffset);
		AddType(builder, Type);
		return EndIDynamicLevelPlayDarkTide(builder);
	}

	public static void StartIDynamicLevelPlayDarkTide(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EDynamicLevelPlayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpotTags(FlatBufferBuilder builder, VectorOffset spotTagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, spotTagsOffset.Value, 0);
	}

	public static VectorOffset CreateSpotTagsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateSpotTagsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpotTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateSpotTagsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartSpotTagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IDynamicLevelPlayDarkTide> EndIDynamicLevelPlayDarkTide(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDynamicLevelPlayDarkTide>(builder.EndTable());
	}

	public IDynamicLevelPlayDarkTideT UnPack()
	{
		IDynamicLevelPlayDarkTideT dynamicLevelPlayDarkTideT = new IDynamicLevelPlayDarkTideT();
		UnPackTo(dynamicLevelPlayDarkTideT);
		return dynamicLevelPlayDarkTideT;
	}

	public void UnPackTo(IDynamicLevelPlayDarkTideT _o)
	{
		_o.Type = Type;
		_o.SpotTags = new List<int>();
		for (int i = 0; i < SpotTagsLength; i++)
		{
			_o.SpotTags.Add(SpotTags(i));
		}
	}

	public static Offset<IDynamicLevelPlayDarkTide> Pack(FlatBufferBuilder builder, IDynamicLevelPlayDarkTideT _o)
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
		VectorOffset spotTagsOffset = default;
		if (_o.SpotTags != null)
		{
			int[] data = _o.SpotTags.ToArray();
			spotTagsOffset = CreateSpotTagsVector(builder, data);
		}
		return CreateIDynamicLevelPlayDarkTide(builder, _o.Type, spotTagsOffset);
	}
}
