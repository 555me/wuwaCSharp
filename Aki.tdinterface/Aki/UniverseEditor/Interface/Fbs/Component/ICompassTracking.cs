using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICompassTracking : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENearbyTrackingType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENearbyTrackingType.Icon;
			}
			return (ENearbyTrackingType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ShowRange
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int HideRange
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IIconNearByTrackingConfig? IconTrackingConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IIconNearByTrackingConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int VehicleTypesLength
	{
		get
		{
			int num = __p.__offset(12);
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
			int num = __p.__offset(14);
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

	public static ICompassTracking GetRootAsICompassTracking(ByteBuffer _bb)
	{
		return GetRootAsICompassTracking(_bb, default);
	}

	public static ICompassTracking GetRootAsICompassTracking(ByteBuffer _bb, ICompassTracking obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompassTracking __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public EVehicleType VehicleTypes(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return EVehicleType.Gongduola;
		}
		return (EVehicleType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EVehicleType> GetVehicleTypesBytes()
	{
		return __p.__vector_as_span<EVehicleType>(12, 1);
	}

	public EVehicleType[] GetVehicleTypesArray()
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EVehicleType[] array = new EVehicleType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EVehicleType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<ICompassTracking> CreateICompassTracking(FlatBufferBuilder builder, ENearbyTrackingType Type = ENearbyTrackingType.Icon, int ShowRange = 0, int HideRange = 0, Offset<IIconNearByTrackingConfig> IconTrackingConfigOffset = default(Offset<IIconNearByTrackingConfig>), VectorOffset VehicleTypesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddVehicleTypes(builder, VehicleTypesOffset);
		AddIconTrackingConfig(builder, IconTrackingConfigOffset);
		AddHideRange(builder, HideRange);
		AddShowRange(builder, ShowRange);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndICompassTracking(builder);
	}

	public static void StartICompassTracking(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ENearbyTrackingType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddShowRange(FlatBufferBuilder builder, int showRange)
	{
		builder.AddInt(1, showRange, 0);
	}

	public static void AddHideRange(FlatBufferBuilder builder, int hideRange)
	{
		builder.AddInt(2, hideRange, 0);
	}

	public static void AddIconTrackingConfig(FlatBufferBuilder builder, Offset<IIconNearByTrackingConfig> iconTrackingConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, iconTrackingConfigOffset.Value, 0);
	}

	public static void AddVehicleTypes(FlatBufferBuilder builder, VectorOffset vehicleTypesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, vehicleTypesOffset.Value, 0);
	}

	public static VectorOffset CreateVehicleTypesVector(FlatBufferBuilder builder, EVehicleType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleTypesVectorBlock(FlatBufferBuilder builder, EVehicleType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EVehicleType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleTypesVectorBlock(FlatBufferBuilder builder, ArraySegment<EVehicleType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EVehicleType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleTypesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EVehicleType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVehicleTypesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ICompassTracking> EndICompassTracking(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompassTracking>(builder.EndTable());
	}

	public ICompassTrackingT UnPack()
	{
		ICompassTrackingT compassTrackingT = new ICompassTrackingT();
		UnPackTo(compassTrackingT);
		return compassTrackingT;
	}

	public void UnPackTo(ICompassTrackingT _o)
	{
		_o.Type = Type;
		_o.ShowRange = ShowRange;
		_o.HideRange = HideRange;
		_o.IconTrackingConfig = (IconTrackingConfig.HasValue ? IconTrackingConfig.Value.UnPack() : null);
		_o.VehicleTypes = new List<EVehicleType>();
		for (int i = 0; i < VehicleTypesLength; i++)
		{
			_o.VehicleTypes.Add(VehicleTypes(i));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ICompassTracking> Pack(FlatBufferBuilder builder, ICompassTrackingT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IIconNearByTrackingConfig> iconTrackingConfigOffset = ((_o.IconTrackingConfig == null) ? default(Offset<IIconNearByTrackingConfig>) : IIconNearByTrackingConfig.Pack(builder, _o.IconTrackingConfig));
		VectorOffset vehicleTypesOffset = default;
		if (_o.VehicleTypes != null)
		{
			EVehicleType[] data = _o.VehicleTypes.ToArray();
			vehicleTypesOffset = CreateVehicleTypesVector(builder, data);
		}
		return CreateICompassTracking(builder, _o.Type, _o.ShowRange, _o.HideRange, iconTrackingConfigOffset, vehicleTypesOffset, _o.NullMask);
	}
}
