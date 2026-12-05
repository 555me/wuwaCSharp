using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IInteractOptionConfirmBox : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TInteractOptionConfirmBoxOption TypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TInteractOptionConfirmBoxOption.NONE;
			}
			return (TInteractOptionConfirmBoxOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInteractOptionConfirmBox GetRootAsIInteractOptionConfirmBox(ByteBuffer _bb)
	{
		return GetRootAsIInteractOptionConfirmBox(_bb, default);
	}

	public static IInteractOptionConfirmBox GetRootAsIInteractOptionConfirmBox(ByteBuffer _bb, IInteractOptionConfirmBox obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractOptionConfirmBox __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Type<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICommonConfirmBox TypeAsICommonConfirmBox()
	{
		return this.Type<ICommonConfirmBox>().Value;
	}

	public IHonamiStoryCorruptedChestConfirmBox TypeAsIHonamiStoryCorruptedChestConfirmBox()
	{
		return this.Type<IHonamiStoryCorruptedChestConfirmBox>().Value;
	}

	public IHonamiStoryEvacuateConfirmBox TypeAsIHonamiStoryEvacuateConfirmBox()
	{
		return this.Type<IHonamiStoryEvacuateConfirmBox>().Value;
	}

	public static Offset<IInteractOptionConfirmBox> CreateIInteractOptionConfirmBox(FlatBufferBuilder builder, TInteractOptionConfirmBoxOption Type_type = TInteractOptionConfirmBoxOption.NONE, int TypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddType(builder, TypeOffset);
		AddTypeType(builder, Type_type);
		return EndIInteractOptionConfirmBox(builder);
	}

	public static void StartIInteractOptionConfirmBox(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTypeType(FlatBufferBuilder builder, TInteractOptionConfirmBoxOption typeType)
	{
		builder.AddByte(0, (byte)typeType, (byte)0);
	}

	public static void AddType(FlatBufferBuilder builder, int typeOffset)
	{
		builder.AddOffset(1, typeOffset, 0);
	}

	public static Offset<IInteractOptionConfirmBox> EndIInteractOptionConfirmBox(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractOptionConfirmBox>(builder.EndTable());
	}

	public IInteractOptionConfirmBoxT UnPack()
	{
		IInteractOptionConfirmBoxT interactOptionConfirmBoxT = new IInteractOptionConfirmBoxT();
		UnPackTo(interactOptionConfirmBoxT);
		return interactOptionConfirmBoxT;
	}

	public void UnPackTo(IInteractOptionConfirmBoxT _o)
	{
		_o.Type = new TInteractOptionConfirmBoxOptionUnion();
		_o.Type.Type = TypeType;
		switch (TypeType)
		{
		case TInteractOptionConfirmBoxOption.ICommonConfirmBox:
			_o.Type.Value = (this.Type<ICommonConfirmBox>().HasValue ? this.Type<ICommonConfirmBox>().Value.UnPack() : null);
			break;
		case TInteractOptionConfirmBoxOption.IHonamiStoryCorruptedChestConfirmBox:
			_o.Type.Value = (this.Type<IHonamiStoryCorruptedChestConfirmBox>().HasValue ? this.Type<IHonamiStoryCorruptedChestConfirmBox>().Value.UnPack() : null);
			break;
		case TInteractOptionConfirmBoxOption.IHonamiStoryEvacuateConfirmBox:
			_o.Type.Value = (this.Type<IHonamiStoryEvacuateConfirmBox>().HasValue ? this.Type<IHonamiStoryEvacuateConfirmBox>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IInteractOptionConfirmBox> Pack(FlatBufferBuilder builder, IInteractOptionConfirmBoxT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TInteractOptionConfirmBoxOption type_type = ((_o.Type != null) ? _o.Type.Type : TInteractOptionConfirmBoxOption.NONE);
		int typeOffset = ((_o.Type != null) ? TInteractOptionConfirmBoxOptionUnion.Pack(builder, _o.Type) : 0);
		return CreateIInteractOptionConfirmBox(builder, type_type, typeOffset);
	}
}
