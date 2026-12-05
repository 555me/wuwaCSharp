using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISkyboxComponent : IFlatbufferObject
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

	public string WeatherDataAsset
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

	public string PPTODDataAsset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int SkyboxSetting
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float FadeTime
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

	public float Priority
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public TTriggerMode TriggerModeType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return TTriggerMode.NONE;
			}
			return (TTriggerMode)__p.bb.Get(num + __p.bb_pos);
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

	public static ISkyboxComponent GetRootAsISkyboxComponent(ByteBuffer _bb)
	{
		return GetRootAsISkyboxComponent(_bb, default);
	}

	public static ISkyboxComponent GetRootAsISkyboxComponent(ByteBuffer _bb, ISkyboxComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISkyboxComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetWeatherDataAssetBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetWeatherDataAssetArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public Span<byte> GetPPTODDataAssetBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetPPTODDataAssetArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public TTable? TriggerMode<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISkyboxDistanceTrigger TriggerModeAsISkyboxDistanceTrigger()
	{
		return this.TriggerMode<ISkyboxDistanceTrigger>().Value;
	}

	public ISkyboxGlobalTrigger TriggerModeAsISkyboxGlobalTrigger()
	{
		return this.TriggerMode<ISkyboxGlobalTrigger>().Value;
	}

	public static Offset<ISkyboxComponent> CreateISkyboxComponent(FlatBufferBuilder builder, bool Disabled = false, StringOffset WeatherDataAssetOffset = default(StringOffset), StringOffset PPTODDataAssetOffset = default(StringOffset), int SkyboxSetting = 0, float FadeTime = 0f, float Priority = 0f, TTriggerMode TriggerMode_type = TTriggerMode.NONE, int TriggerModeOffset = 0, byte NullMask = 0)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddTriggerMode(builder, TriggerModeOffset);
		AddPriority(builder, Priority);
		AddFadeTime(builder, FadeTime);
		AddSkyboxSetting(builder, SkyboxSetting);
		AddPPTODDataAsset(builder, PPTODDataAssetOffset);
		AddWeatherDataAsset(builder, WeatherDataAssetOffset);
		AddNullMask(builder, NullMask);
		AddTriggerModeType(builder, TriggerMode_type);
		AddDisabled(builder, Disabled);
		return EndISkyboxComponent(builder);
	}

	public static void StartISkyboxComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddWeatherDataAsset(FlatBufferBuilder builder, StringOffset weatherDataAssetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, weatherDataAssetOffset.Value, 0);
	}

	public static void AddPPTODDataAsset(FlatBufferBuilder builder, StringOffset pPTODDataAssetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, pPTODDataAssetOffset.Value, 0);
	}

	public static void AddSkyboxSetting(FlatBufferBuilder builder, int skyboxSetting)
	{
		builder.AddInt(3, skyboxSetting, 0);
	}

	public static void AddFadeTime(FlatBufferBuilder builder, float fadeTime)
	{
		builder.AddFloat(4, fadeTime, 0.0);
	}

	public static void AddPriority(FlatBufferBuilder builder, float priority)
	{
		builder.AddFloat(5, priority, 0.0);
	}

	public static void AddTriggerModeType(FlatBufferBuilder builder, TTriggerMode triggerModeType)
	{
		builder.AddByte(6, (byte)triggerModeType, (byte)0);
	}

	public static void AddTriggerMode(FlatBufferBuilder builder, int triggerModeOffset)
	{
		builder.AddOffset(7, triggerModeOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<ISkyboxComponent> EndISkyboxComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISkyboxComponent>(builder.EndTable());
	}

	public ISkyboxComponentT UnPack()
	{
		ISkyboxComponentT skyboxComponentT = new ISkyboxComponentT();
		UnPackTo(skyboxComponentT);
		return skyboxComponentT;
	}

	public void UnPackTo(ISkyboxComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.WeatherDataAsset = WeatherDataAsset;
		_o.PPTODDataAsset = PPTODDataAsset;
		_o.SkyboxSetting = SkyboxSetting;
		_o.FadeTime = FadeTime;
		_o.Priority = Priority;
		_o.TriggerMode = new TTriggerModeUnion();
		_o.TriggerMode.Type = TriggerModeType;
		switch (TriggerModeType)
		{
		case TTriggerMode.ISkyboxDistanceTrigger:
			_o.TriggerMode.Value = (this.TriggerMode<ISkyboxDistanceTrigger>().HasValue ? this.TriggerMode<ISkyboxDistanceTrigger>().Value.UnPack() : null);
			break;
		case TTriggerMode.ISkyboxGlobalTrigger:
			_o.TriggerMode.Value = (this.TriggerMode<ISkyboxGlobalTrigger>().HasValue ? this.TriggerMode<ISkyboxGlobalTrigger>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ISkyboxComponent> Pack(FlatBufferBuilder builder, ISkyboxComponentT _o)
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
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset weatherDataAssetOffset = ((_o.WeatherDataAsset == null) ? default(StringOffset) : builder.CreateString(_o.WeatherDataAsset));
		StringOffset pPTODDataAssetOffset = ((_o.PPTODDataAsset == null) ? default(StringOffset) : builder.CreateString(_o.PPTODDataAsset));
		TTriggerMode triggerMode_type = ((_o.TriggerMode != null) ? _o.TriggerMode.Type : TTriggerMode.NONE);
		int triggerModeOffset = ((_o.TriggerMode != null) ? TTriggerModeUnion.Pack(builder, _o.TriggerMode) : 0);
		return CreateISkyboxComponent(builder, _o.Disabled, weatherDataAssetOffset, pPTODDataAssetOffset, _o.SkyboxSetting, _o.FadeTime, _o.Priority, triggerMode_type, triggerModeOffset, _o.NullMask);
	}
}
