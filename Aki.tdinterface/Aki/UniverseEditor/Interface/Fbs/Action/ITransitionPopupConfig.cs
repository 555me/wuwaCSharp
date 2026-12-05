using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITransitionPopupConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float Duration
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

	public TTransitionPopupStyle PopupStyleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTransitionPopupStyle.NONE;
			}
			return (TTransitionPopupStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ITransitionPopupConfig GetRootAsITransitionPopupConfig(ByteBuffer _bb)
	{
		return GetRootAsITransitionPopupConfig(_bb, default);
	}

	public static ITransitionPopupConfig GetRootAsITransitionPopupConfig(ByteBuffer _bb, ITransitionPopupConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITransitionPopupConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? PopupStyle<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ITransitionPopupArtText PopupStyleAsITransitionPopupArtText()
	{
		return this.PopupStyle<ITransitionPopupArtText>().Value;
	}

	public ITransitionPopupLeftBottomTransition PopupStyleAsITransitionPopupLeftBottomTransition()
	{
		return this.PopupStyle<ITransitionPopupLeftBottomTransition>().Value;
	}

	public ITransitionPopupLeftTopTip PopupStyleAsITransitionPopupLeftTopTip()
	{
		return this.PopupStyle<ITransitionPopupLeftTopTip>().Value;
	}

	public static Offset<ITransitionPopupConfig> CreateITransitionPopupConfig(FlatBufferBuilder builder, float Duration = 0f, TTransitionPopupStyle PopupStyle_type = TTransitionPopupStyle.NONE, int PopupStyleOffset = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPopupStyle(builder, PopupStyleOffset);
		AddDuration(builder, Duration);
		AddNullMask(builder, NullMask);
		AddPopupStyleType(builder, PopupStyle_type);
		return EndITransitionPopupConfig(builder);
	}

	public static void StartITransitionPopupConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDuration(FlatBufferBuilder builder, float duration)
	{
		builder.AddFloat(0, duration, 0.0);
	}

	public static void AddPopupStyleType(FlatBufferBuilder builder, TTransitionPopupStyle popupStyleType)
	{
		builder.AddByte(1, (byte)popupStyleType, (byte)0);
	}

	public static void AddPopupStyle(FlatBufferBuilder builder, int popupStyleOffset)
	{
		builder.AddOffset(2, popupStyleOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ITransitionPopupConfig> EndITransitionPopupConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITransitionPopupConfig>(builder.EndTable());
	}

	public ITransitionPopupConfigT UnPack()
	{
		ITransitionPopupConfigT transitionPopupConfigT = new ITransitionPopupConfigT();
		UnPackTo(transitionPopupConfigT);
		return transitionPopupConfigT;
	}

	public void UnPackTo(ITransitionPopupConfigT _o)
	{
		_o.Duration = Duration;
		_o.PopupStyle = new TTransitionPopupStyleUnion();
		_o.PopupStyle.Type = PopupStyleType;
		switch (PopupStyleType)
		{
		case TTransitionPopupStyle.ITransitionPopupArtText:
			_o.PopupStyle.Value = (this.PopupStyle<ITransitionPopupArtText>().HasValue ? this.PopupStyle<ITransitionPopupArtText>().Value.UnPack() : null);
			break;
		case TTransitionPopupStyle.ITransitionPopupLeftBottomTransition:
			_o.PopupStyle.Value = (this.PopupStyle<ITransitionPopupLeftBottomTransition>().HasValue ? this.PopupStyle<ITransitionPopupLeftBottomTransition>().Value.UnPack() : null);
			break;
		case TTransitionPopupStyle.ITransitionPopupLeftTopTip:
			_o.PopupStyle.Value = (this.PopupStyle<ITransitionPopupLeftTopTip>().HasValue ? this.PopupStyle<ITransitionPopupLeftTopTip>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<ITransitionPopupConfig> Pack(FlatBufferBuilder builder, ITransitionPopupConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTransitionPopupStyle popupStyle_type = ((_o.PopupStyle != null) ? _o.PopupStyle.Type : TTransitionPopupStyle.NONE);
		int popupStyleOffset = ((_o.PopupStyle != null) ? TTransitionPopupStyleUnion.Pack(builder, _o.PopupStyle) : 0);
		return CreateITransitionPopupConfig(builder, _o.Duration, popupStyle_type, popupStyleOffset, _o.NullMask);
	}
}
