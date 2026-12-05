using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPullingCategoryMatchingFoundation : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPullingFoundation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPullingFoundation.CategoryMatching;
			}
			return (EPullingFoundation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int InitMatchEntity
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

	public int MatchingConfigsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IPullingCategoryMatchingFoundation GetRootAsIPullingCategoryMatchingFoundation(ByteBuffer _bb)
	{
		return GetRootAsIPullingCategoryMatchingFoundation(_bb, default);
	}

	public static IPullingCategoryMatchingFoundation GetRootAsIPullingCategoryMatchingFoundation(ByteBuffer _bb, IPullingCategoryMatchingFoundation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPullingCategoryMatchingFoundation __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICategoryMatchingConfigBase? MatchingConfigs(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(ICategoryMatchingConfigBase).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPullingCategoryMatchingFoundation> CreateIPullingCategoryMatchingFoundation(FlatBufferBuilder builder, EPullingFoundation Type = EPullingFoundation.CategoryMatching, int InitMatchEntity = 0, VectorOffset MatchingConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMatchingConfigs(builder, MatchingConfigsOffset);
		AddInitMatchEntity(builder, InitMatchEntity);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIPullingCategoryMatchingFoundation(builder);
	}

	public static void StartIPullingCategoryMatchingFoundation(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EPullingFoundation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddInitMatchEntity(FlatBufferBuilder builder, int initMatchEntity)
	{
		builder.AddInt(1, initMatchEntity, 0);
	}

	public static void AddMatchingConfigs(FlatBufferBuilder builder, VectorOffset matchingConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, matchingConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateMatchingConfigsVector(FlatBufferBuilder builder, Offset<ICategoryMatchingConfigBase>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchingConfigsVectorBlock(FlatBufferBuilder builder, Offset<ICategoryMatchingConfigBase>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICategoryMatchingConfigBase>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchingConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICategoryMatchingConfigBase>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICategoryMatchingConfigBase>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchingConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICategoryMatchingConfigBase>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchingConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IPullingCategoryMatchingFoundation> EndIPullingCategoryMatchingFoundation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPullingCategoryMatchingFoundation>(builder.EndTable());
	}

	public IPullingCategoryMatchingFoundationT UnPack()
	{
		IPullingCategoryMatchingFoundationT pullingCategoryMatchingFoundationT = new IPullingCategoryMatchingFoundationT();
		UnPackTo(pullingCategoryMatchingFoundationT);
		return pullingCategoryMatchingFoundationT;
	}

	public void UnPackTo(IPullingCategoryMatchingFoundationT _o)
	{
		_o.Type = Type;
		_o.InitMatchEntity = InitMatchEntity;
		_o.MatchingConfigs = new List<ICategoryMatchingConfigBaseT>();
		for (int i = 0; i < MatchingConfigsLength; i++)
		{
			_o.MatchingConfigs.Add(MatchingConfigs(i).HasValue ? MatchingConfigs(i).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IPullingCategoryMatchingFoundation> Pack(FlatBufferBuilder builder, IPullingCategoryMatchingFoundationT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset matchingConfigsOffset = default;
		if (_o.MatchingConfigs != null)
		{
			Offset<ICategoryMatchingConfigBase>[] array = new Offset<ICategoryMatchingConfigBase>[_o.MatchingConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICategoryMatchingConfigBase.Pack(builder, _o.MatchingConfigs[i]);
			}
			matchingConfigsOffset = CreateMatchingConfigsVector(builder, array);
		}
		return CreateIPullingCategoryMatchingFoundation(builder, _o.Type, _o.InitMatchEntity, matchingConfigsOffset, _o.NullMask);
	}
}
