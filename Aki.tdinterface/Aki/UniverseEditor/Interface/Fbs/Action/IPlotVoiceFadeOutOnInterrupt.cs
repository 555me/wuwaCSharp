using Aki.UniverseEditor.Interface.Fbs.Common;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlotVoiceFadeOutOnInterrupt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float FadeDuration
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

	public EAudioFadeCurveType FadeCurve
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EAudioFadeCurveType.Log3;
			}
			return (EAudioFadeCurveType)__p.bb.Get(num + __p.bb_pos);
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

	public static IPlotVoiceFadeOutOnInterrupt GetRootAsIPlotVoiceFadeOutOnInterrupt(ByteBuffer _bb)
	{
		return GetRootAsIPlotVoiceFadeOutOnInterrupt(_bb, default);
	}

	public static IPlotVoiceFadeOutOnInterrupt GetRootAsIPlotVoiceFadeOutOnInterrupt(ByteBuffer _bb, IPlotVoiceFadeOutOnInterrupt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlotVoiceFadeOutOnInterrupt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlotVoiceFadeOutOnInterrupt> CreateIPlotVoiceFadeOutOnInterrupt(FlatBufferBuilder builder, float FadeDuration = 0f, EAudioFadeCurveType FadeCurve = EAudioFadeCurveType.Log3, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddFadeDuration(builder, FadeDuration);
		AddNullMask(builder, NullMask);
		AddFadeCurve(builder, FadeCurve);
		return EndIPlotVoiceFadeOutOnInterrupt(builder);
	}

	public static void StartIPlotVoiceFadeOutOnInterrupt(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddFadeDuration(FlatBufferBuilder builder, float fadeDuration)
	{
		builder.AddFloat(0, fadeDuration, 0.0);
	}

	public static void AddFadeCurve(FlatBufferBuilder builder, EAudioFadeCurveType fadeCurve)
	{
		builder.AddByte(1, (byte)fadeCurve, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IPlotVoiceFadeOutOnInterrupt> EndIPlotVoiceFadeOutOnInterrupt(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlotVoiceFadeOutOnInterrupt>(builder.EndTable());
	}

	public IPlotVoiceFadeOutOnInterruptT UnPack()
	{
		IPlotVoiceFadeOutOnInterruptT plotVoiceFadeOutOnInterruptT = new IPlotVoiceFadeOutOnInterruptT();
		UnPackTo(plotVoiceFadeOutOnInterruptT);
		return plotVoiceFadeOutOnInterruptT;
	}

	public void UnPackTo(IPlotVoiceFadeOutOnInterruptT _o)
	{
		_o.FadeDuration = FadeDuration;
		_o.FadeCurve = FadeCurve;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlotVoiceFadeOutOnInterrupt> Pack(FlatBufferBuilder builder, IPlotVoiceFadeOutOnInterruptT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPlotVoiceFadeOutOnInterrupt(builder, _o.FadeDuration, _o.FadeCurve, _o.NullMask);
	}
}
