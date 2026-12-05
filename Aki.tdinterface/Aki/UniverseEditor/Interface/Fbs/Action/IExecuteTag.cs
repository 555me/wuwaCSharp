using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IExecuteTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractEffectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractEffectType.ModifyTipText;
			}
			return (EInteractEffectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int TagsLength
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

	public static IExecuteTag GetRootAsIExecuteTag(ByteBuffer _bb)
	{
		return GetRootAsIExecuteTag(_bb, default);
	}

	public static IExecuteTag GetRootAsIExecuteTag(ByteBuffer _bb, IExecuteTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IExecuteTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Tags(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetTagsBytes()
	{
		return __p.__vector_as_span<int>(8, 4);
	}

	public int[] GetTagsArray()
	{
		return __p.__vector_as_array<int>(8);
	}

	public static Offset<IExecuteTag> CreateIExecuteTag(FlatBufferBuilder builder, EInteractEffectType Type = EInteractEffectType.ModifyTipText, float DelayTime = 0f, VectorOffset TagsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddTags(builder, TagsOffset);
		AddDelayTime(builder, DelayTime);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIExecuteTag(builder);
	}

	public static void StartIExecuteTag(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractEffectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(1, delayTime, 0.0);
	}

	public static void AddTags(FlatBufferBuilder builder, VectorOffset tagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, tagsOffset.Value, 0);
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

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IExecuteTag> EndIExecuteTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IExecuteTag>(builder.EndTable());
	}

	public IExecuteTagT UnPack()
	{
		IExecuteTagT executeTagT = new IExecuteTagT();
		UnPackTo(executeTagT);
		return executeTagT;
	}

	public void UnPackTo(IExecuteTagT _o)
	{
		_o.Type = Type;
		_o.DelayTime = DelayTime;
		_o.Tags = new List<int>();
		for (int i = 0; i < TagsLength; i++)
		{
			_o.Tags.Add(Tags(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IExecuteTag> Pack(FlatBufferBuilder builder, IExecuteTagT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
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
		return CreateIExecuteTag(builder, _o.Type, _o.DelayTime, tagsOffset, _o.NullMask);
	}
}
