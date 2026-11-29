using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlotAudioConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IPlotVoiceFadeOutOnInterrupt? VoiceFadeOutOnInterrupt
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IPlotVoiceFadeOutOnInterrupt).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlotAudioConfig GetRootAsIPlotAudioConfig(ByteBuffer _bb)
	{
		return GetRootAsIPlotAudioConfig(_bb, default);
	}

	public static IPlotAudioConfig GetRootAsIPlotAudioConfig(ByteBuffer _bb, IPlotAudioConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotAudioConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlotAudioConfig> CreateIPlotAudioConfig(FlatBufferBuilder builder, Offset<IPlotVoiceFadeOutOnInterrupt> VoiceFadeOutOnInterruptOffset = default(Offset<IPlotVoiceFadeOutOnInterrupt>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddVoiceFadeOutOnInterrupt(builder, VoiceFadeOutOnInterruptOffset);
		return EndIPlotAudioConfig(builder);
	}

	public static void StartIPlotAudioConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddVoiceFadeOutOnInterrupt(FlatBufferBuilder builder, Offset<IPlotVoiceFadeOutOnInterrupt> voiceFadeOutOnInterruptOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, voiceFadeOutOnInterruptOffset.Value, 0);
	}

	public static Offset<IPlotAudioConfig> EndIPlotAudioConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlotAudioConfig>(builder.EndTable());
	}

	public IPlotAudioConfigT UnPack()
	{
		IPlotAudioConfigT plotAudioConfigT = new IPlotAudioConfigT();
		UnPackTo(plotAudioConfigT);
		return plotAudioConfigT;
	}

	public void UnPackTo(IPlotAudioConfigT _o)
	{
		_o.VoiceFadeOutOnInterrupt = (VoiceFadeOutOnInterrupt.HasValue ? VoiceFadeOutOnInterrupt.Value.UnPack() : null);
	}

	public static Offset<IPlotAudioConfig> Pack(FlatBufferBuilder builder, IPlotAudioConfigT _o)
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
		Offset<IPlotVoiceFadeOutOnInterrupt> voiceFadeOutOnInterruptOffset = ((_o.VoiceFadeOutOnInterrupt == null) ? default(Offset<IPlotVoiceFadeOutOnInterrupt>) : IPlotVoiceFadeOutOnInterrupt.Pack(builder, _o.VoiceFadeOutOnInterrupt));
		return CreateIPlotAudioConfig(builder, voiceFadeOutOnInterruptOffset);
	}
}
