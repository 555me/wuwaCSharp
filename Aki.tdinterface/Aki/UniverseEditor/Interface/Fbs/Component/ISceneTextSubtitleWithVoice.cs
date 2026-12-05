using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISceneTextSubtitleWithVoice : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneTextType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneTextType.SubtitleWithVoice;
			}
			return (ESceneTextType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPlayFlow? Content
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPlayFlow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FontSize
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float BoxWidth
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

	public float BoxHeight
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

	public float Duration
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

	public bool AutoHide
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ESceneTextFadeInEffect FadeInEffect
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return ESceneTextFadeInEffect.None;
			}
			return (ESceneTextFadeInEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ESceneTextFadeOutEffect FadeOutEffect
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return ESceneTextFadeOutEffect.None;
			}
			return (ESceneTextFadeOutEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(22);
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

	public static ISceneTextSubtitleWithVoice GetRootAsISceneTextSubtitleWithVoice(ByteBuffer _bb)
	{
		return GetRootAsISceneTextSubtitleWithVoice(_bb, default);
	}

	public static ISceneTextSubtitleWithVoice GetRootAsISceneTextSubtitleWithVoice(ByteBuffer _bb, ISceneTextSubtitleWithVoice obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneTextSubtitleWithVoice __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISceneTextSubtitleWithVoice> CreateISceneTextSubtitleWithVoice(FlatBufferBuilder builder, ESceneTextType Type = ESceneTextType.SubtitleWithVoice, Offset<IPlayFlow> ContentOffset = default(Offset<IPlayFlow>), int FontSize = 0, float BoxWidth = 0f, float BoxHeight = 0f, float Duration = 0f, bool AutoHide = false, ESceneTextFadeInEffect FadeInEffect = ESceneTextFadeInEffect.None, ESceneTextFadeOutEffect FadeOutEffect = ESceneTextFadeOutEffect.None, byte NullMask = 0)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(10);
		AddDuration(builder, Duration);
		AddBoxHeight(builder, BoxHeight);
		AddBoxWidth(builder, BoxWidth);
		AddFontSize(builder, FontSize);
		AddContent(builder, ContentOffset);
		AddNullMask(builder, NullMask);
		AddFadeOutEffect(builder, FadeOutEffect);
		AddFadeInEffect(builder, FadeInEffect);
		AddAutoHide(builder, AutoHide);
		AddType(builder, Type);
		return EndISceneTextSubtitleWithVoice(builder);
	}

	public static void StartISceneTextSubtitleWithVoice(FlatBufferBuilder builder)
	{
		builder.StartTable(10);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneTextType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddContent(FlatBufferBuilder builder, Offset<IPlayFlow> contentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, contentOffset.Value, 0);
	}

	public static void AddFontSize(FlatBufferBuilder builder, int fontSize)
	{
		builder.AddInt(2, fontSize, 0);
	}

	public static void AddBoxWidth(FlatBufferBuilder builder, float boxWidth)
	{
		builder.AddFloat(3, boxWidth, 0.0);
	}

	public static void AddBoxHeight(FlatBufferBuilder builder, float boxHeight)
	{
		builder.AddFloat(4, boxHeight, 0.0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(5, duration, 0.0);
	}

	public static void AddAutoHide(FlatBufferBuilder builder, bool autoHide)
	{
		builder.AddBool(6, autoHide, false);
	}

	public static void AddFadeInEffect(FlatBufferBuilder builder, ESceneTextFadeInEffect fadeInEffect)
	{
		builder.AddByte(7, (byte)fadeInEffect, (byte)0);
	}

	public static void AddFadeOutEffect(FlatBufferBuilder builder, ESceneTextFadeOutEffect fadeOutEffect)
	{
		builder.AddByte(8, (byte)fadeOutEffect, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(9, nullMask, (byte)0);
	}

	public static Offset<ISceneTextSubtitleWithVoice> EndISceneTextSubtitleWithVoice(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneTextSubtitleWithVoice>(builder.EndTable());
	}

	public ISceneTextSubtitleWithVoiceT UnPack()
	{
		ISceneTextSubtitleWithVoiceT sceneTextSubtitleWithVoiceT = new ISceneTextSubtitleWithVoiceT();
		UnPackTo(sceneTextSubtitleWithVoiceT);
		return sceneTextSubtitleWithVoiceT;
	}

	public void UnPackTo(ISceneTextSubtitleWithVoiceT _o)
	{
		_o.Type = Type;
		_o.Content = (Content.HasValue ? Content.Value.UnPack() : null);
		_o.FontSize = FontSize;
		_o.BoxWidth = BoxWidth;
		_o.BoxHeight = BoxHeight;
		_o.Duration = Duration;
		_o.AutoHide = AutoHide;
		_o.FadeInEffect = FadeInEffect;
		_o.FadeOutEffect = FadeOutEffect;
		_o.NullMask = NullMask;
	}

	public static Offset<ISceneTextSubtitleWithVoice> Pack(FlatBufferBuilder builder, ISceneTextSubtitleWithVoiceT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPlayFlow> contentOffset = ((_o.Content == null) ? default(Offset<IPlayFlow>) : IPlayFlow.Pack(builder, _o.Content));
		return CreateISceneTextSubtitleWithVoice(builder, _o.Type, contentOffset, _o.FontSize, _o.BoxWidth, _o.BoxHeight, _o.Duration, _o.AutoHide, _o.FadeInEffect, _o.FadeOutEffect, _o.NullMask);
	}
}
