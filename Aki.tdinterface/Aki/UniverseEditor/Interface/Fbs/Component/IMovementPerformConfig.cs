using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMovementPerformConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int VehicleMontagePlayConfigsLength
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

	public int PlayerSpeedEffectConfigsLength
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IMovementPerformConfig GetRootAsIMovementPerformConfig(ByteBuffer _bb)
	{
		return GetRootAsIMovementPerformConfig(_bb, default);
	}

	public static IMovementPerformConfig GetRootAsIMovementPerformConfig(ByteBuffer _bb, IMovementPerformConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMovementPerformConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IVehicleMontagePlayConfig? VehicleMontagePlayConfigs(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return null;
		}
		return default(IVehicleMontagePlayConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public ISpeedEffectConfig? PlayerSpeedEffectConfigs(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return default(ISpeedEffectConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public static Offset<IMovementPerformConfig> CreateIMovementPerformConfig(FlatBufferBuilder builder, VectorOffset VehicleMontagePlayConfigsOffset = default(VectorOffset), VectorOffset PlayerSpeedEffectConfigsOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPlayerSpeedEffectConfigs(builder, PlayerSpeedEffectConfigsOffset);
		AddVehicleMontagePlayConfigs(builder, VehicleMontagePlayConfigsOffset);
		AddNullMask(builder, NullMask);
		return EndIMovementPerformConfig(builder);
	}

	public static void StartIMovementPerformConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddVehicleMontagePlayConfigs(FlatBufferBuilder builder, VectorOffset vehicleMontagePlayConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, vehicleMontagePlayConfigsOffset.Value, 0);
	}

	public static VectorOffset CreateVehicleMontagePlayConfigsVector(FlatBufferBuilder builder, Offset<IVehicleMontagePlayConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleMontagePlayConfigsVectorBlock(FlatBufferBuilder builder, Offset<IVehicleMontagePlayConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IVehicleMontagePlayConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleMontagePlayConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IVehicleMontagePlayConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IVehicleMontagePlayConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateVehicleMontagePlayConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IVehicleMontagePlayConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartVehicleMontagePlayConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPlayerSpeedEffectConfigs(FlatBufferBuilder builder, VectorOffset playerSpeedEffectConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, playerSpeedEffectConfigsOffset.Value, 0);
	}

	public static VectorOffset CreatePlayerSpeedEffectConfigsVector(FlatBufferBuilder builder, Offset<ISpeedEffectConfig>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayerSpeedEffectConfigsVectorBlock(FlatBufferBuilder builder, Offset<ISpeedEffectConfig>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<ISpeedEffectConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayerSpeedEffectConfigsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ISpeedEffectConfig>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<ISpeedEffectConfig>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePlayerSpeedEffectConfigsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<ISpeedEffectConfig>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPlayerSpeedEffectConfigsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IMovementPerformConfig> EndIMovementPerformConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMovementPerformConfig>(builder.EndTable());
	}

	public IMovementPerformConfigT UnPack()
	{
		IMovementPerformConfigT movementPerformConfigT = new IMovementPerformConfigT();
		UnPackTo(movementPerformConfigT);
		return movementPerformConfigT;
	}

	public void UnPackTo(IMovementPerformConfigT _o)
	{
		_o.VehicleMontagePlayConfigs = new List<IVehicleMontagePlayConfigT>();
		for (int i = 0; i < VehicleMontagePlayConfigsLength; i++)
		{
			_o.VehicleMontagePlayConfigs.Add(VehicleMontagePlayConfigs(i).HasValue ? VehicleMontagePlayConfigs(i).Value.UnPack() : null);
		}
		_o.PlayerSpeedEffectConfigs = new List<ISpeedEffectConfigT>();
		for (int j = 0; j < PlayerSpeedEffectConfigsLength; j++)
		{
			_o.PlayerSpeedEffectConfigs.Add(PlayerSpeedEffectConfigs(j).HasValue ? PlayerSpeedEffectConfigs(j).Value.UnPack() : null);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IMovementPerformConfig> Pack(FlatBufferBuilder builder, IMovementPerformConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset vehicleMontagePlayConfigsOffset = default;
		if (_o.VehicleMontagePlayConfigs != null)
		{
			Offset<IVehicleMontagePlayConfig>[] array = new Offset<IVehicleMontagePlayConfig>[_o.VehicleMontagePlayConfigs.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IVehicleMontagePlayConfig.Pack(builder, _o.VehicleMontagePlayConfigs[i]);
			}
			vehicleMontagePlayConfigsOffset = CreateVehicleMontagePlayConfigsVector(builder, array);
		}
		VectorOffset playerSpeedEffectConfigsOffset = default;
		if (_o.PlayerSpeedEffectConfigs != null)
		{
			Offset<ISpeedEffectConfig>[] array2 = new Offset<ISpeedEffectConfig>[_o.PlayerSpeedEffectConfigs.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = ISpeedEffectConfig.Pack(builder, _o.PlayerSpeedEffectConfigs[j]);
			}
			playerSpeedEffectConfigsOffset = CreatePlayerSpeedEffectConfigsVector(builder, array2);
		}
		return CreateIMovementPerformConfig(builder, vehicleMontagePlayConfigsOffset, playerSpeedEffectConfigsOffset, _o.NullMask);
	}
}
