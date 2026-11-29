using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IJigsawItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TFillConfig FillCfgType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TFillConfig.NONE;
			}
			return (TFillConfig)__p.bb.Get(num + __p.bb_pos);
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

	public static IJigsawItem GetRootAsIJigsawItem(ByteBuffer _bb)
	{
		return GetRootAsIJigsawItem(_bb, default);
	}

	public static IJigsawItem GetRootAsIJigsawItem(ByteBuffer _bb, IJigsawItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IJigsawItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? FillCfg<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDirectionFill FillCfgAsIDirectionFill()
	{
		return this.FillCfg<IDirectionFill>().Value;
	}

	public IFixedFill FillCfgAsIFixedFill()
	{
		return this.FillCfg<IFixedFill>().Value;
	}

	public static Offset<IJigsawItem> CreateIJigsawItem(FlatBufferBuilder builder, bool Disabled = false, TFillConfig FillCfg_type = TFillConfig.NONE, int FillCfgOffset = 0, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFillCfg(builder, FillCfgOffset);
		AddNullMask(builder, NullMask);
		AddFillCfgType(builder, FillCfg_type);
		AddDisabled(builder, Disabled);
		return EndIJigsawItem(builder);
	}

	public static void StartIJigsawItem(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddFillCfgType(FlatBufferBuilder builder, TFillConfig fillCfgType)
	{
		builder.AddByte(1, (byte)fillCfgType, (byte)0);
	}

	public static void AddFillCfg(FlatBufferBuilder builder, int fillCfgOffset)
	{
		builder.AddOffset(2, fillCfgOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IJigsawItem> EndIJigsawItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IJigsawItem>(builder.EndTable());
	}

	public IJigsawItemT UnPack()
	{
		IJigsawItemT jigsawItemT = new IJigsawItemT();
		UnPackTo(jigsawItemT);
		return jigsawItemT;
	}

	public void UnPackTo(IJigsawItemT _o)
	{
		_o.Disabled = Disabled;
		_o.FillCfg = new TFillConfigUnion();
		_o.FillCfg.Type = FillCfgType;
		switch (FillCfgType)
		{
		case TFillConfig.IDirectionFill:
			_o.FillCfg.Value = (this.FillCfg<IDirectionFill>().HasValue ? this.FillCfg<IDirectionFill>().Value.UnPack() : null);
			break;
		case TFillConfig.IFixedFill:
			_o.FillCfg.Value = (this.FillCfg<IFixedFill>().HasValue ? this.FillCfg<IFixedFill>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IJigsawItem> Pack(FlatBufferBuilder builder, IJigsawItemT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TFillConfig fillCfg_type = ((_o.FillCfg != null) ? _o.FillCfg.Type : TFillConfig.NONE);
		int fillCfgOffset = ((_o.FillCfg != null) ? TFillConfigUnion.Pack(builder, _o.FillCfg) : 0);
		return CreateIJigsawItem(builder, _o.Disabled, fillCfg_type, fillCfgOffset, _o.NullMask);
	}
}
