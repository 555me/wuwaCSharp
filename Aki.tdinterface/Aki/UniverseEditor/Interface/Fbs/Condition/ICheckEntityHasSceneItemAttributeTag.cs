using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckEntityHasSceneItemAttributeTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECheckEntityPerformanceAttributeType CheckType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECheckEntityPerformanceAttributeType.MatchAll;
			}
			return (ECheckEntityPerformanceAttributeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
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

	public int TagsLength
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

	public static ICheckEntityHasSceneItemAttributeTag GetRootAsICheckEntityHasSceneItemAttributeTag(ByteBuffer _bb)
	{
		return GetRootAsICheckEntityHasSceneItemAttributeTag(_bb, default);
	}

	public static ICheckEntityHasSceneItemAttributeTag GetRootAsICheckEntityHasSceneItemAttributeTag(ByteBuffer _bb, ICheckEntityHasSceneItemAttributeTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckEntityHasSceneItemAttributeTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Tags(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTagsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetTagsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public static Offset<ICheckEntityHasSceneItemAttributeTag> CreateICheckEntityHasSceneItemAttributeTag(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECheckEntityPerformanceAttributeType CheckType = ECheckEntityPerformanceAttributeType.MatchAll, int EntityId = 0, VectorOffset TagsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTags(builder, TagsOffset);
		AddEntityId(builder, EntityId);
		AddCheckType(builder, CheckType);
		AddType(builder, Type);
		return EndICheckEntityHasSceneItemAttributeTag(builder);
	}

	public static void StartICheckEntityHasSceneItemAttributeTag(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCheckType(FlatBufferBuilder builder, ECheckEntityPerformanceAttributeType checkType)
	{
		builder.AddByte(1, (byte)checkType, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(2, entityId, 0);
	}

	public static void AddTags(FlatBufferBuilder builder, VectorOffset tagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, tagsOffset.Value, 0);
	}

	public static VectorOffset CreateTagsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTagsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTagsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICheckEntityHasSceneItemAttributeTag> EndICheckEntityHasSceneItemAttributeTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckEntityHasSceneItemAttributeTag>(builder.EndTable());
	}

	public ICheckEntityHasSceneItemAttributeTagT UnPack()
	{
		ICheckEntityHasSceneItemAttributeTagT checkEntityHasSceneItemAttributeTagT = new ICheckEntityHasSceneItemAttributeTagT();
		UnPackTo(checkEntityHasSceneItemAttributeTagT);
		return checkEntityHasSceneItemAttributeTagT;
	}

	public void UnPackTo(ICheckEntityHasSceneItemAttributeTagT _o)
	{
		_o.Type = Type;
		_o.CheckType = CheckType;
		_o.EntityId = EntityId;
		_o.Tags = new List<int>();
		for (int i = 0; i < TagsLength; i++)
		{
			_o.Tags.Add(Tags(i));
		}
	}

	public static Offset<ICheckEntityHasSceneItemAttributeTag> Pack(FlatBufferBuilder builder, ICheckEntityHasSceneItemAttributeTagT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset tagsOffset = default;
		if (_o.Tags != null)
		{
			int[] data = _o.Tags.ToArray();
			tagsOffset = CreateTagsVector(builder, data);
		}
		return CreateICheckEntityHasSceneItemAttributeTag(builder, _o.Type, _o.CheckType, _o.EntityId, tagsOffset);
	}
}
