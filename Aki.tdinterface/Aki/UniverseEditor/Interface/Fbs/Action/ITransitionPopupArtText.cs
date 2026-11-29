using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITransitionPopupArtText : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETransitionPopupStyleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETransitionPopupStyleType.LeftTopTip;
			}
			return (ETransitionPopupStyleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ITransitionPopupYuanChengArtText? ArtTextType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ITransitionPopupYuanChengArtText).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITransitionPopupArtText GetRootAsITransitionPopupArtText(ByteBuffer _bb)
	{
		return GetRootAsITransitionPopupArtText(_bb, default);
	}

	public static ITransitionPopupArtText GetRootAsITransitionPopupArtText(ByteBuffer _bb, ITransitionPopupArtText obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITransitionPopupArtText __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITransitionPopupArtText> CreateITransitionPopupArtText(FlatBufferBuilder builder, ETransitionPopupStyleType Type = ETransitionPopupStyleType.LeftTopTip, Offset<ITransitionPopupYuanChengArtText> ArtTextTypeOffset = default(Offset<ITransitionPopupYuanChengArtText>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddArtTextType(builder, ArtTextTypeOffset);
		AddType(builder, Type);
		return EndITransitionPopupArtText(builder);
	}

	public static void StartITransitionPopupArtText(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ETransitionPopupStyleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddArtTextType(FlatBufferBuilder builder, Offset<ITransitionPopupYuanChengArtText> artTextTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, artTextTypeOffset.Value, 0);
	}

	public static Offset<ITransitionPopupArtText> EndITransitionPopupArtText(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITransitionPopupArtText>(builder.EndTable());
	}

	public ITransitionPopupArtTextT UnPack()
	{
		ITransitionPopupArtTextT transitionPopupArtTextT = new ITransitionPopupArtTextT();
		UnPackTo(transitionPopupArtTextT);
		return transitionPopupArtTextT;
	}

	public void UnPackTo(ITransitionPopupArtTextT _o)
	{
		_o.Type = Type;
		_o.ArtTextType = (ArtTextType.HasValue ? ArtTextType.Value.UnPack() : null);
	}

	public static Offset<ITransitionPopupArtText> Pack(FlatBufferBuilder builder, ITransitionPopupArtTextT _o)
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
		Offset<ITransitionPopupYuanChengArtText> artTextTypeOffset = ((_o.ArtTextType == null) ? default(Offset<ITransitionPopupYuanChengArtText>) : ITransitionPopupYuanChengArtText.Pack(builder, _o.ArtTextType));
		return CreateITransitionPopupArtText(builder, _o.Type, artTextTypeOffset);
	}
}
