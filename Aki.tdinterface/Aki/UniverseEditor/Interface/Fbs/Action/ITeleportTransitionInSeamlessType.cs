using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITeleportTransitionInSeamlessType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETeleportTransitionType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETeleportTransitionType.PlayMp4;
			}
			return (ETeleportTransitionType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string EffectDaPath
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

	public float LeastTime
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EffectExpandTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float EffectCollapseTime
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

	public string SceneEffectDaPath
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string TransitionWeatherDaPath
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IFloorSettings? FloorSettings
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IFloorSettings).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsTeleportInPlace
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int KeepMovementStatesLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ISeamlessTeleportFinishConfig? SeamlessTeleportFinishConfig
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(ISeamlessTeleportFinishConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsNormalStreamingLoad
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static ITeleportTransitionInSeamlessType GetRootAsITeleportTransitionInSeamlessType(ByteBuffer _bb)
	{
		return GetRootAsITeleportTransitionInSeamlessType(_bb, default);
	}

	public static ITeleportTransitionInSeamlessType GetRootAsITeleportTransitionInSeamlessType(ByteBuffer _bb, ITeleportTransitionInSeamlessType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITeleportTransitionInSeamlessType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetEffectDaPathBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetEffectDaPathArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetSceneEffectDaPathBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetSceneEffectDaPathArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public Span<byte> GetTransitionWeatherDaPathBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetTransitionWeatherDaPathArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public EKeepMovementState KeepMovementStates(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return EKeepMovementState.Kite;
		}
		return (EKeepMovementState)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EKeepMovementState> GetKeepMovementStatesBytes()
	{
		return __p.__vector_as_span<EKeepMovementState>(22, 1);
	}

	public EKeepMovementState[] GetKeepMovementStatesArray()
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EKeepMovementState[] array = new EKeepMovementState[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EKeepMovementState)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<ITeleportTransitionInSeamlessType> CreateITeleportTransitionInSeamlessType(FlatBufferBuilder builder, ETeleportTransitionType Type = ETeleportTransitionType.PlayMp4, StringOffset EffectDaPathOffset = default(StringOffset), float LeastTime = 0f, float EffectExpandTime = 0f, float EffectCollapseTime = 0f, StringOffset SceneEffectDaPathOffset = default(StringOffset), StringOffset TransitionWeatherDaPathOffset = default(StringOffset), Offset<IFloorSettings> FloorSettingsOffset = default(Offset<IFloorSettings>), bool IsTeleportInPlace = false, VectorOffset KeepMovementStatesOffset = default(VectorOffset), Offset<ISeamlessTeleportFinishConfig> SeamlessTeleportFinishConfigOffset = default(Offset<ISeamlessTeleportFinishConfig>), bool IsNormalStreamingLoad = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddSeamlessTeleportFinishConfig(builder, SeamlessTeleportFinishConfigOffset);
		AddKeepMovementStates(builder, KeepMovementStatesOffset);
		AddFloorSettings(builder, FloorSettingsOffset);
		AddTransitionWeatherDaPath(builder, TransitionWeatherDaPathOffset);
		AddSceneEffectDaPath(builder, SceneEffectDaPathOffset);
		AddEffectCollapseTime(builder, EffectCollapseTime);
		AddEffectExpandTime(builder, EffectExpandTime);
		AddLeastTime(builder, LeastTime);
		AddEffectDaPath(builder, EffectDaPathOffset);
		AddNullMask(builder, NullMask);
		AddIsNormalStreamingLoad(builder, IsNormalStreamingLoad);
		AddIsTeleportInPlace(builder, IsTeleportInPlace);
		AddType(builder, Type);
		return EndITeleportTransitionInSeamlessType(builder);
	}

	public static void StartITeleportTransitionInSeamlessType(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
	}

	public static void AddType(FlatBufferBuilder builder, ETeleportTransitionType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEffectDaPath(FlatBufferBuilder builder, StringOffset effectDaPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, effectDaPathOffset.Value, 0);
	}

	public static void AddLeastTime(FlatBufferBuilder builder, float leastTime)
	{
		builder.AddFloat(2, leastTime, 0.0);
	}

	public static void AddEffectExpandTime(FlatBufferBuilder builder, float effectExpandTime)
	{
		builder.AddFloat(3, effectExpandTime, 0.0);
	}

	public static void AddEffectCollapseTime(FlatBufferBuilder builder, float effectCollapseTime)
	{
		builder.AddFloat(4, effectCollapseTime, 0.0);
	}

	public static void AddSceneEffectDaPath(FlatBufferBuilder builder, StringOffset sceneEffectDaPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, sceneEffectDaPathOffset.Value, 0);
	}

	public static void AddTransitionWeatherDaPath(FlatBufferBuilder builder, StringOffset transitionWeatherDaPathOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, transitionWeatherDaPathOffset.Value, 0);
	}

	public static void AddFloorSettings(FlatBufferBuilder builder, Offset<IFloorSettings> floorSettingsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, floorSettingsOffset.Value, 0);
	}

	public static void AddIsTeleportInPlace(FlatBufferBuilder builder, bool isTeleportInPlace)
	{
		builder.AddBool(8, isTeleportInPlace, false);
	}

	public static void AddKeepMovementStates(FlatBufferBuilder builder, VectorOffset keepMovementStatesOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, keepMovementStatesOffset.Value, 0);
	}

	public static VectorOffset CreateKeepMovementStatesVector(FlatBufferBuilder builder, EKeepMovementState[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateKeepMovementStatesVectorBlock(FlatBufferBuilder builder, EKeepMovementState[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EKeepMovementState>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateKeepMovementStatesVectorBlock(FlatBufferBuilder builder, ArraySegment<EKeepMovementState> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EKeepMovementState>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateKeepMovementStatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EKeepMovementState>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartKeepMovementStatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddSeamlessTeleportFinishConfig(FlatBufferBuilder builder, Offset<ISeamlessTeleportFinishConfig> seamlessTeleportFinishConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, seamlessTeleportFinishConfigOffset.Value, 0);
	}

	public static void AddIsNormalStreamingLoad(FlatBufferBuilder builder, bool isNormalStreamingLoad)
	{
		builder.AddBool(11, isNormalStreamingLoad, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<ITeleportTransitionInSeamlessType> EndITeleportTransitionInSeamlessType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITeleportTransitionInSeamlessType>(builder.EndTable());
	}

	public ITeleportTransitionInSeamlessTypeT UnPack()
	{
		ITeleportTransitionInSeamlessTypeT teleportTransitionInSeamlessTypeT = new ITeleportTransitionInSeamlessTypeT();
		UnPackTo(teleportTransitionInSeamlessTypeT);
		return teleportTransitionInSeamlessTypeT;
	}

	public void UnPackTo(ITeleportTransitionInSeamlessTypeT _o)
	{
		_o.Type = Type;
		_o.EffectDaPath = EffectDaPath;
		_o.LeastTime = LeastTime;
		_o.EffectExpandTime = EffectExpandTime;
		_o.EffectCollapseTime = EffectCollapseTime;
		_o.SceneEffectDaPath = SceneEffectDaPath;
		_o.TransitionWeatherDaPath = TransitionWeatherDaPath;
		_o.FloorSettings = (FloorSettings.HasValue ? FloorSettings.Value.UnPack() : null);
		_o.IsTeleportInPlace = IsTeleportInPlace;
		_o.KeepMovementStates = new List<EKeepMovementState>();
		for (int i = 0; i < KeepMovementStatesLength; i++)
		{
			_o.KeepMovementStates.Add(KeepMovementStates(i));
		}
		_o.SeamlessTeleportFinishConfig = (SeamlessTeleportFinishConfig.HasValue ? SeamlessTeleportFinishConfig.Value.UnPack() : null);
		_o.IsNormalStreamingLoad = IsNormalStreamingLoad;
		_o.NullMask = NullMask;
	}

	public static Offset<ITeleportTransitionInSeamlessType> Pack(FlatBufferBuilder builder, ITeleportTransitionInSeamlessTypeT _o)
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
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset effectDaPathOffset = ((_o.EffectDaPath == null) ? default(StringOffset) : builder.CreateString(_o.EffectDaPath));
		StringOffset sceneEffectDaPathOffset = ((_o.SceneEffectDaPath == null) ? default(StringOffset) : builder.CreateString(_o.SceneEffectDaPath));
		StringOffset transitionWeatherDaPathOffset = ((_o.TransitionWeatherDaPath == null) ? default(StringOffset) : builder.CreateString(_o.TransitionWeatherDaPath));
		Offset<IFloorSettings> floorSettingsOffset = ((_o.FloorSettings == null) ? default(Offset<IFloorSettings>) : IFloorSettings.Pack(builder, _o.FloorSettings));
		VectorOffset keepMovementStatesOffset = default;
		if (_o.KeepMovementStates != null)
		{
			EKeepMovementState[] data = _o.KeepMovementStates.ToArray();
			keepMovementStatesOffset = CreateKeepMovementStatesVector(builder, data);
		}
		Offset<ISeamlessTeleportFinishConfig> seamlessTeleportFinishConfigOffset = ((_o.SeamlessTeleportFinishConfig == null) ? default(Offset<ISeamlessTeleportFinishConfig>) : ISeamlessTeleportFinishConfig.Pack(builder, _o.SeamlessTeleportFinishConfig));
		return CreateITeleportTransitionInSeamlessType(builder, _o.Type, effectDaPathOffset, _o.LeastTime, _o.EffectExpandTime, _o.EffectCollapseTime, sceneEffectDaPathOffset, transitionWeatherDaPathOffset, floorSettingsOffset, _o.IsTeleportInPlace, keepMovementStatesOffset, seamlessTeleportFinishConfigOffset, _o.IsNormalStreamingLoad, _o.NullMask);
	}
}
