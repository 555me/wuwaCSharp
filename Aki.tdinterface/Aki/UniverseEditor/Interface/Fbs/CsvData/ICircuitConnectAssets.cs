using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public struct ICircuitConnectAssets : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETurntableConnectorGameplayType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETurntableConnectorGameplayType.CircuitConnect;
			}
			return (ETurntableConnectorGameplayType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int AssetsLength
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

	public static ICircuitConnectAssets GetRootAsICircuitConnectAssets(ByteBuffer _bb)
	{
		return GetRootAsICircuitConnectAssets(_bb, default);
	}

	public static ICircuitConnectAssets GetRootAsICircuitConnectAssets(ByteBuffer _bb, ICircuitConnectAssets obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircuitConnectAssets __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICircuitConnectAssetConfig? Assets(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ICircuitConnectAssetConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<ICircuitConnectAssets> CreateICircuitConnectAssets(FlatBufferBuilder builder, ETurntableConnectorGameplayType Type = ETurntableConnectorGameplayType.CircuitConnect, VectorOffset AssetsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAssets(builder, AssetsOffset);
		AddType(builder, Type);
		return EndICircuitConnectAssets(builder);
	}

	public static void StartICircuitConnectAssets(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETurntableConnectorGameplayType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAssets(FlatBufferBuilder builder, VectorOffset assetsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, assetsOffset.Value, 0);
	}

	public static VectorOffset CreateAssetsVector(FlatBufferBuilder builder, Offset<ICircuitConnectAssetConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAssetsVectorBlock(FlatBufferBuilder builder, Offset<ICircuitConnectAssetConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ICircuitConnectAssetConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAssetsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ICircuitConnectAssetConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ICircuitConnectAssetConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAssetsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ICircuitConnectAssetConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAssetsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static Offset<ICircuitConnectAssets> EndICircuitConnectAssets(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircuitConnectAssets>(builder.EndTable());
	}

	public ICircuitConnectAssetsT UnPack()
	{
		ICircuitConnectAssetsT circuitConnectAssetsT = new ICircuitConnectAssetsT();
		UnPackTo(circuitConnectAssetsT);
		return circuitConnectAssetsT;
	}

	public void UnPackTo(ICircuitConnectAssetsT _o)
	{
		_o.Type = Type;
		_o.Assets = new List<ICircuitConnectAssetConfigT>();
		for (int i = 0; i < AssetsLength; i++)
		{
			_o.Assets.Add(Assets(i).HasValue ? Assets(i).Value.UnPack() : null);
		}
	}

	public static Offset<ICircuitConnectAssets> Pack(FlatBufferBuilder builder, ICircuitConnectAssetsT _o)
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
		VectorOffset assetsOffset = default;
		if (_o.Assets != null)
		{
			Offset<ICircuitConnectAssetConfig>[] array = new Offset<ICircuitConnectAssetConfig>[_o.Assets.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ICircuitConnectAssetConfig.Pack(builder, _o.Assets[i]);
			}
			assetsOffset = CreateAssetsVector(builder, array);
		}
		return CreateICircuitConnectAssets(builder, _o.Type, assetsOffset);
	}
}
