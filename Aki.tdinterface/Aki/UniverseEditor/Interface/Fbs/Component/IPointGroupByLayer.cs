using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPointGroupByLayer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPointGroupGenerateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPointGroupGenerateType.Layer;
			}
			return (EPointGroupGenerateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Space
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int LayersLength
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

	public static IPointGroupByLayer GetRootAsIPointGroupByLayer(ByteBuffer _bb)
	{
		return GetRootAsIPointGroupByLayer(_bb, default);
	}

	public static IPointGroupByLayer GetRootAsIPointGroupByLayer(ByteBuffer _bb, IPointGroupByLayer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPointGroupByLayer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IParkourPointLayerConfig? Layers(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return default(IParkourPointLayerConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IPointGroupByLayer> CreateIPointGroupByLayer(FlatBufferBuilder builder, EPointGroupGenerateType Type = EPointGroupGenerateType.Layer, Offset<IVectorInfo> SpaceOffset = default(Offset<IVectorInfo>), VectorOffset LayersOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLayers(builder, LayersOffset);
		AddSpace(builder, SpaceOffset);
		AddType(builder, Type);
		return EndIPointGroupByLayer(builder);
	}

	public static void StartIPointGroupByLayer(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPointGroupGenerateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSpace(FlatBufferBuilder builder, Offset<IVectorInfo> spaceOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, spaceOffset.Value, 0);
	}

	public static void AddLayers(FlatBufferBuilder builder, VectorOffset layersOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, layersOffset.Value, 0);
	}

	public static VectorOffset CreateLayersVector(FlatBufferBuilder builder, Offset<IParkourPointLayerConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateLayersVectorBlock(FlatBufferBuilder builder, Offset<IParkourPointLayerConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IParkourPointLayerConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLayersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IParkourPointLayerConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IParkourPointLayerConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateLayersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IParkourPointLayerConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartLayersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IPointGroupByLayer> EndIPointGroupByLayer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPointGroupByLayer>(builder.EndTable());
	}

	public IPointGroupByLayerT UnPack()
	{
		IPointGroupByLayerT pointGroupByLayerT = new IPointGroupByLayerT();
		UnPackTo(pointGroupByLayerT);
		return pointGroupByLayerT;
	}

	public void UnPackTo(IPointGroupByLayerT _o)
	{
		_o.Type = Type;
		_o.Space = (Space.HasValue ? Space.Value.UnPack() : null);
		_o.Layers = new List<IParkourPointLayerConfigT>();
		for (int i = 0; i < LayersLength; i++)
		{
			_o.Layers.Add(Layers(i).HasValue ? Layers(i).Value.UnPack() : null);
		}
	}

	public static Offset<IPointGroupByLayer> Pack(FlatBufferBuilder builder, IPointGroupByLayerT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> spaceOffset = ((_o.Space == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Space));
		VectorOffset layersOffset = default;
		if (_o.Layers != null)
		{
			Offset<IParkourPointLayerConfig>[] array = new Offset<IParkourPointLayerConfig>[_o.Layers.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IParkourPointLayerConfig.Pack(builder, _o.Layers[i]);
			}
			layersOffset = CreateLayersVector(builder, array);
		}
		return CreateIPointGroupByLayer(builder, _o.Type, spaceOffset, layersOffset);
	}
}
