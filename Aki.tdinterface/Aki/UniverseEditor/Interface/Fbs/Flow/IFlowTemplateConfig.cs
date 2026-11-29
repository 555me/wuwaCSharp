using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Flow;

public struct IFlowTemplateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int ListLength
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

	public static IFlowTemplateConfig GetRootAsIFlowTemplateConfig(ByteBuffer _bb)
	{
		return GetRootAsIFlowTemplateConfig(_bb, default);
	}

	public static IFlowTemplateConfig GetRootAsIFlowTemplateConfig(ByteBuffer _bb, IFlowTemplateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowTemplateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IFlowTemplateData? List(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IFlowTemplateData).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFlowTemplateConfig> CreateIFlowTemplateConfig(FlatBufferBuilder builder, VectorOffset ListOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddList(builder, ListOffset);
		return EndIFlowTemplateConfig(builder);
	}

	public static void StartIFlowTemplateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddList(FlatBufferBuilder builder, VectorOffset listOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, listOffset.Value, 0);
	}

	public static VectorOffset CreateListVector(FlatBufferBuilder builder, Offset<IFlowTemplateData>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateListVectorBlock(FlatBufferBuilder builder, Offset<IFlowTemplateData>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IFlowTemplateData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateListVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IFlowTemplateData>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IFlowTemplateData>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateListVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IFlowTemplateData>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartListVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IFlowTemplateConfig> EndIFlowTemplateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowTemplateConfig>(builder.EndTable());
	}

	public IFlowTemplateConfigT UnPack()
	{
		IFlowTemplateConfigT flowTemplateConfigT = new IFlowTemplateConfigT();
		UnPackTo(flowTemplateConfigT);
		return flowTemplateConfigT;
	}

	public void UnPackTo(IFlowTemplateConfigT _o)
	{
		_o.List = new List<IFlowTemplateDataT>();
		for (int i = 0; i < ListLength; i++)
		{
			_o.List.Add(List(i).HasValue ? List(i).Value.UnPack() : null);
		}
	}

	public static Offset<IFlowTemplateConfig> Pack(FlatBufferBuilder builder, IFlowTemplateConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset listOffset = default;
		if (_o.List != null)
		{
			Offset<IFlowTemplateData>[] array = new Offset<IFlowTemplateData>[_o.List.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IFlowTemplateData.Pack(builder, _o.List[i]);
			}
			listOffset = CreateListVector(builder, array);
		}
		return CreateIFlowTemplateConfig(builder, listOffset);
	}
}
