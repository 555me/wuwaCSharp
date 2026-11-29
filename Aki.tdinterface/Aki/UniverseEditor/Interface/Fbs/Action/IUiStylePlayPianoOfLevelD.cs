using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IUiStylePlayPianoOfLevelD : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EUiStyleTypeOfLevelD Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EUiStyleTypeOfLevelD.GiantSubtitle;
			}
			return (EUiStyleTypeOfLevelD)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVector2? Position
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVector2? TextBoxSize
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FontSize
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

	public float Duration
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

	public EPlayPianoFadeInEffect FadeInEffect
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EPlayPianoFadeInEffect.None;
			}
			return (EPlayPianoFadeInEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPlayPianoFadeOutEffect FadeOutEffect
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return EPlayPianoFadeOutEffect.None;
			}
			return (EPlayPianoFadeOutEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IUiStylePlayPianoOfLevelD GetRootAsIUiStylePlayPianoOfLevelD(ByteBuffer _bb)
	{
		return GetRootAsIUiStylePlayPianoOfLevelD(_bb, default);
	}

	public static IUiStylePlayPianoOfLevelD GetRootAsIUiStylePlayPianoOfLevelD(ByteBuffer _bb, IUiStylePlayPianoOfLevelD obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IUiStylePlayPianoOfLevelD __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IUiStylePlayPianoOfLevelD> CreateIUiStylePlayPianoOfLevelD(FlatBufferBuilder builder, EUiStyleTypeOfLevelD Type = EUiStyleTypeOfLevelD.GiantSubtitle, Offset<IVector2> PositionOffset = default(Offset<IVector2>), Offset<IVector2> TextBoxSizeOffset = default(Offset<IVector2>), int FontSize = 0, float Duration = 0f, EPlayPianoFadeInEffect FadeInEffect = EPlayPianoFadeInEffect.None, EPlayPianoFadeOutEffect FadeOutEffect = EPlayPianoFadeOutEffect.None, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddDuration(builder, Duration);
		AddFontSize(builder, FontSize);
		AddTextBoxSize(builder, TextBoxSizeOffset);
		AddPosition(builder, PositionOffset);
		AddNullMask(builder, NullMask);
		AddFadeOutEffect(builder, FadeOutEffect);
		AddFadeInEffect(builder, FadeInEffect);
		AddType(builder, Type);
		return EndIUiStylePlayPianoOfLevelD(builder);
	}

	public static void StartIUiStylePlayPianoOfLevelD(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, EUiStyleTypeOfLevelD type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVector2> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, positionOffset.Value, 0);
	}

	public static void AddTextBoxSize(FlatBufferBuilder builder, Offset<IVector2> textBoxSizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, textBoxSizeOffset.Value, 0);
	}

	public static void AddFontSize(FlatBufferBuilder builder, int fontSize)
	{
		builder.AddInt(3, fontSize, 0);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(4, duration, 0.0);
	}

	public static void AddFadeInEffect(FlatBufferBuilder builder, EPlayPianoFadeInEffect fadeInEffect)
	{
		builder.AddByte(5, (byte)fadeInEffect, (byte)0);
	}

	public static void AddFadeOutEffect(FlatBufferBuilder builder, EPlayPianoFadeOutEffect fadeOutEffect)
	{
		builder.AddByte(6, (byte)fadeOutEffect, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IUiStylePlayPianoOfLevelD> EndIUiStylePlayPianoOfLevelD(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IUiStylePlayPianoOfLevelD>(builder.EndTable());
	}

	public IUiStylePlayPianoOfLevelDT UnPack()
	{
		IUiStylePlayPianoOfLevelDT uiStylePlayPianoOfLevelDT = new IUiStylePlayPianoOfLevelDT();
		UnPackTo(uiStylePlayPianoOfLevelDT);
		return uiStylePlayPianoOfLevelDT;
	}

	public void UnPackTo(IUiStylePlayPianoOfLevelDT _o)
	{
		_o.Type = Type;
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.TextBoxSize = (TextBoxSize.HasValue ? TextBoxSize.Value.UnPack() : null);
		_o.FontSize = FontSize;
		_o.Duration = Duration;
		_o.FadeInEffect = FadeInEffect;
		_o.FadeOutEffect = FadeOutEffect;
		_o.NullMask = NullMask;
	}

	public static Offset<IUiStylePlayPianoOfLevelD> Pack(FlatBufferBuilder builder, IUiStylePlayPianoOfLevelDT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVector2> positionOffset = ((_o.Position == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.Position));
		Offset<IVector2> textBoxSizeOffset = ((_o.TextBoxSize == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.TextBoxSize));
		return CreateIUiStylePlayPianoOfLevelD(builder, _o.Type, positionOffset, textBoxSizeOffset, _o.FontSize, _o.Duration, _o.FadeInEffect, _o.FadeOutEffect, _o.NullMask);
	}
}
