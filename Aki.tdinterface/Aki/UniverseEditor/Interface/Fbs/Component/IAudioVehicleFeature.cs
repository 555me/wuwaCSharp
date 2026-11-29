using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAudioVehicleFeature : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleFeatureFlag Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleFeatureFlag.None;
			}
			return (EVehicleFeatureFlag)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVehicleAudioConfig? AudioConfigs
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVehicleAudioConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAudioVehicleFeature GetRootAsIAudioVehicleFeature(ByteBuffer _bb)
	{
		return GetRootAsIAudioVehicleFeature(_bb, default);
	}

	public static IAudioVehicleFeature GetRootAsIAudioVehicleFeature(ByteBuffer _bb, IAudioVehicleFeature obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAudioVehicleFeature __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAudioVehicleFeature> CreateIAudioVehicleFeature(FlatBufferBuilder builder, EVehicleFeatureFlag Type = EVehicleFeatureFlag.None, Offset<IVehicleAudioConfig> AudioConfigsOffset = default(Offset<IVehicleAudioConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAudioConfigs(builder, AudioConfigsOffset);
		AddType(builder, Type);
		return EndIAudioVehicleFeature(builder);
	}

	public static void StartIAudioVehicleFeature(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EVehicleFeatureFlag type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddAudioConfigs(FlatBufferBuilder builder, Offset<IVehicleAudioConfig> audioConfigsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, audioConfigsOffset.Value, 0);
	}

	public static Offset<IAudioVehicleFeature> EndIAudioVehicleFeature(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAudioVehicleFeature>(builder.EndTable());
	}

	public IAudioVehicleFeatureT UnPack()
	{
		IAudioVehicleFeatureT audioVehicleFeatureT = new IAudioVehicleFeatureT();
		UnPackTo(audioVehicleFeatureT);
		return audioVehicleFeatureT;
	}

	public void UnPackTo(IAudioVehicleFeatureT _o)
	{
		_o.Type = Type;
		_o.AudioConfigs = (AudioConfigs.HasValue ? AudioConfigs.Value.UnPack() : null);
	}

	public static Offset<IAudioVehicleFeature> Pack(FlatBufferBuilder builder, IAudioVehicleFeatureT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVehicleAudioConfig> audioConfigsOffset = ((_o.AudioConfigs == null) ? default(Offset<IVehicleAudioConfig>) : IVehicleAudioConfig.Pack(builder, _o.AudioConfigs));
		return CreateIAudioVehicleFeature(builder, _o.Type, audioConfigsOffset);
	}
}
