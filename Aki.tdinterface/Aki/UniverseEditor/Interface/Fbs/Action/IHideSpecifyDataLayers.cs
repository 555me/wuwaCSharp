using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IHideSpecifyDataLayers : IFlatbufferObject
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

	public int DataLayersLength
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

	public static IHideSpecifyDataLayers GetRootAsIHideSpecifyDataLayers(ByteBuffer _bb)
	{
		return GetRootAsIHideSpecifyDataLayers(_bb, default);
	}

	public static IHideSpecifyDataLayers GetRootAsIHideSpecifyDataLayers(ByteBuffer _bb, IHideSpecifyDataLayers obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHideSpecifyDataLayers __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int DataLayers(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetDataLayersBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetDataLayersArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public static Offset<IHideSpecifyDataLayers> CreateIHideSpecifyDataLayers(FlatBufferBuilder builder, EHideType Type = EHideType.WorldMonsterAndMonsterTreasure, VectorOffset DataLayersOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddDataLayers(builder, DataLayersOffset);
		AddType(builder, Type);
		return EndIHideSpecifyDataLayers(builder);
	}

	public static void StartIHideSpecifyDataLayers(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EHideType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddDataLayers(FlatBufferBuilder builder, VectorOffset dataLayersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, dataLayersOffset.Value, 0);
	}

	public static VectorOffset CreateDataLayersVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDataLayersVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDataLayersVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDataLayersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDataLayersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IHideSpecifyDataLayers> EndIHideSpecifyDataLayers(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHideSpecifyDataLayers>(builder.EndTable());
	}

	public IHideSpecifyDataLayersT UnPack()
	{
		IHideSpecifyDataLayersT hideSpecifyDataLayersT = new IHideSpecifyDataLayersT();
		UnPackTo(hideSpecifyDataLayersT);
		return hideSpecifyDataLayersT;
	}

	public void UnPackTo(IHideSpecifyDataLayersT _o)
	{
		_o.Type = Type;
		_o.DataLayers = new List<int>();
		for (int i = 0; i < DataLayersLength; i++)
		{
			_o.DataLayers.Add(DataLayers(i));
		}
	}

	public static Offset<IHideSpecifyDataLayers> Pack(FlatBufferBuilder builder, IHideSpecifyDataLayersT _o)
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
		VectorOffset dataLayersOffset = default;
		if (_o.DataLayers != null)
		{
			int[] data = _o.DataLayers.ToArray();
			dataLayersOffset = CreateDataLayersVector(builder, data);
		}
		return CreateIHideSpecifyDataLayers(builder, _o.Type, dataLayersOffset);
	}
}
