using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITransitionPopupYuanChengArtText : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETransitionPopupArtTextType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETransitionPopupArtTextType.YuanCheng;
			}
			return (ETransitionPopupArtTextType)__p.bb.Get(num + __p.bb_pos);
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

	public string Texture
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

	public string SubtitleText
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITransitionPopupYuanChengArtText GetRootAsITransitionPopupYuanChengArtText(ByteBuffer _bb)
	{
		return GetRootAsITransitionPopupYuanChengArtText(_bb, default);
	}

	public static ITransitionPopupYuanChengArtText GetRootAsITransitionPopupYuanChengArtText(ByteBuffer _bb, ITransitionPopupYuanChengArtText obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITransitionPopupYuanChengArtText __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetTextureBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetTextureArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetSubtitleTextBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetSubtitleTextArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<ITransitionPopupYuanChengArtText> CreateITransitionPopupYuanChengArtText(FlatBufferBuilder builder, ETransitionPopupArtTextType Type = ETransitionPopupArtTextType.YuanCheng, Offset<IVector2> PositionOffset = default(Offset<IVector2>), StringOffset TextureOffset = default(StringOffset), StringOffset SubtitleTextOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSubtitleText(builder, SubtitleTextOffset);
		AddTexture(builder, TextureOffset);
		AddPosition(builder, PositionOffset);
		AddType(builder, Type);
		return EndITransitionPopupYuanChengArtText(builder);
	}

	public static void StartITransitionPopupYuanChengArtText(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ETransitionPopupArtTextType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVector2> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, positionOffset.Value, 0);
	}

	public static void AddTexture(FlatBufferBuilder builder, StringOffset textureOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, textureOffset.Value, 0);
	}

	public static void AddSubtitleText(FlatBufferBuilder builder, StringOffset subtitleTextOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, subtitleTextOffset.Value, 0);
	}

	public static Offset<ITransitionPopupYuanChengArtText> EndITransitionPopupYuanChengArtText(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITransitionPopupYuanChengArtText>(builder.EndTable());
	}

	public ITransitionPopupYuanChengArtTextT UnPack()
	{
		ITransitionPopupYuanChengArtTextT transitionPopupYuanChengArtTextT = new ITransitionPopupYuanChengArtTextT();
		UnPackTo(transitionPopupYuanChengArtTextT);
		return transitionPopupYuanChengArtTextT;
	}

	public void UnPackTo(ITransitionPopupYuanChengArtTextT _o)
	{
		_o.Type = Type;
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.Texture = Texture;
		_o.SubtitleText = SubtitleText;
	}

	public static Offset<ITransitionPopupYuanChengArtText> Pack(FlatBufferBuilder builder, ITransitionPopupYuanChengArtTextT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVector2> positionOffset = ((_o.Position == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.Position));
		StringOffset textureOffset = ((_o.Texture == null) ? default(StringOffset) : builder.CreateString(_o.Texture));
		StringOffset subtitleTextOffset = ((_o.SubtitleText == null) ? default(StringOffset) : builder.CreateString(_o.SubtitleText));
		return CreateITransitionPopupYuanChengArtText(builder, _o.Type, positionOffset, textureOffset, subtitleTextOffset);
	}
}
