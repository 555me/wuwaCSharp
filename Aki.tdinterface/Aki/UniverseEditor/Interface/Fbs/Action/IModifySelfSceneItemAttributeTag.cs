using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifySelfSceneItemAttributeTag : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IModifySelfSceneItemAttributeTag GetRootAsIModifySelfSceneItemAttributeTag(ByteBuffer _bb)
	{
		return GetRootAsIModifySelfSceneItemAttributeTag(_bb, default);
	}

	public static IModifySelfSceneItemAttributeTag GetRootAsIModifySelfSceneItemAttributeTag(ByteBuffer _bb, IModifySelfSceneItemAttributeTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifySelfSceneItemAttributeTag __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IModifySelfSceneItemAttributeTag> CreateIModifySelfSceneItemAttributeTag(FlatBufferBuilder builder, EChangeEntityPrefabPerformanceType Type = EChangeEntityPrefabPerformanceType.Target, bool IsAddTag = false, VectorOffset PerformanceTagOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPerformanceTag(builder, PerformanceTagOffset);
		AddIsAddTag(builder, IsAddTag);
		AddType(builder, Type);
		return EndIModifySelfSceneItemAttributeTag(builder);
	}

	public static void StartIModifySelfSceneItemAttributeTag(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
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

	public static Offset<IModifySelfSceneItemAttributeTag> EndIModifySelfSceneItemAttributeTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModifySelfSceneItemAttributeTag>(builder.EndTable());
	}

	public IModifySelfSceneItemAttributeTagT UnPack()
	{
		IModifySelfSceneItemAttributeTagT modifySelfSceneItemAttributeTagT = new IModifySelfSceneItemAttributeTagT();
		UnPackTo(modifySelfSceneItemAttributeTagT);
		return modifySelfSceneItemAttributeTagT;
	}

	public void UnPackTo(IModifySelfSceneItemAttributeTagT _o)
	{
		_o.Type = Type;
		_o.IsAddTag = IsAddTag;
		_o.PerformanceTag = new List<int>();
		for (int i = 0; i < PerformanceTagLength; i++)
		{
			_o.PerformanceTag.Add(PerformanceTag(i));
		}
	}

	public static Offset<IModifySelfSceneItemAttributeTag> Pack(FlatBufferBuilder builder, IModifySelfSceneItemAttributeTagT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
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
		return CreateIModifySelfSceneItemAttributeTag(builder, _o.Type, _o.IsAddTag, performanceTagOffset);
	}
}
