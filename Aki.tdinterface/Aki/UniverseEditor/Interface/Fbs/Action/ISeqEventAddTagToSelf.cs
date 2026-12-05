using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISeqEventAddTagToSelf : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int TagsLength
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISeqEventAddTagToSelf GetRootAsISeqEventAddTagToSelf(ByteBuffer _bb)
	{
		return GetRootAsISeqEventAddTagToSelf(_bb, default);
	}

	public static ISeqEventAddTagToSelf GetRootAsISeqEventAddTagToSelf(ByteBuffer _bb, ISeqEventAddTagToSelf obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISeqEventAddTagToSelf __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Tags(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTagsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetTagsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public static Offset<ISeqEventAddTagToSelf> CreateISeqEventAddTagToSelf(FlatBufferBuilder builder, VectorOffset TagsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddTags(builder, TagsOffset);
		return EndISeqEventAddTagToSelf(builder);
	}

	public static void StartISeqEventAddTagToSelf(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddTags(FlatBufferBuilder builder, VectorOffset tagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, tagsOffset.Value, 0);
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

	public static Offset<ISeqEventAddTagToSelf> EndISeqEventAddTagToSelf(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISeqEventAddTagToSelf>(builder.EndTable());
	}

	public ISeqEventAddTagToSelfT UnPack()
	{
		ISeqEventAddTagToSelfT seqEventAddTagToSelfT = new ISeqEventAddTagToSelfT();
		UnPackTo(seqEventAddTagToSelfT);
		return seqEventAddTagToSelfT;
	}

	public void UnPackTo(ISeqEventAddTagToSelfT _o)
	{
		_o.Tags = new List<int>();
		for (int i = 0; i < TagsLength; i++)
		{
			_o.Tags.Add(Tags(i));
		}
	}

	public static Offset<ISeqEventAddTagToSelf> Pack(FlatBufferBuilder builder, ISeqEventAddTagToSelfT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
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
		return CreateISeqEventAddTagToSelf(builder, tagsOffset);
	}
}
