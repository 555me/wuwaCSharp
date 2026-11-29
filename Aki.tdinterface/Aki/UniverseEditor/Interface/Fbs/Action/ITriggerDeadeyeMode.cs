using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITriggerDeadeyeMode : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IDeadeyeFollowShooterConfig? FollowShooterConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IDeadeyeFollowShooterConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FocusOnTagsLength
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

	public float FocusRadius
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

	public float TimeScale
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

	public float TimeScaleTransitionTime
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

	public IDeadeyeFadeOutConfig? FadeOutConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IDeadeyeFadeOutConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDeadeyeEnergyConfig? EnergyConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IDeadeyeEnergyConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDeadeyeCameraConfig? DefaultLookAt
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IDeadeyeCameraConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDeadEyeEffectConfig? EffectConfig
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IDeadEyeEffectConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string FinishSendSelfEvent
	{
		get
		{
			int num = __p.__offset(22);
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
			int num = __p.__offset(24);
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

	public static ITriggerDeadeyeMode GetRootAsITriggerDeadeyeMode(ByteBuffer _bb)
	{
		return GetRootAsITriggerDeadeyeMode(_bb, default);
	}

	public static ITriggerDeadeyeMode GetRootAsITriggerDeadeyeMode(ByteBuffer _bb, ITriggerDeadeyeMode obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITriggerDeadeyeMode __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int FocusOnTags(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetFocusOnTagsBytes()
	{
		return __p.__vector_as_span<int>(6, 4);
	}

	public int[] GetFocusOnTagsArray()
	{
		return __p.__vector_as_array<int>(6);
	}

	public Span<byte> GetFinishSendSelfEventBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetFinishSendSelfEventArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public static Offset<ITriggerDeadeyeMode> CreateITriggerDeadeyeMode(FlatBufferBuilder builder, Offset<IDeadeyeFollowShooterConfig> FollowShooterConfigOffset = default(Offset<IDeadeyeFollowShooterConfig>), VectorOffset FocusOnTagsOffset = default(VectorOffset), float FocusRadius = 0f, float TimeScale = 0f, float TimeScaleTransitionTime = 0f, Offset<IDeadeyeFadeOutConfig> FadeOutConfigOffset = default(Offset<IDeadeyeFadeOutConfig>), Offset<IDeadeyeEnergyConfig> EnergyConfigOffset = default(Offset<IDeadeyeEnergyConfig>), Offset<IDeadeyeCameraConfig> DefaultLookAtOffset = default(Offset<IDeadeyeCameraConfig>), Offset<IDeadEyeEffectConfig> EffectConfigOffset = default(Offset<IDeadEyeEffectConfig>), StringOffset FinishSendSelfEventOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(11);
		AddFinishSendSelfEvent(builder, FinishSendSelfEventOffset);
		AddEffectConfig(builder, EffectConfigOffset);
		AddDefaultLookAt(builder, DefaultLookAtOffset);
		AddEnergyConfig(builder, EnergyConfigOffset);
		AddFadeOutConfig(builder, FadeOutConfigOffset);
		AddTimeScaleTransitionTime(builder, TimeScaleTransitionTime);
		AddTimeScale(builder, TimeScale);
		AddFocusRadius(builder, FocusRadius);
		AddFocusOnTags(builder, FocusOnTagsOffset);
		AddFollowShooterConfig(builder, FollowShooterConfigOffset);
		AddNullMask(builder, NullMask);
		return EndITriggerDeadeyeMode(builder);
	}

	public static void StartITriggerDeadeyeMode(FlatBufferBuilder builder)
	{
		builder.StartTable(11);
	}

	public static void AddFollowShooterConfig(FlatBufferBuilder builder, Offset<IDeadeyeFollowShooterConfig> followShooterConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, followShooterConfigOffset.Value, 0);
	}

	public static void AddFocusOnTags(FlatBufferBuilder builder, VectorOffset focusOnTagsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, focusOnTagsOffset.Value, 0);
	}

	public static VectorOffset CreateFocusOnTagsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateFocusOnTagsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFocusOnTagsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateFocusOnTagsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartFocusOnTagsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddFocusRadius(FlatBufferBuilder builder, float focusRadius)
	{
		builder.AddFloat(2, focusRadius, 0.0);
	}

	public static void AddTimeScale(FlatBufferBuilder builder, float timeScale)
	{
		builder.AddFloat(3, timeScale, 0.0);
	}

	public static void AddTimeScaleTransitionTime(FlatBufferBuilder builder, float timeScaleTransitionTime)
	{
		builder.AddFloat(4, timeScaleTransitionTime, 0.0);
	}

	public static void AddFadeOutConfig(FlatBufferBuilder builder, Offset<IDeadeyeFadeOutConfig> fadeOutConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, fadeOutConfigOffset.Value, 0);
	}

	public static void AddEnergyConfig(FlatBufferBuilder builder, Offset<IDeadeyeEnergyConfig> energyConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, energyConfigOffset.Value, 0);
	}

	public static void AddDefaultLookAt(FlatBufferBuilder builder, Offset<IDeadeyeCameraConfig> defaultLookAtOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, defaultLookAtOffset.Value, 0);
	}

	public static void AddEffectConfig(FlatBufferBuilder builder, Offset<IDeadEyeEffectConfig> effectConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, effectConfigOffset.Value, 0);
	}

	public static void AddFinishSendSelfEvent(FlatBufferBuilder builder, StringOffset finishSendSelfEventOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, finishSendSelfEventOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(10, nullMask, (byte)0);
	}

	public static Offset<ITriggerDeadeyeMode> EndITriggerDeadeyeMode(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITriggerDeadeyeMode>(builder.EndTable());
	}

	public ITriggerDeadeyeModeT UnPack()
	{
		ITriggerDeadeyeModeT triggerDeadeyeModeT = new ITriggerDeadeyeModeT();
		UnPackTo(triggerDeadeyeModeT);
		return triggerDeadeyeModeT;
	}

	public void UnPackTo(ITriggerDeadeyeModeT _o)
	{
		_o.FollowShooterConfig = (FollowShooterConfig.HasValue ? FollowShooterConfig.Value.UnPack() : null);
		_o.FocusOnTags = new List<int>();
		for (int i = 0; i < FocusOnTagsLength; i++)
		{
			_o.FocusOnTags.Add(FocusOnTags(i));
		}
		_o.FocusRadius = FocusRadius;
		_o.TimeScale = TimeScale;
		_o.TimeScaleTransitionTime = TimeScaleTransitionTime;
		_o.FadeOutConfig = (FadeOutConfig.HasValue ? FadeOutConfig.Value.UnPack() : null);
		_o.EnergyConfig = (EnergyConfig.HasValue ? EnergyConfig.Value.UnPack() : null);
		_o.DefaultLookAt = (DefaultLookAt.HasValue ? DefaultLookAt.Value.UnPack() : null);
		_o.EffectConfig = (EffectConfig.HasValue ? EffectConfig.Value.UnPack() : null);
		_o.FinishSendSelfEvent = FinishSendSelfEvent;
		_o.NullMask = NullMask;
	}

	public static Offset<ITriggerDeadeyeMode> Pack(FlatBufferBuilder builder, ITriggerDeadeyeModeT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IDeadeyeFollowShooterConfig> followShooterConfigOffset = ((_o.FollowShooterConfig == null) ? default(Offset<IDeadeyeFollowShooterConfig>) : IDeadeyeFollowShooterConfig.Pack(builder, _o.FollowShooterConfig));
		VectorOffset focusOnTagsOffset = default;
		if (_o.FocusOnTags != null)
		{
			int[] data = _o.FocusOnTags.ToArray();
			focusOnTagsOffset = CreateFocusOnTagsVector(builder, data);
		}
		Offset<IDeadeyeFadeOutConfig> fadeOutConfigOffset = ((_o.FadeOutConfig == null) ? default(Offset<IDeadeyeFadeOutConfig>) : IDeadeyeFadeOutConfig.Pack(builder, _o.FadeOutConfig));
		Offset<IDeadeyeEnergyConfig> energyConfigOffset = ((_o.EnergyConfig == null) ? default(Offset<IDeadeyeEnergyConfig>) : IDeadeyeEnergyConfig.Pack(builder, _o.EnergyConfig));
		Offset<IDeadeyeCameraConfig> defaultLookAtOffset = ((_o.DefaultLookAt == null) ? default(Offset<IDeadeyeCameraConfig>) : IDeadeyeCameraConfig.Pack(builder, _o.DefaultLookAt));
		Offset<IDeadEyeEffectConfig> effectConfigOffset = ((_o.EffectConfig == null) ? default(Offset<IDeadEyeEffectConfig>) : IDeadEyeEffectConfig.Pack(builder, _o.EffectConfig));
		StringOffset finishSendSelfEventOffset = ((_o.FinishSendSelfEvent == null) ? default(StringOffset) : builder.CreateString(_o.FinishSendSelfEvent));
		return CreateITriggerDeadeyeMode(builder, followShooterConfigOffset, focusOnTagsOffset, _o.FocusRadius, _o.TimeScale, _o.TimeScaleTransitionTime, fadeOutConfigOffset, energyConfigOffset, defaultLookAtOffset, effectConfigOffset, finishSendSelfEventOffset, _o.NullMask);
	}
}
