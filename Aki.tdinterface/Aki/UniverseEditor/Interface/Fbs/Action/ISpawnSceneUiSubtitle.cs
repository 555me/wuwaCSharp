using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISpawnSceneUiSubtitle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESceneUiSubtitleOperationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESceneUiSubtitleOperationType.Spawn;
			}
			return (ESceneUiSubtitleOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Mark
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TSceneUiSubtitleStyle StyleType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TSceneUiSubtitleStyle.NONE;
			}
			return (TSceneUiSubtitleStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TSceneUiSubtitleText TextType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TSceneUiSubtitleText.NONE;
			}
			return (TSceneUiSubtitleText)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool RemoveAfterPlay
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

	public static ISpawnSceneUiSubtitle GetRootAsISpawnSceneUiSubtitle(ByteBuffer _bb)
	{
		return GetRootAsISpawnSceneUiSubtitle(_bb, default);
	}

	public static ISpawnSceneUiSubtitle GetRootAsISpawnSceneUiSubtitle(ByteBuffer _bb, ISpawnSceneUiSubtitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnSceneUiSubtitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMarkBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetMarkArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? Style<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISceneUiSubtitleAppear StyleAsISceneUiSubtitleAppear()
	{
		return this.Style<ISceneUiSubtitleAppear>().Value;
	}

	public ISceneUiSubtitleScatter StyleAsISceneUiSubtitleScatter()
	{
		return this.Style<ISceneUiSubtitleScatter>().Value;
	}

	public TTable? Text<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISceneUiSubtitleTextFlow TextAsISceneUiSubtitleTextFlow()
	{
		return this.Text<ISceneUiSubtitleTextFlow>().Value;
	}

	public ISceneUiSubtitleTextKey TextAsISceneUiSubtitleTextKey()
	{
		return this.Text<ISceneUiSubtitleTextKey>().Value;
	}

	public static Offset<ISpawnSceneUiSubtitle> CreateISpawnSceneUiSubtitle(FlatBufferBuilder builder, ESceneUiSubtitleOperationType Type = ESceneUiSubtitleOperationType.Spawn, StringOffset MarkOffset = default(StringOffset), TSceneUiSubtitleStyle Style_type = TSceneUiSubtitleStyle.NONE, int StyleOffset = 0, TSceneUiSubtitleText Text_type = TSceneUiSubtitleText.NONE, int TextOffset = 0, bool RemoveAfterPlay = false, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddText(builder, TextOffset);
		AddStyle(builder, StyleOffset);
		AddMark(builder, MarkOffset);
		AddNullMask(builder, NullMask);
		AddRemoveAfterPlay(builder, RemoveAfterPlay);
		AddTextType(builder, Text_type);
		AddStyleType(builder, Style_type);
		AddType(builder, Type);
		return EndISpawnSceneUiSubtitle(builder);
	}

	public static void StartISpawnSceneUiSubtitle(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, ESceneUiSubtitleOperationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMark(FlatBufferBuilder builder, StringOffset markOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, markOffset.Value, 0);
	}

	public static void AddStyleType(FlatBufferBuilder builder, TSceneUiSubtitleStyle styleType)
	{
		builder.AddByte(2, (byte)styleType, (byte)0);
	}

	public static void AddStyle(FlatBufferBuilder builder, int styleOffset)
	{
		builder.AddOffset(3, styleOffset, 0);
	}

	public static void AddTextType(FlatBufferBuilder builder, TSceneUiSubtitleText textType)
	{
		builder.AddByte(4, (byte)textType, (byte)0);
	}

	public static void AddText(FlatBufferBuilder builder, int textOffset)
	{
		builder.AddOffset(5, textOffset, 0);
	}

	public static void AddRemoveAfterPlay(FlatBufferBuilder builder, bool removeAfterPlay)
	{
		builder.AddBool(6, removeAfterPlay, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ISpawnSceneUiSubtitle> EndISpawnSceneUiSubtitle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISpawnSceneUiSubtitle>(builder.EndTable());
	}

	public ISpawnSceneUiSubtitleT UnPack()
	{
		ISpawnSceneUiSubtitleT spawnSceneUiSubtitleT = new ISpawnSceneUiSubtitleT();
		UnPackTo(spawnSceneUiSubtitleT);
		return spawnSceneUiSubtitleT;
	}

	public void UnPackTo(ISpawnSceneUiSubtitleT _o)
	{
		_o.Type = Type;
		_o.Mark = Mark;
		_o.Style = new TSceneUiSubtitleStyleUnion();
		_o.Style.Type = StyleType;
		switch (StyleType)
		{
		case TSceneUiSubtitleStyle.ISceneUiSubtitleAppear:
			_o.Style.Value = (this.Style<ISceneUiSubtitleAppear>().HasValue ? this.Style<ISceneUiSubtitleAppear>().Value.UnPack() : null);
			break;
		case TSceneUiSubtitleStyle.ISceneUiSubtitleScatter:
			_o.Style.Value = (this.Style<ISceneUiSubtitleScatter>().HasValue ? this.Style<ISceneUiSubtitleScatter>().Value.UnPack() : null);
			break;
		}
		_o.Text = new TSceneUiSubtitleTextUnion();
		_o.Text.Type = TextType;
		switch (TextType)
		{
		case TSceneUiSubtitleText.ISceneUiSubtitleTextFlow:
			_o.Text.Value = (this.Text<ISceneUiSubtitleTextFlow>().HasValue ? this.Text<ISceneUiSubtitleTextFlow>().Value.UnPack() : null);
			break;
		case TSceneUiSubtitleText.ISceneUiSubtitleTextKey:
			_o.Text.Value = (this.Text<ISceneUiSubtitleTextKey>().HasValue ? this.Text<ISceneUiSubtitleTextKey>().Value.UnPack() : null);
			break;
		}
		_o.RemoveAfterPlay = RemoveAfterPlay;
		_o.NullMask = NullMask;
	}

	public static Offset<ISpawnSceneUiSubtitle> Pack(FlatBufferBuilder builder, ISpawnSceneUiSubtitleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset markOffset = ((_o.Mark == null) ? default(StringOffset) : builder.CreateString(_o.Mark));
		TSceneUiSubtitleStyle style_type = ((_o.Style != null) ? _o.Style.Type : TSceneUiSubtitleStyle.NONE);
		int styleOffset = ((_o.Style != null) ? TSceneUiSubtitleStyleUnion.Pack(builder, _o.Style) : 0);
		TSceneUiSubtitleText text_type = ((_o.Text != null) ? _o.Text.Type : TSceneUiSubtitleText.NONE);
		int textOffset = ((_o.Text != null) ? TSceneUiSubtitleTextUnion.Pack(builder, _o.Text) : 0);
		return CreateISpawnSceneUiSubtitle(builder, _o.Type, markOffset, style_type, styleOffset, text_type, textOffset, _o.RemoveAfterPlay, _o.NullMask);
	}
}
