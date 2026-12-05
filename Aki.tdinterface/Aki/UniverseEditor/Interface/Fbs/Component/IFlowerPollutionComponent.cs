using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFlowerPollutionComponent : IFlatbufferObject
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

	public IFlowerPollutionSplineConfig? SplineConfigs
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowerPollutionSplineConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IFlowerPollutionPointLightConfig? PointLightConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IFlowerPollutionPointLightConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ObstacleEntityIdsLength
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

	public int PollutionSourceEntityIdsLength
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

	public int OnEnterPollutionRangeActionsLength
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

	public int OnLeavePollutionRangeActionsLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string BakeData
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IFlowerPollutionComponent GetRootAsIFlowerPollutionComponent(ByteBuffer _bb)
	{
		return GetRootAsIFlowerPollutionComponent(_bb, default);
	}

	public static IFlowerPollutionComponent GetRootAsIFlowerPollutionComponent(ByteBuffer _bb, IFlowerPollutionComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFlowerPollutionComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int ObstacleEntityIds(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetObstacleEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(10, 4);
	}

	public int[] GetObstacleEntityIdsArray()
	{
		return __p.__vector_as_array<int>(10);
	}

	public int PollutionSourceEntityIds(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPollutionSourceEntityIdsBytes()
	{
		return __p.__vector_as_span<int>(12, 4);
	}

	public int[] GetPollutionSourceEntityIdsArray()
	{
		return __p.__vector_as_array<int>(12);
	}

	public IActionInfo? OnEnterPollutionRangeActions(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IActionInfo? OnLeavePollutionRangeActions(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetBakeDataBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetBakeDataArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public static Offset<IFlowerPollutionComponent> CreateIFlowerPollutionComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IFlowerPollutionSplineConfig> SplineConfigsOffset = default(Offset<IFlowerPollutionSplineConfig>), Offset<IFlowerPollutionPointLightConfig> PointLightConfigOffset = default(Offset<IFlowerPollutionPointLightConfig>), VectorOffset ObstacleEntityIdsOffset = default(VectorOffset), VectorOffset PollutionSourceEntityIdsOffset = default(VectorOffset), VectorOffset OnEnterPollutionRangeActionsOffset = default(VectorOffset), VectorOffset OnLeavePollutionRangeActionsOffset = default(VectorOffset), StringOffset BakeDataOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddBakeData(builder, BakeDataOffset);
		AddOnLeavePollutionRangeActions(builder, OnLeavePollutionRangeActionsOffset);
		AddOnEnterPollutionRangeActions(builder, OnEnterPollutionRangeActionsOffset);
		AddPollutionSourceEntityIds(builder, PollutionSourceEntityIdsOffset);
		AddObstacleEntityIds(builder, ObstacleEntityIdsOffset);
		AddPointLightConfig(builder, PointLightConfigOffset);
		AddSplineConfigs(builder, SplineConfigsOffset);
		AddNullMask(builder, NullMask);
		AddDisabled(builder, Disabled);
		return EndIFlowerPollutionComponent(builder);
	}

	public static void StartIFlowerPollutionComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddSplineConfigs(FlatBufferBuilder builder, Offset<IFlowerPollutionSplineConfig> splineConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, splineConfigsOffset.Value, 0);
	}

	public static void AddPointLightConfig(FlatBufferBuilder builder, Offset<IFlowerPollutionPointLightConfig> pointLightConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, pointLightConfigOffset.Value, 0);
	}

	public static void AddObstacleEntityIds(FlatBufferBuilder builder, VectorOffset obstacleEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, obstacleEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreateObstacleEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateObstacleEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateObstacleEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateObstacleEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartObstacleEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPollutionSourceEntityIds(FlatBufferBuilder builder, VectorOffset pollutionSourceEntityIdsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, pollutionSourceEntityIdsOffset.Value, 0);
	}

	public static VectorOffset CreatePollutionSourceEntityIdsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePollutionSourceEntityIdsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePollutionSourceEntityIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePollutionSourceEntityIdsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPollutionSourceEntityIdsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOnEnterPollutionRangeActions(FlatBufferBuilder builder, VectorOffset onEnterPollutionRangeActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, onEnterPollutionRangeActionsOffset.Value, 0);
	}

	public static VectorOffset CreateOnEnterPollutionRangeActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOnEnterPollutionRangeActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnEnterPollutionRangeActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnEnterPollutionRangeActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOnEnterPollutionRangeActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddOnLeavePollutionRangeActions(FlatBufferBuilder builder, VectorOffset onLeavePollutionRangeActionsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, onLeavePollutionRangeActionsOffset.Value, 0);
	}

	public static VectorOffset CreateOnLeavePollutionRangeActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateOnLeavePollutionRangeActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnLeavePollutionRangeActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateOnLeavePollutionRangeActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartOnLeavePollutionRangeActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddBakeData(FlatBufferBuilder builder, StringOffset bakeDataOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, bakeDataOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IFlowerPollutionComponent> EndIFlowerPollutionComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFlowerPollutionComponent>(builder.EndTable());
	}

	public IFlowerPollutionComponentT UnPack()
	{
		IFlowerPollutionComponentT flowerPollutionComponentT = new IFlowerPollutionComponentT();
		UnPackTo(flowerPollutionComponentT);
		return flowerPollutionComponentT;
	}

	public void UnPackTo(IFlowerPollutionComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.SplineConfigs = (SplineConfigs.HasValue ? SplineConfigs.Value.UnPack() : null);
		_o.PointLightConfig = (PointLightConfig.HasValue ? PointLightConfig.Value.UnPack() : null);
		_o.ObstacleEntityIds = new List<int>();
		for (int i = 0; i < ObstacleEntityIdsLength; i++)
		{
			_o.ObstacleEntityIds.Add(ObstacleEntityIds(i));
		}
		_o.PollutionSourceEntityIds = new List<int>();
		for (int j = 0; j < PollutionSourceEntityIdsLength; j++)
		{
			_o.PollutionSourceEntityIds.Add(PollutionSourceEntityIds(j));
		}
		_o.OnEnterPollutionRangeActions = new List<IActionInfoT>();
		for (int k = 0; k < OnEnterPollutionRangeActionsLength; k++)
		{
			_o.OnEnterPollutionRangeActions.Add(OnEnterPollutionRangeActions(k).HasValue ? OnEnterPollutionRangeActions(k).Value.UnPack() : null);
		}
		_o.OnLeavePollutionRangeActions = new List<IActionInfoT>();
		for (int l = 0; l < OnLeavePollutionRangeActionsLength; l++)
		{
			_o.OnLeavePollutionRangeActions.Add(OnLeavePollutionRangeActions(l).HasValue ? OnLeavePollutionRangeActions(l).Value.UnPack() : null);
		}
		_o.BakeData = BakeData;
		_o.NullMask = NullMask;
	}

	public static Offset<IFlowerPollutionComponent> Pack(FlatBufferBuilder builder, IFlowerPollutionComponentT _o)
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
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IFlowerPollutionSplineConfig> splineConfigsOffset = ((_o.SplineConfigs == null) ? default(Offset<IFlowerPollutionSplineConfig>) : IFlowerPollutionSplineConfig.Pack(builder, _o.SplineConfigs));
		Offset<IFlowerPollutionPointLightConfig> pointLightConfigOffset = ((_o.PointLightConfig == null) ? default(Offset<IFlowerPollutionPointLightConfig>) : IFlowerPollutionPointLightConfig.Pack(builder, _o.PointLightConfig));
		VectorOffset obstacleEntityIdsOffset = default;
		if (_o.ObstacleEntityIds != null)
		{
			int[] data = _o.ObstacleEntityIds.ToArray();
			obstacleEntityIdsOffset = CreateObstacleEntityIdsVector(builder, data);
		}
		VectorOffset pollutionSourceEntityIdsOffset = default;
		if (_o.PollutionSourceEntityIds != null)
		{
			int[] data2 = _o.PollutionSourceEntityIds.ToArray();
			pollutionSourceEntityIdsOffset = CreatePollutionSourceEntityIdsVector(builder, data2);
		}
		VectorOffset onEnterPollutionRangeActionsOffset = default;
		if (_o.OnEnterPollutionRangeActions != null)
		{
			Offset<IActionInfo>[] array = new Offset<IActionInfo>[_o.OnEnterPollutionRangeActions.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IActionInfo.Pack(builder, _o.OnEnterPollutionRangeActions[i]);
			}
			onEnterPollutionRangeActionsOffset = CreateOnEnterPollutionRangeActionsVector(builder, array);
		}
		VectorOffset onLeavePollutionRangeActionsOffset = default;
		if (_o.OnLeavePollutionRangeActions != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.OnLeavePollutionRangeActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.OnLeavePollutionRangeActions[j]);
			}
			onLeavePollutionRangeActionsOffset = CreateOnLeavePollutionRangeActionsVector(builder, array2);
		}
		StringOffset bakeDataOffset = ((_o.BakeData == null) ? default(StringOffset) : builder.CreateString(_o.BakeData));
		return CreateIFlowerPollutionComponent(builder, _o.Disabled, splineConfigsOffset, pointLightConfigOffset, obstacleEntityIdsOffset, pollutionSourceEntityIdsOffset, onEnterPollutionRangeActionsOffset, onLeavePollutionRangeActionsOffset, bakeDataOffset, _o.NullMask);
	}
}
