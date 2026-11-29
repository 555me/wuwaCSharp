using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyTargetSceneItemAttributeTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EChangeEntityPrefabPerformanceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EChangeEntityPrefabPerformanceType.Target;
			}
			return (EChangeEntityPrefabPerformanceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsAddTag
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int PerformanceTagLength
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

	public int EntityIdsLength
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

	public static IModifyTargetSceneItemAttributeTag GetRootAsIModifyTargetSceneItemAttributeTag(ByteBuffer _bb)
	{
		return GetRootAsIModifyTargetSceneItemAttributeTag(_bb, default);
	}

	public static IModifyTargetSceneItemAttributeTag GetRootAsIModifyTargetSceneItemAttributeTag(ByteBuffer _bb, IModifyTargetSceneItemAttributeTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyTargetSceneItemAttributeTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PerformanceTag(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPerformanceTagBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetPerformanceTagArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public int EntityIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetEntityIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<IModifyTargetSceneItemAttributeTag> CreateIModifyTargetSceneItemAttributeTag(FlatBufferBuilder builder, EChangeEntityPrefabPerformanceType Type = EChangeEntityPrefabPerformanceType.Target, bool IsAddTag = false, VectorOffset PerformanceTagOffset = default(VectorOffset), VectorOffset EntityIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddEntityIds(builder, EntityIdsOffset);
		AddPerformanceTag(builder, PerformanceTagOffset);
		AddIsAddTag(builder, IsAddTag);
		AddType(builder, Type);
		return EndIModifyTargetSceneItemAttributeTag(builder);
	}

	public static void StartIModifyTargetSceneItemAttributeTag(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EChangeEntityPrefabPerformanceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsAddTag(FlatBufferBuilder builder, bool isAddTag)
	{
		builder.AddBool(1, isAddTag, false);
	}

	public static void AddPerformanceTag(FlatBufferBuilder builder, VectorOffset performanceTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, performanceTagOffset.Value, 0);
	}

	public static VectorOffset CreatePerformanceTagVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceTagVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceTagVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePerformanceTagVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPerformanceTagVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddEntityIds(FlatBufferBuilder builder, VectorOffset entityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, entityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IModifyTargetSceneItemAttributeTag> EndIModifyTargetSceneItemAttributeTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModifyTargetSceneItemAttributeTag>(builder.EndTable());
	}

	public IModifyTargetSceneItemAttributeTagT UnPack()
	{
		IModifyTargetSceneItemAttributeTagT modifyTargetSceneItemAttributeTagT = new IModifyTargetSceneItemAttributeTagT();
		UnPackTo(modifyTargetSceneItemAttributeTagT);
		return modifyTargetSceneItemAttributeTagT;
	}

	public void UnPackTo(IModifyTargetSceneItemAttributeTagT _o)
	{
		_o.Type = Type;
		_o.IsAddTag = IsAddTag;
		_o.PerformanceTag = new List<int>();
		for (int i = 0; i < PerformanceTagLength; i++)
		{
			_o.PerformanceTag.Add(PerformanceTag(i));
		}
		_o.EntityIds = new List<int>();
		for (int j = 0; j < EntityIdsLength; j++)
		{
			_o.EntityIds.Add(EntityIds(j));
		}
	}

	public static Offset<IModifyTargetSceneItemAttributeTag> Pack(FlatBufferBuilder builder, IModifyTargetSceneItemAttributeTagT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset performanceTagOffset = default;
		if (_o.PerformanceTag != null)
		{
			int[] data = _o.PerformanceTag.ToArray();
			performanceTagOffset = CreatePerformanceTagVector(builder, data);
		}
		VectorOffset entityIdsOffset = default;
		if (_o.EntityIds != null)
		{
			int[] data2 = _o.EntityIds.ToArray();
			entityIdsOffset = CreateEntityIdsVector(builder, data2);
		}
		return CreateIModifyTargetSceneItemAttributeTag(builder, _o.Type, _o.IsAddTag, performanceTagOffset, entityIdsOffset);
	}
}
