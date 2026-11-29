using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ITalkItemStyleSceneUiSubtitle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ETalkItemStyle Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ETalkItemStyle.InnerVoice;
			}
			return (ETalkItemStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TSceneUiSubtitleStyle StyleType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSceneUiSubtitleStyle.NONE;
			}
			return (TSceneUiSubtitleStyle)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITalkItemStyleSceneUiSubtitle GetRootAsITalkItemStyleSceneUiSubtitle(ByteBuffer _bb)
	{
		return GetRootAsITalkItemStyleSceneUiSubtitle(_bb, default);
	}

	public static ITalkItemStyleSceneUiSubtitle GetRootAsITalkItemStyleSceneUiSubtitle(ByteBuffer _bb, ITalkItemStyleSceneUiSubtitle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITalkItemStyleSceneUiSubtitle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Style<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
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

	public static Offset<ITalkItemStyleSceneUiSubtitle> CreateITalkItemStyleSceneUiSubtitle(FlatBufferBuilder builder, ETalkItemStyle Type = ETalkItemStyle.InnerVoice, TSceneUiSubtitleStyle Style_type = TSceneUiSubtitleStyle.NONE, int StyleOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddStyle(builder, StyleOffset);
		AddStyleType(builder, Style_type);
		AddType(builder, Type);
		return EndITalkItemStyleSceneUiSubtitle(builder);
	}

	public static void StartITalkItemStyleSceneUiSubtitle(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ETalkItemStyle type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddStyleType(FlatBufferBuilder builder, TSceneUiSubtitleStyle styleType)
	{
		builder.AddByte(1, (byte)styleType, (byte)0);
	}

	public static void AddStyle(FlatBufferBuilder builder, int styleOffset)
	{
		builder.AddOffset(2, styleOffset, 0);
	}

	public static Offset<ITalkItemStyleSceneUiSubtitle> EndITalkItemStyleSceneUiSubtitle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITalkItemStyleSceneUiSubtitle>(builder.EndTable());
	}

	public ITalkItemStyleSceneUiSubtitleT UnPack()
	{
		ITalkItemStyleSceneUiSubtitleT talkItemStyleSceneUiSubtitleT = new ITalkItemStyleSceneUiSubtitleT();
		UnPackTo(talkItemStyleSceneUiSubtitleT);
		return talkItemStyleSceneUiSubtitleT;
	}

	public void UnPackTo(ITalkItemStyleSceneUiSubtitleT _o)
	{
		_o.Type = Type;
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
	}

	public static Offset<ITalkItemStyleSceneUiSubtitle> Pack(FlatBufferBuilder builder, ITalkItemStyleSceneUiSubtitleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSceneUiSubtitleStyle style_type = ((_o.Style != null) ? _o.Style.Type : TSceneUiSubtitleStyle.NONE);
		int styleOffset = ((_o.Style != null) ? TSceneUiSubtitleStyleUnion.Pack(builder, _o.Style) : 0);
		return CreateITalkItemStyleSceneUiSubtitle(builder, _o.Type, style_type, styleOffset);
	}
}
