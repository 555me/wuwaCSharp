using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILookAtBubbleEntityConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int BubbleEntity
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RangeEntitiesLength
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

	public IEntityLookAtPerform? EntityLookAtPerform
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IEntityLookAtPerform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILookAtBubbleEntityConfig GetRootAsILookAtBubbleEntityConfig(ByteBuffer _bb)
	{
		return GetRootAsILookAtBubbleEntityConfig(_bb, default);
	}

	public static ILookAtBubbleEntityConfig GetRootAsILookAtBubbleEntityConfig(ByteBuffer _bb, ILookAtBubbleEntityConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILookAtBubbleEntityConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int RangeEntities(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRangeEntitiesBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetRangeEntitiesArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<ILookAtBubbleEntityConfig> CreateILookAtBubbleEntityConfig(FlatBufferBuilder builder, int BubbleEntity = 0, VectorOffset RangeEntitiesOffset = default(VectorOffset), Offset<IEntityLookAtPerform> EntityLookAtPerformOffset = default(Offset<IEntityLookAtPerform>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEntityLookAtPerform(builder, EntityLookAtPerformOffset);
		AddRangeEntities(builder, RangeEntitiesOffset);
		AddBubbleEntity(builder, BubbleEntity);
		return EndILookAtBubbleEntityConfig(builder);
	}

	public static void StartILookAtBubbleEntityConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddBubbleEntity(FlatBufferBuilder builder, int bubbleEntity)
	{
		builder.AddInt(0, bubbleEntity, 0);
	}

	public static void AddRangeEntities(FlatBufferBuilder builder, VectorOffset rangeEntitiesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rangeEntitiesOffset.Value, 0);
	}

	public static VectorOffset CreateRangeEntitiesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRangeEntitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRangeEntitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEntityLookAtPerform(FlatBufferBuilder builder, Offset<IEntityLookAtPerform> entityLookAtPerformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, entityLookAtPerformOffset.Value, 0);
	}

	public static Offset<ILookAtBubbleEntityConfig> EndILookAtBubbleEntityConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILookAtBubbleEntityConfig>(builder.EndTable());
	}

	public ILookAtBubbleEntityConfigT UnPack()
	{
		ILookAtBubbleEntityConfigT lookAtBubbleEntityConfigT = new ILookAtBubbleEntityConfigT();
		UnPackTo(lookAtBubbleEntityConfigT);
		return lookAtBubbleEntityConfigT;
	}

	public void UnPackTo(ILookAtBubbleEntityConfigT _o)
	{
		_o.BubbleEntity = BubbleEntity;
		_o.RangeEntities = new List<int>();
		for (int i = 0; i < RangeEntitiesLength; i++)
		{
			_o.RangeEntities.Add(RangeEntities(i));
		}
		_o.EntityLookAtPerform = (EntityLookAtPerform.HasValue ? EntityLookAtPerform.Value.UnPack() : null);
	}

	public static Offset<ILookAtBubbleEntityConfig> Pack(FlatBufferBuilder builder, ILookAtBubbleEntityConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset rangeEntitiesOffset = default;
		if (_o.RangeEntities != null)
		{
			int[] data = _o.RangeEntities.ToArray();
			rangeEntitiesOffset = CreateRangeEntitiesVector(builder, data);
		}
		Offset<IEntityLookAtPerform> entityLookAtPerformOffset = ((_o.EntityLookAtPerform == null) ? default(Offset<IEntityLookAtPerform>) : IEntityLookAtPerform.Pack(builder, _o.EntityLookAtPerform));
		return CreateILookAtBubbleEntityConfig(builder, _o.BubbleEntity, rangeEntitiesOffset, entityLookAtPerformOffset);
	}
}
