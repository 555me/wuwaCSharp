using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IVehicleComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string Config
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVehicleTypedMotorConfig? VehicleTypedConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVehicleTypedMotorConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int VehicleBornTagLength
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

	public int VehicleRiddenTagLength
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

	public int RoleRiddingTagLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IPassengerTeleportConfig? TeleportPlayersWhenDestroyed
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IPassengerTeleportConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int VehicleFeaturesTypeLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int VehicleFeaturesLength
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public EVehicleSeatCount SeatCount
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return EVehicleSeatCount.None;
			}
			return (EVehicleSeatCount)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EVehicleSeat DriverSeat
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return EVehicleSeat.Seat0;
			}
			return (EVehicleSeat)__p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public int DefaultPassengersLength
	{
		get
		{
			int num = __p.__offset(26);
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
			int num = __p.__offset(28);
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

	public static IVehicleComponent GetRootAsIVehicleComponent(ByteBuffer _bb)
	{
		return GetRootAsIVehicleComponent(_bb, default);
	}

	public static IVehicleComponent GetRootAsIVehicleComponent(ByteBuffer _bb, IVehicleComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetConfigBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetConfigArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public int VehicleBornTag(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetVehicleBornTagBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetVehicleBornTagArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public int VehicleRiddenTag(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetVehicleRiddenTagBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetVehicleRiddenTagArray()
	{
		return __p.__vector_as_array<int>(12);
	}

	public int RoleRiddingTag(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetRoleRiddingTagBytes()
	{
		return __p.__vector_as_span<int>(14, 4);
	}

	public int[] GetRoleRiddingTagArray()
	{
		return __p.__vector_as_array<int>(14);
	}

	public TVehicleFeature VehicleFeaturesType(int j)
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return TVehicleFeature.NONE;
		}
		return (TVehicleFeature)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TVehicleFeature> GetVehicleFeaturesTypeBytes()
	{
		return __p.__vector_as_span<TVehicleFeature>(18, 1);
	}

	public TVehicleFeature[] GetVehicleFeaturesTypeArray()
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TVehicleFeature[] array = new TVehicleFeature[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TVehicleFeature)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? VehicleFeatures<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public IVehiclePassengerConfig? DefaultPassengers(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(IVehiclePassengerConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IVehicleComponent> CreateIVehicleComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset ConfigOffset = default(StringOffset), Offset<IVehicleTypedMotorConfig> VehicleTypedConfigOffset = default(Offset<IVehicleTypedMotorConfig>), VectorOffset VehicleBornTagOffset = default(VectorOffset), VectorOffset VehicleRiddenTagOffset = default(VectorOffset), VectorOffset RoleRiddingTagOffset = default(VectorOffset), Offset<IPassengerTeleportConfig> TeleportPlayersWhenDestroyedOffset = default(Offset<IPassengerTeleportConfig>), VectorOffset VehicleFeatures_typeOffset = default(VectorOffset), VectorOffset VehicleFeaturesOffset = default(VectorOffset), EVehicleSeatCount SeatCount = EVehicleSeatCount.None, EVehicleSeat DriverSeat = EVehicleSeat.Seat0, VectorOffset DefaultPassengersOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddDefaultPassengers(builder, DefaultPassengersOffset);
		AddVehicleFeatures(builder, VehicleFeaturesOffset);
		AddVehicleFeaturesType(builder, VehicleFeatures_typeOffset);
		AddTeleportPlayersWhenDestroyed(builder, TeleportPlayersWhenDestroyedOffset);
		AddRoleRiddingTag(builder, RoleRiddingTagOffset);
		AddVehicleRiddenTag(builder, VehicleRiddenTagOffset);
		AddVehicleBornTag(builder, VehicleBornTagOffset);
		AddVehicleTypedConfig(builder, VehicleTypedConfigOffset);
		AddConfig(builder, ConfigOffset);
		AddDriverSeat(builder, DriverSeat);
		AddNullMask(builder, NullMask);
		AddSeatCount(builder, SeatCount);
		AddDisabled(builder, Disabled);
		return EndIVehicleComponent(builder);
	}

	public static void StartIVehicleComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddConfig(FlatBufferBuilder builder, StringOffset configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configOffset.Value, 0);
	}

	public static void AddVehicleTypedConfig(FlatBufferBuilder builder, Offset<IVehicleTypedMotorConfig> vehicleTypedConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, vehicleTypedConfigOffset.Value, 0);
	}

	public static void AddVehicleBornTag(FlatBufferBuilder builder, VectorOffset vehicleBornTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, vehicleBornTagOffset.Value, 0);
	}

	public static VectorOffset CreateVehicleBornTagVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleBornTagVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleBornTagVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleBornTagVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVehicleBornTagVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddVehicleRiddenTag(FlatBufferBuilder builder, VectorOffset vehicleRiddenTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, vehicleRiddenTagOffset.Value, 0);
	}

	public static VectorOffset CreateVehicleRiddenTagVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleRiddenTagVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleRiddenTagVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleRiddenTagVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVehicleRiddenTagVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddRoleRiddingTag(FlatBufferBuilder builder, VectorOffset roleRiddingTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, roleRiddingTagOffset.Value, 0);
	}

	public static VectorOffset CreateRoleRiddingTagVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleRiddingTagVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleRiddingTagVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateRoleRiddingTagVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartRoleRiddingTagVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddTeleportPlayersWhenDestroyed(FlatBufferBuilder builder, Offset<IPassengerTeleportConfig> teleportPlayersWhenDestroyedOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, teleportPlayersWhenDestroyedOffset.Value, 0);
	}

	public static void AddVehicleFeaturesType(FlatBufferBuilder builder, VectorOffset vehicleFeaturesTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, vehicleFeaturesTypeOffset.Value, 0);
	}

	public static VectorOffset CreateVehicleFeaturesTypeVector(FlatBufferBuilder builder, TVehicleFeature[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleFeaturesTypeVectorBlock(FlatBufferBuilder builder, TVehicleFeature[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TVehicleFeature>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleFeaturesTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TVehicleFeature> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TVehicleFeature>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleFeaturesTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TVehicleFeature>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVehicleFeaturesTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddVehicleFeatures(FlatBufferBuilder builder, VectorOffset vehicleFeaturesOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, vehicleFeaturesOffset.Value, 0);
	}

	public static VectorOffset CreateVehicleFeaturesVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleFeaturesVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleFeaturesVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleFeaturesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVehicleFeaturesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSeatCount(FlatBufferBuilder builder, EVehicleSeatCount seatCount)
	{
		builder.AddByte(9, (byte)seatCount, (byte)0);
	}

	public static void AddDriverSeat(FlatBufferBuilder builder, EVehicleSeat driverSeat)
	{
		builder.AddUshort(10, (ushort)driverSeat, (ushort)0);
	}

	public static void AddDefaultPassengers(FlatBufferBuilder builder, VectorOffset defaultPassengersOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, defaultPassengersOffset.Value, 0);
	}

	public static VectorOffset CreateDefaultPassengersVector(FlatBufferBuilder builder, Offset<IVehiclePassengerConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultPassengersVectorBlock(FlatBufferBuilder builder, Offset<IVehiclePassengerConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVehiclePassengerConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultPassengersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVehiclePassengerConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVehiclePassengerConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDefaultPassengersVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVehiclePassengerConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDefaultPassengersVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<IVehicleComponent> EndIVehicleComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IVehicleComponent>(builder.EndTable());
	}

	public IVehicleComponentT UnPack()
	{
		IVehicleComponentT vehicleComponentT = new IVehicleComponentT();
		UnPackTo(vehicleComponentT);
		return vehicleComponentT;
	}

	public void UnPackTo(IVehicleComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.Config = Config;
		_o.VehicleTypedConfig = (VehicleTypedConfig.HasValue ? VehicleTypedConfig.Value.UnPack() : null);
		_o.VehicleBornTag = new List<int>();
		for (int i = 0; i < VehicleBornTagLength; i++)
		{
			_o.VehicleBornTag.Add(VehicleBornTag(i));
		}
		_o.VehicleRiddenTag = new List<int>();
		for (int j = 0; j < VehicleRiddenTagLength; j++)
		{
			_o.VehicleRiddenTag.Add(VehicleRiddenTag(j));
		}
		_o.RoleRiddingTag = new List<int>();
		for (int k = 0; k < RoleRiddingTagLength; k++)
		{
			_o.RoleRiddingTag.Add(RoleRiddingTag(k));
		}
		_o.TeleportPlayersWhenDestroyed = (TeleportPlayersWhenDestroyed.HasValue ? TeleportPlayersWhenDestroyed.Value.UnPack() : null);
		_o.VehicleFeatures = new List<TVehicleFeatureUnion>();
		for (int l = 0; l < VehicleFeaturesLength; l++)
		{
			TVehicleFeatureUnion tVehicleFeatureUnion = new TVehicleFeatureUnion();
			tVehicleFeatureUnion.Type = VehicleFeaturesType(l);
			switch (VehicleFeaturesType(l))
			{
			case TVehicleFeature.IAudioVehicleFeature:
				tVehicleFeatureUnion.Value = (this.VehicleFeatures<IAudioVehicleFeature>(l).HasValue ? this.VehicleFeatures<IAudioVehicleFeature>(l).Value.UnPack() : null);
				break;
			case TVehicleFeature.IBattleVehicleFeature:
				tVehicleFeatureUnion.Value = (this.VehicleFeatures<IBattleVehicleFeature>(l).HasValue ? this.VehicleFeatures<IBattleVehicleFeature>(l).Value.UnPack() : null);
				break;
			case TVehicleFeature.IMovablePlatformVehicleFeature:
				tVehicleFeatureUnion.Value = (this.VehicleFeatures<IMovablePlatformVehicleFeature>(l).HasValue ? this.VehicleFeatures<IMovablePlatformVehicleFeature>(l).Value.UnPack() : null);
				break;
			case TVehicleFeature.IMovementVehicleFeature:
				tVehicleFeatureUnion.Value = (this.VehicleFeatures<IMovementVehicleFeature>(l).HasValue ? this.VehicleFeatures<IMovementVehicleFeature>(l).Value.UnPack() : null);
				break;
			case TVehicleFeature.IPerformanceVehicleFeature:
				tVehicleFeatureUnion.Value = (this.VehicleFeatures<IPerformanceVehicleFeature>(l).HasValue ? this.VehicleFeatures<IPerformanceVehicleFeature>(l).Value.UnPack() : null);
				break;
			case TVehicleFeature.ISharingVehicleFeature:
				tVehicleFeatureUnion.Value = (this.VehicleFeatures<ISharingVehicleFeature>(l).HasValue ? this.VehicleFeatures<ISharingVehicleFeature>(l).Value.UnPack() : null);
				break;
			}
			_o.VehicleFeatures.Add(tVehicleFeatureUnion);
		}
		_o.SeatCount = SeatCount;
		_o.DriverSeat = DriverSeat;
		_o.DefaultPassengers = new List<IVehiclePassengerConfigT>();
		for (int m = 0; m < DefaultPassengersLength; m++)
		{
			_o.DefaultPassengers.Add(DefaultPassengers(m).HasValue ? DefaultPassengers(m).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IVehicleComponent> Pack(FlatBufferBuilder builder, IVehicleComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset configOffset = ((_o.Config == null) ? default(StringOffset) : builder.CreateString(_o.Config));
		Offset<IVehicleTypedMotorConfig> vehicleTypedConfigOffset = ((_o.VehicleTypedConfig == null) ? default(Offset<IVehicleTypedMotorConfig>) : IVehicleTypedMotorConfig.Pack(builder, _o.VehicleTypedConfig));
		VectorOffset vehicleBornTagOffset = default;
		if (_o.VehicleBornTag != null)
		{
			int[] data = _o.VehicleBornTag.ToArray();
			vehicleBornTagOffset = CreateVehicleBornTagVector(builder, data);
		}
		VectorOffset vehicleRiddenTagOffset = default;
		if (_o.VehicleRiddenTag != null)
		{
			int[] data2 = _o.VehicleRiddenTag.ToArray();
			vehicleRiddenTagOffset = CreateVehicleRiddenTagVector(builder, data2);
		}
		VectorOffset roleRiddingTagOffset = default;
		if (_o.RoleRiddingTag != null)
		{
			int[] data3 = _o.RoleRiddingTag.ToArray();
			roleRiddingTagOffset = CreateRoleRiddingTagVector(builder, data3);
		}
		Offset<IPassengerTeleportConfig> teleportPlayersWhenDestroyedOffset = ((_o.TeleportPlayersWhenDestroyed == null) ? default(Offset<IPassengerTeleportConfig>) : IPassengerTeleportConfig.Pack(builder, _o.TeleportPlayersWhenDestroyed));
		VectorOffset vehicleFeatures_typeOffset = default;
		if (_o.VehicleFeatures != null)
		{
			TVehicleFeature[] array = new TVehicleFeature[_o.VehicleFeatures.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = _o.VehicleFeatures[i].Type;
			}
			vehicleFeatures_typeOffset = CreateVehicleFeaturesTypeVector(builder, array);
		}
		VectorOffset vehicleFeaturesOffset = default;
		if (_o.VehicleFeatures != null)
		{
			int[] array2 = new int[_o.VehicleFeatures.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = TVehicleFeatureUnion.Pack(builder, _o.VehicleFeatures[j]);
			}
			vehicleFeaturesOffset = CreateVehicleFeaturesVector(builder, array2);
		}
		VectorOffset defaultPassengersOffset = default;
		if (_o.DefaultPassengers != null)
		{
			Offset<IVehiclePassengerConfig>[] array3 = new Offset<IVehiclePassengerConfig>[_o.DefaultPassengers.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = IVehiclePassengerConfig.Pack(builder, _o.DefaultPassengers[k]);
			}
			defaultPassengersOffset = CreateDefaultPassengersVector(builder, array3);
		}
		return CreateIVehicleComponent(builder, _o.Disabled, configOffset, vehicleTypedConfigOffset, vehicleBornTagOffset, vehicleRiddenTagOffset, roleRiddingTagOffset, teleportPlayersWhenDestroyedOffset, vehicleFeatures_typeOffset, vehicleFeaturesOffset, _o.SeatCount, _o.DriverSeat, defaultPassengersOffset, _o.NullMask);
	}
}
