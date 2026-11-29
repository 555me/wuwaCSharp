using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAudioFade : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAudioFadeCurveType FadeCurve
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAudioFadeCurveType.Log3;
			}
			return (EAudioFadeCurveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int FadeDuration
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAudioFade GetRootAsIAudioFade(ByteBuffer _bb)
	{
		return GetRootAsIAudioFade(_bb, default);
	}

	public static IAudioFade GetRootAsIAudioFade(ByteBuffer _bb, IAudioFade obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAudioFade __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAudioFade> CreateIAudioFade(FlatBufferBuilder builder, EAudioFadeCurveType FadeCurve = EAudioFadeCurveType.Log3, int FadeDuration = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddFadeDuration(builder, FadeDuration);
		AddFadeCurve(builder, FadeCurve);
		return EndIAudioFade(builder);
	}

	public static void StartIAudioFade(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddFadeCurve(FlatBufferBuilder builder, EAudioFadeCurveType fadeCurve)
	{
		builder.AddByte(0, (byte)fadeCurve, (byte)0);
	}

	public static void AddFadeDuration(FlatBufferBuilder builder, int fadeDuration)
	{
		builder.AddInt(1, fadeDuration, 0);
	}

	public static Offset<IAudioFade> EndIAudioFade(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAudioFade>(builder.EndTable());
	}

	public IAudioFadeT UnPack()
	{
		IAudioFadeT audioFadeT = new IAudioFadeT();
		UnPackTo(audioFadeT);
		return audioFadeT;
	}

	public void UnPackTo(IAudioFadeT _o)
	{
		_o.FadeCurve = FadeCurve;
		_o.FadeDuration = FadeDuration;
	}

	public static Offset<IAudioFade> Pack(FlatBufferBuilder builder, IAudioFadeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAudioFade(builder, _o.FadeCurve, _o.FadeDuration);
	}
}
