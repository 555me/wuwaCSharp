using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetAudioState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IAudioState? AudioConfig
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IAudioState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetAudioState GetRootAsISetAudioState(ByteBuffer _bb)
	{
		return GetRootAsISetAudioState(_bb, default);
	}

	public static ISetAudioState GetRootAsISetAudioState(ByteBuffer _bb, ISetAudioState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetAudioState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISetAudioState> CreateISetAudioState(FlatBufferBuilder builder, Offset<IAudioState> AudioConfigOffset = default(Offset<IAudioState>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddAudioConfig(builder, AudioConfigOffset);
		return EndISetAudioState(builder);
	}

	public static void StartISetAudioState(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddAudioConfig(FlatBufferBuilder builder, Offset<IAudioState> audioConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, audioConfigOffset.Value, 0);
	}

	public static Offset<ISetAudioState> EndISetAudioState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetAudioState>(builder.EndTable());
	}

	public ISetAudioStateT UnPack()
	{
		ISetAudioStateT setAudioStateT = new ISetAudioStateT();
		UnPackTo(setAudioStateT);
		return setAudioStateT;
	}

	public void UnPackTo(ISetAudioStateT _o)
	{
		_o.AudioConfig = (AudioConfig.HasValue ? AudioConfig.Value.UnPack() : null);
	}

	public static Offset<ISetAudioState> Pack(FlatBufferBuilder builder, ISetAudioStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IAudioState> audioConfigOffset = ((_o.AudioConfig == null) ? default(Offset<IAudioState>) : IAudioState.Pack(builder, _o.AudioConfig));
		return CreateISetAudioState(builder, audioConfigOffset);
	}
}
