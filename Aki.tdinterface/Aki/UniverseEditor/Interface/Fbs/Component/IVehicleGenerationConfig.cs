using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IVehicleGenerationConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Range
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int DestinationsLength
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

	public int VehicleConfigTypeLength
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

	public int VehicleConfigLength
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

	public float Cd
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Offset
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IVehicleGenerationConfig GetRootAsIVehicleGenerationConfig(ByteBuffer _bb)
	{
		return GetRootAsIVehicleGenerationConfig(_bb, default);
	}

	public static IVehicleGenerationConfig GetRootAsIVehicleGenerationConfig(ByteBuffer _bb, IVehicleGenerationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleGenerationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISplineWayPoint? Destinations(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISplineWayPoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TVehicleGenerationType VehicleConfigType(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return TVehicleGenerationType.NONE;
		}
		return (TVehicleGenerationType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TVehicleGenerationType> GetVehicleConfigTypeBytes()
	{
		return __p.__vector_as_span<TVehicleGenerationType>(8, 1);
	}

	public TVehicleGenerationType[] GetVehicleConfigTypeArray()
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TVehicleGenerationType[] array = new TVehicleGenerationType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TVehicleGenerationType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? VehicleConfig<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IVehicleGenerationConfig> CreateIVehicleGenerationConfig(FlatBufferBuilder builder, float Range = 0f, VectorOffset DestinationsOffset = default(VectorOffset), VectorOffset VehicleConfig_typeOffset = default(VectorOffset), VectorOffset VehicleConfigOffset = default(VectorOffset), float Cd = 0f, Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddOffset(builder, OffsetOffset);
		AddCd(builder, Cd);
		AddVehicleConfig(builder, VehicleConfigOffset);
		AddVehicleConfigType(builder, VehicleConfig_typeOffset);
		AddDestinations(builder, DestinationsOffset);
		AddRange(builder, Range);
		return EndIVehicleGenerationConfig(builder);
	}

	public static void StartIVehicleGenerationConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddRange(FlatBufferBuilder builder, float range)
	{
		builder.AddFloat(0, range, 0.0);
	}

	public static void AddDestinations(FlatBufferBuilder builder, VectorOffset destinationsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, destinationsOffset.Value, 0);
	}

	public static VectorOffset CreateDestinationsVector(FlatBufferBuilder builder, Offset<ISplineWayPoint>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDestinationsVectorBlock(FlatBufferBuilder builder, Offset<ISplineWayPoint>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISplineWayPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDestinationsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISplineWayPoint>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISplineWayPoint>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDestinationsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISplineWayPoint>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDestinationsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddVehicleConfigType(FlatBufferBuilder builder, VectorOffset vehicleConfigTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, vehicleConfigTypeOffset.Value, 0);
	}

	public static VectorOffset CreateVehicleConfigTypeVector(FlatBufferBuilder builder, TVehicleGenerationType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleConfigTypeVectorBlock(FlatBufferBuilder builder, TVehicleGenerationType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TVehicleGenerationType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleConfigTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TVehicleGenerationType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TVehicleGenerationType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleConfigTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TVehicleGenerationType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVehicleConfigTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddVehicleConfig(FlatBufferBuilder builder, VectorOffset vehicleConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, vehicleConfigOffset.Value, 0);
	}

	public static VectorOffset CreateVehicleConfigVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleConfigVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleConfigVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleConfigVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVehicleConfigVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddCd(FlatBufferBuilder builder, float cd)
	{
		builder.AddFloat(4, cd, 0.0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, offsetOffset.Value, 0);
	}

	public static Offset<IVehicleGenerationConfig> EndIVehicleGenerationConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleGenerationConfig>(builder.EndTable());
	}

	public IVehicleGenerationConfigT UnPack()
	{
		IVehicleGenerationConfigT vehicleGenerationConfigT = new IVehicleGenerationConfigT();
		UnPackTo(vehicleGenerationConfigT);
		return vehicleGenerationConfigT;
	}

	public void UnPackTo(IVehicleGenerationConfigT _o)
	{
		_o.Range = Range;
		_o.Destinations = new List<ISplineWayPointT>();
		for (int i = 0; i < DestinationsLength; i++)
		{
			_o.Destinations.Add(Destinations(i).HasValue ? Destinations(i).Value.UnPack() : null);
		}
		_o.VehicleConfig = new List<TVehicleGenerationTypeUnion>();
		for (int j = 0; j < VehicleConfigLength; j++)
		{
			TVehicleGenerationTypeUnion tVehicleGenerationTypeUnion = new TVehicleGenerationTypeUnion();
			tVehicleGenerationTypeUnion.Type = VehicleConfigType(j);
			switch (VehicleConfigType(j))
			{
			case TVehicleGenerationType.IVehicleGenerateByVehicleEntityTemplate:
				tVehicleGenerationTypeUnion.Value = (this.VehicleConfig<IVehicleGenerateByVehicleEntityTemplate>(j).HasValue ? this.VehicleConfig<IVehicleGenerateByVehicleEntityTemplate>(j).Value.UnPack() : null);
				break;
			case TVehicleGenerationType.IVehicleGenerateByVehicleTeamTemplate:
				tVehicleGenerationTypeUnion.Value = (this.VehicleConfig<IVehicleGenerateByVehicleTeamTemplate>(j).HasValue ? this.VehicleConfig<IVehicleGenerateByVehicleTeamTemplate>(j).Value.UnPack() : null);
				break;
			}
			_o.VehicleConfig.Add(tVehicleGenerationTypeUnion);
		}
		_o.Cd = Cd;
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
	}

	public static Offset<IVehicleGenerationConfig> Pack(FlatBufferBuilder builder, IVehicleGenerationConfigT _o)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset destinationsOffset = default;
		if (_o.Destinations != null)
		{
			Offset<ISplineWayPoint>[] array = new Offset<ISplineWayPoint>[_o.Destinations.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ISplineWayPoint.Pack(builder, _o.Destinations[i]);
			}
			destinationsOffset = CreateDestinationsVector(builder, array);
		}
		VectorOffset vehicleConfig_typeOffset = default;
		if (_o.VehicleConfig != null)
		{
			TVehicleGenerationType[] array2 = new TVehicleGenerationType[_o.VehicleConfig.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = _o.VehicleConfig[j].Type;
			}
			vehicleConfig_typeOffset = CreateVehicleConfigTypeVector(builder, array2);
		}
		VectorOffset vehicleConfigOffset = default;
		if (_o.VehicleConfig != null)
		{
			int[] array3 = new int[_o.VehicleConfig.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = TVehicleGenerationTypeUnion.Pack(builder, _o.VehicleConfig[k]);
			}
			vehicleConfigOffset = CreateVehicleConfigVector(builder, array3);
		}
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		return CreateIVehicleGenerationConfig(builder, _o.Range, destinationsOffset, vehicleConfig_typeOffset, vehicleConfigOffset, _o.Cd, offsetOffset);
	}
}
