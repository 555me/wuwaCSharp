using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IGroupAiCommunicateRemoveTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGroupAiCommunicateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGroupAiCommunicateType.AddTag;
			}
			return (EGroupAiCommunicateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TagsLength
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

	public static IGroupAiCommunicateRemoveTag GetRootAsIGroupAiCommunicateRemoveTag(ByteBuffer _bb)
	{
		return GetRootAsIGroupAiCommunicateRemoveTag(_bb, default);
	}

	public static IGroupAiCommunicateRemoveTag GetRootAsIGroupAiCommunicateRemoveTag(ByteBuffer _bb, IGroupAiCommunicateRemoveTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupAiCommunicateRemoveTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public string Tags(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public static Offset<IGroupAiCommunicateRemoveTag> CreateIGroupAiCommunicateRemoveTag(FlatBufferBuilder builder, EGroupAiCommunicateType Type = EGroupAiCommunicateType.AddTag, VectorOffset TagsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddTags(builder, TagsOffset);
		AddType(builder, Type);
		return EndIGroupAiCommunicateRemoveTag(builder);
	}

	public static void StartIGroupAiCommunicateRemoveTag(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGroupAiCommunicateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTags(FlatBufferBuilder builder, VectorOffset tagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, tagsOffset.Value, 0);
	}

	public static VectorOffset CreateTagsVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateTagsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateTagsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartTagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IGroupAiCommunicateRemoveTag> EndIGroupAiCommunicateRemoveTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGroupAiCommunicateRemoveTag>(builder.EndTable());
	}

	public IGroupAiCommunicateRemoveTagT UnPack()
	{
		IGroupAiCommunicateRemoveTagT groupAiCommunicateRemoveTagT = new IGroupAiCommunicateRemoveTagT();
		UnPackTo(groupAiCommunicateRemoveTagT);
		return groupAiCommunicateRemoveTagT;
	}

	public void UnPackTo(IGroupAiCommunicateRemoveTagT _o)
	{
		_o.Type = Type;
		_o.Tags = new List<string>();
		for (int i = 0; i < TagsLength; i++)
		{
			_o.Tags.Add(Tags(i));
		}
	}

	public static Offset<IGroupAiCommunicateRemoveTag> Pack(FlatBufferBuilder builder, IGroupAiCommunicateRemoveTagT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset tagsOffset = default;
		if (_o.Tags != null)
		{
			StringOffset[] array = new StringOffset[_o.Tags.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = builder.CreateString(_o.Tags[i]);
			}
			tagsOffset = CreateTagsVector(builder, array);
		}
		return CreateIGroupAiCommunicateRemoveTag(builder, _o.Type, tagsOffset);
	}
}
