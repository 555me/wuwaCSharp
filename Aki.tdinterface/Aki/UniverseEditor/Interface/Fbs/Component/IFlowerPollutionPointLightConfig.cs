using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFlowerPollutionPointLightConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PointLightEntityIdsLength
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

	public int PointLightConfigLength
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

	public static IFlowerPollutionPointLightConfig GetRootAsIFlowerPollutionPointLightConfig(ByteBuffer _bb)
	{
		return GetRootAsIFlowerPollutionPointLightConfig(_bb, default);
	}

	public static IFlowerPollutionPointLightConfig GetRootAsIFlowerPollutionPointLightConfig(ByteBuffer _bb, IFlowerPollutionPointLightConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowerPollutionPointLightConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PointLightEntityIds(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPointLightEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetPointLightEntityIdsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public IPointLightOperations? PointLightConfig(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(IPointLightOperations).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IFlowerPollutionPointLightConfig> CreateIFlowerPollutionPointLightConfig(FlatBufferBuilder builder, VectorOffset PointLightEntityIdsOffset = default(VectorOffset), VectorOffset PointLightConfigOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPointLightConfig(builder, PointLightConfigOffset);
		AddPointLightEntityIds(builder, PointLightEntityIdsOffset);
		return EndIFlowerPollutionPointLightConfig(builder);
	}

	public static void StartIFlowerPollutionPointLightConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPointLightEntityIds(FlatBufferBuilder builder, VectorOffset pointLightEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, pointLightEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreatePointLightEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointLightEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointLightEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointLightEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointLightEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPointLightConfig(FlatBufferBuilder builder, VectorOffset pointLightConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, pointLightConfigOffset.Value, 0);
	}

	public static VectorOffset CreatePointLightConfigVector(FlatBufferBuilder builder, Offset<IPointLightOperations>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePointLightConfigVectorBlock(FlatBufferBuilder builder, Offset<IPointLightOperations>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IPointLightOperations>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointLightConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IPointLightOperations>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IPointLightOperations>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePointLightConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IPointLightOperations>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPointLightConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<IFlowerPollutionPointLightConfig> EndIFlowerPollutionPointLightConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowerPollutionPointLightConfig>(builder.EndTable());
	}

	public IFlowerPollutionPointLightConfigT UnPack()
	{
		IFlowerPollutionPointLightConfigT flowerPollutionPointLightConfigT = new IFlowerPollutionPointLightConfigT();
		UnPackTo(flowerPollutionPointLightConfigT);
		return flowerPollutionPointLightConfigT;
	}

	public void UnPackTo(IFlowerPollutionPointLightConfigT _o)
	{
		_o.PointLightEntityIds = new List<int>();
		for (int i = 0; i < PointLightEntityIdsLength; i++)
		{
			_o.PointLightEntityIds.Add(PointLightEntityIds(i));
		}
		_o.PointLightConfig = new List<IPointLightOperationsT>();
		for (int j = 0; j < PointLightConfigLength; j++)
		{
			_o.PointLightConfig.Add(PointLightConfig(j).HasValue ? PointLightConfig(j).Value.UnPack() : null);
		}
	}

	public static Offset<IFlowerPollutionPointLightConfig> Pack(FlatBufferBuilder builder, IFlowerPollutionPointLightConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset pointLightEntityIdsOffset = default;
		if (_o.PointLightEntityIds != null)
		{
			int[] data = _o.PointLightEntityIds.ToArray();
			pointLightEntityIdsOffset = CreatePointLightEntityIdsVector(builder, data);
		}
		VectorOffset pointLightConfigOffset = default;
		if (_o.PointLightConfig != null)
		{
			Offset<IPointLightOperations>[] array = new Offset<IPointLightOperations>[_o.PointLightConfig.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IPointLightOperations.Pack(builder, _o.PointLightConfig[i]);
			}
			pointLightConfigOffset = CreatePointLightConfigVector(builder, array);
		}
		return CreateIFlowerPollutionPointLightConfig(builder, pointLightEntityIdsOffset, pointLightConfigOffset);
	}
}
