using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISceneUiSubtitleLanguageOverride : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public string Language
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TSceneUiSubtitlePosition PositionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSceneUiSubtitlePosition.NONE;
			}
			return (TSceneUiSubtitlePosition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Scale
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static ISceneUiSubtitleLanguageOverride GetRootAsISceneUiSubtitleLanguageOverride(ByteBuffer _bb)
	{
		return GetRootAsISceneUiSubtitleLanguageOverride(_bb, default);
	}

	public static ISceneUiSubtitleLanguageOverride GetRootAsISceneUiSubtitleLanguageOverride(ByteBuffer _bb, ISceneUiSubtitleLanguageOverride obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISceneUiSubtitleLanguageOverride __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetLanguageBytes()
	{
		return __p.__vector_as_span<byte>(4, 1);
	}

	public byte[] GetLanguageArray()
	{
		return __p.__vector_as_array<byte>(4);
	}

	public TTable? Position<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISceneUiSubtitlePosition PositionAsISceneUiSubtitlePosition()
	{
		return this.Position<ISceneUiSubtitlePosition>().Value;
	}

	public ISceneUiSubtitlePositionEntity PositionAsISceneUiSubtitlePositionEntity()
	{
		return this.Position<ISceneUiSubtitlePositionEntity>().Value;
	}

	public static Offset<ISceneUiSubtitleLanguageOverride> CreateISceneUiSubtitleLanguageOverride(FlatBufferBuilder builder, StringOffset LanguageOffset = default(StringOffset), TSceneUiSubtitlePosition Position_type = TSceneUiSubtitlePosition.NONE, int PositionOffset = 0, float Scale = 0f, byte NullMask = 0)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddScale(builder, Scale);
		AddPosition(builder, PositionOffset);
		AddLanguage(builder, LanguageOffset);
		AddNullMask(builder, NullMask);
		AddPositionType(builder, Position_type);
		return EndISceneUiSubtitleLanguageOverride(builder);
	}

	public static void StartISceneUiSubtitleLanguageOverride(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddLanguage(FlatBufferBuilder builder, StringOffset languageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, languageOffset.Value, 0);
	}

	public static void AddPositionType(FlatBufferBuilder builder, TSceneUiSubtitlePosition positionType)
	{
		builder.AddByte(1, (byte)positionType, (byte)0);
	}

	public static void AddPosition(FlatBufferBuilder builder, int positionOffset)
	{
		builder.AddOffset(2, positionOffset, 0);
	}

	public static void AddScale(FlatBufferBuilder builder, float scale)
	{
		builder.AddFloat(3, scale, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<ISceneUiSubtitleLanguageOverride> EndISceneUiSubtitleLanguageOverride(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISceneUiSubtitleLanguageOverride>(builder.EndTable());
	}

	public ISceneUiSubtitleLanguageOverrideT UnPack()
	{
		ISceneUiSubtitleLanguageOverrideT sceneUiSubtitleLanguageOverrideT = new ISceneUiSubtitleLanguageOverrideT();
		UnPackTo(sceneUiSubtitleLanguageOverrideT);
		return sceneUiSubtitleLanguageOverrideT;
	}

	public void UnPackTo(ISceneUiSubtitleLanguageOverrideT _o)
	{
		_o.Language = Language;
		_o.Position = new TSceneUiSubtitlePositionUnion();
		_o.Position.Type = PositionType;
		switch (PositionType)
		{
		case TSceneUiSubtitlePosition.ISceneUiSubtitlePosition:
			_o.Position.Value = (this.Position<ISceneUiSubtitlePosition>().HasValue ? this.Position<ISceneUiSubtitlePosition>().Value.UnPack() : null);
			break;
		case TSceneUiSubtitlePosition.ISceneUiSubtitlePositionEntity:
			_o.Position.Value = (this.Position<ISceneUiSubtitlePositionEntity>().HasValue ? this.Position<ISceneUiSubtitlePositionEntity>().Value.UnPack() : null);
			break;
		}
		_o.Scale = Scale;
		_o.NullMask = NullMask;
	}

	public static Offset<ISceneUiSubtitleLanguageOverride> Pack(FlatBufferBuilder builder, ISceneUiSubtitleLanguageOverrideT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset languageOffset = ((_o.Language == null) ? default(StringOffset) : builder.CreateString(_o.Language));
		TSceneUiSubtitlePosition position_type = ((_o.Position != null) ? _o.Position.Type : TSceneUiSubtitlePosition.NONE);
		int positionOffset = ((_o.Position != null) ? TSceneUiSubtitlePositionUnion.Pack(builder, _o.Position) : 0);
		return CreateISceneUiSubtitleLanguageOverride(builder, languageOffset, position_type, positionOffset, _o.Scale, _o.NullMask);
	}
}
