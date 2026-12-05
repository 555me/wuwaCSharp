using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpeedEffectConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float MinVehicleSpeed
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

	public float MaxVehicleSpeed
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int GameplayCueIdsLength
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

	public static ISpeedEffectConfig GetRootAsISpeedEffectConfig(ByteBuffer _bb)
	{
		return GetRootAsISpeedEffectConfig(_bb, default);
	}

	public static ISpeedEffectConfig GetRootAsISpeedEffectConfig(ByteBuffer _bb, ISpeedEffectConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpeedEffectConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public long GameplayCueIds(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0L;
		}
		return __p.bb.GetLong(__p.__vector(num) + j * 8);
	}

	public Span<long> GetGameplayCueIdsBytes()
	{
		return __p.__vector_as_span<long>(8, 8);
	}

	public long[] GetGameplayCueIdsArray()
	{
		return __p.__vector_as_array<long>(8);
	}

	public static Offset<ISpeedEffectConfig> CreateISpeedEffectConfig(FlatBufferBuilder builder, float MinVehicleSpeed = 0f, float MaxVehicleSpeed = 0f, VectorOffset GameplayCueIdsOffset = default(VectorOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddGameplayCueIds(builder, GameplayCueIdsOffset);
		AddMaxVehicleSpeed(builder, MaxVehicleSpeed);
		AddMinVehicleSpeed(builder, MinVehicleSpeed);
		return EndISpeedEffectConfig(builder);
	}

	public static void StartISpeedEffectConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddMinVehicleSpeed(FlatBufferBuilder builder, float minVehicleSpeed)
	{
		builder.AddFloat(0, minVehicleSpeed, 0.0);
	}

	public static void AddMaxVehicleSpeed(FlatBufferBuilder builder, float maxVehicleSpeed)
	{
		builder.AddFloat(1, maxVehicleSpeed, 0.0);
	}

	public static void AddGameplayCueIds(FlatBufferBuilder builder, VectorOffset gameplayCueIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, gameplayCueIdsOffset.Value, 0);
	}

	public static VectorOffset CreateGameplayCueIdsVector(FlatBufferBuilder builder, long[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddLong(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateGameplayCueIdsVectorBlock(FlatBufferBuilder builder, long[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Length, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGameplayCueIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<long> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(8, data.Count, 8);
		builder.Add<long>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateGameplayCueIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<long>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartGameplayCueIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(8, numElems, 8);
	}

	public static Offset<ISpeedEffectConfig> EndISpeedEffectConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpeedEffectConfig>(builder.EndTable());
	}

	public ISpeedEffectConfigT UnPack()
	{
		ISpeedEffectConfigT speedEffectConfigT = new ISpeedEffectConfigT();
		UnPackTo(speedEffectConfigT);
		return speedEffectConfigT;
	}

	public void UnPackTo(ISpeedEffectConfigT _o)
	{
		_o.MinVehicleSpeed = MinVehicleSpeed;
		_o.MaxVehicleSpeed = MaxVehicleSpeed;
		_o.GameplayCueIds = new List<long>();
		for (int i = 0; i < GameplayCueIdsLength; i++)
		{
			_o.GameplayCueIds.Add(GameplayCueIds(i));
		}
	}

	public static Offset<ISpeedEffectConfig> Pack(FlatBufferBuilder builder, ISpeedEffectConfigT _o)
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
		VectorOffset gameplayCueIdsOffset = default;
		if (_o.GameplayCueIds != null)
		{
			long[] data = _o.GameplayCueIds.ToArray();
			gameplayCueIdsOffset = CreateGameplayCueIdsVector(builder, data);
		}
		return CreateISpeedEffectConfig(builder, _o.MinVehicleSpeed, _o.MaxVehicleSpeed, gameplayCueIdsOffset);
	}
}
