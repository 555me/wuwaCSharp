using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcLeisureInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TNpcLeisureInteractOp OptionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TNpcLeisureInteractOp.NONE;
			}
			return (TNpcLeisureInteractOp)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static INpcLeisureInteract GetRootAsINpcLeisureInteract(ByteBuffer _bb)
	{
		return GetRootAsINpcLeisureInteract(_bb, default);
	}

	public static INpcLeisureInteract GetRootAsINpcLeisureInteract(ByteBuffer _bb, INpcLeisureInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcLeisureInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Option<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INpcExitCurrentInteract OptionAsINpcExitCurrentInteract()
	{
		return this.Option<INpcExitCurrentInteract>().Value;
	}

	public INpcSitDown OptionAsINpcSitDown()
	{
		return this.Option<INpcSitDown>().Value;
	}

	public INpcSwing OptionAsINpcSwing()
	{
		return this.Option<INpcSwing>().Value;
	}

	public INpcSwingGetUp OptionAsINpcSwingGetUp()
	{
		return this.Option<INpcSwingGetUp>().Value;
	}

	public static Offset<INpcLeisureInteract> CreateINpcLeisureInteract(FlatBufferBuilder builder, TNpcLeisureInteractOp Option_type = TNpcLeisureInteractOp.NONE, int OptionOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddOption(builder, OptionOffset);
		AddOptionType(builder, Option_type);
		return EndINpcLeisureInteract(builder);
	}

	public static void StartINpcLeisureInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddOptionType(FlatBufferBuilder builder, TNpcLeisureInteractOp optionType)
	{
		builder.AddByte(0, (byte)optionType, (byte)0);
	}

	public static void AddOption(FlatBufferBuilder builder, int optionOffset)
	{
		builder.AddOffset(1, optionOffset, 0);
	}

	public static Offset<INpcLeisureInteract> EndINpcLeisureInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcLeisureInteract>(builder.EndTable());
	}

	public INpcLeisureInteractT UnPack()
	{
		INpcLeisureInteractT npcLeisureInteractT = new INpcLeisureInteractT();
		UnPackTo(npcLeisureInteractT);
		return npcLeisureInteractT;
	}

	public void UnPackTo(INpcLeisureInteractT _o)
	{
		_o.Option = new TNpcLeisureInteractOpUnion();
		_o.Option.Type = OptionType;
		switch (OptionType)
		{
		case TNpcLeisureInteractOp.INpcExitCurrentInteract:
			_o.Option.Value = (this.Option<INpcExitCurrentInteract>().HasValue ? this.Option<INpcExitCurrentInteract>().Value.UnPack() : null);
			break;
		case TNpcLeisureInteractOp.INpcSitDown:
			_o.Option.Value = (this.Option<INpcSitDown>().HasValue ? this.Option<INpcSitDown>().Value.UnPack() : null);
			break;
		case TNpcLeisureInteractOp.INpcSwing:
			_o.Option.Value = (this.Option<INpcSwing>().HasValue ? this.Option<INpcSwing>().Value.UnPack() : null);
			break;
		case TNpcLeisureInteractOp.INpcSwingGetUp:
			_o.Option.Value = (this.Option<INpcSwingGetUp>().HasValue ? this.Option<INpcSwingGetUp>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<INpcLeisureInteract> Pack(FlatBufferBuilder builder, INpcLeisureInteractT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TNpcLeisureInteractOp option_type = ((_o.Option != null) ? _o.Option.Type : TNpcLeisureInteractOp.NONE);
		int optionOffset = ((_o.Option != null) ? TNpcLeisureInteractOpUnion.Pack(builder, _o.Option) : 0);
		return CreateINpcLeisureInteract(builder, option_type, optionOffset);
	}
}
