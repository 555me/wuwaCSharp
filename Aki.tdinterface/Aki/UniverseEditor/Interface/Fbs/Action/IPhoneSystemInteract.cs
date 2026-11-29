using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPhoneSystemInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TPhoneSystemInteract InteractTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TPhoneSystemInteract.NONE;
			}
			return (TPhoneSystemInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhoneSystemInteract GetRootAsIPhoneSystemInteract(ByteBuffer _bb)
	{
		return GetRootAsIPhoneSystemInteract(_bb, default);
	}

	public static IPhoneSystemInteract GetRootAsIPhoneSystemInteract(ByteBuffer _bb, IPhoneSystemInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhoneSystemInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InteractType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IDeletePhoneMessage InteractTypeAsIDeletePhoneMessage()
	{
		return this.InteractType<IDeletePhoneMessage>().Value;
	}

	public IFlowOpenPhoneMessage InteractTypeAsIFlowOpenPhoneMessage()
	{
		return this.InteractType<IFlowOpenPhoneMessage>().Value;
	}

	public IOpenPhoneMessageBoard InteractTypeAsIOpenPhoneMessageBoard()
	{
		return this.InteractType<IOpenPhoneMessageBoard>().Value;
	}

	public ISendPhoneMessage InteractTypeAsISendPhoneMessage()
	{
		return this.InteractType<ISendPhoneMessage>().Value;
	}

	public static Offset<IPhoneSystemInteract> CreateIPhoneSystemInteract(FlatBufferBuilder builder, TPhoneSystemInteract InteractType_type = TPhoneSystemInteract.NONE, int InteractTypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddInteractType(builder, InteractTypeOffset);
		AddInteractTypeType(builder, InteractType_type);
		return EndIPhoneSystemInteract(builder);
	}

	public static void StartIPhoneSystemInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddInteractTypeType(FlatBufferBuilder builder, TPhoneSystemInteract interactTypeType)
	{
		builder.AddByte(0, (byte)interactTypeType, (byte)0);
	}

	public static void AddInteractType(FlatBufferBuilder builder, int interactTypeOffset)
	{
		builder.AddOffset(1, interactTypeOffset, 0);
	}

	public static Offset<IPhoneSystemInteract> EndIPhoneSystemInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhoneSystemInteract>(builder.EndTable());
	}

	public IPhoneSystemInteractT UnPack()
	{
		IPhoneSystemInteractT phoneSystemInteractT = new IPhoneSystemInteractT();
		UnPackTo(phoneSystemInteractT);
		return phoneSystemInteractT;
	}

	public void UnPackTo(IPhoneSystemInteractT _o)
	{
		_o.InteractType = new TPhoneSystemInteractUnion();
		_o.InteractType.Type = InteractTypeType;
		switch (InteractTypeType)
		{
		case TPhoneSystemInteract.IDeletePhoneMessage:
			_o.InteractType.Value = (this.InteractType<IDeletePhoneMessage>().HasValue ? this.InteractType<IDeletePhoneMessage>().Value.UnPack() : null);
			break;
		case TPhoneSystemInteract.IFlowOpenPhoneMessage:
			_o.InteractType.Value = (this.InteractType<IFlowOpenPhoneMessage>().HasValue ? this.InteractType<IFlowOpenPhoneMessage>().Value.UnPack() : null);
			break;
		case TPhoneSystemInteract.IOpenPhoneMessageBoard:
			_o.InteractType.Value = (this.InteractType<IOpenPhoneMessageBoard>().HasValue ? this.InteractType<IOpenPhoneMessageBoard>().Value.UnPack() : null);
			break;
		case TPhoneSystemInteract.ISendPhoneMessage:
			_o.InteractType.Value = (this.InteractType<ISendPhoneMessage>().HasValue ? this.InteractType<ISendPhoneMessage>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IPhoneSystemInteract> Pack(FlatBufferBuilder builder, IPhoneSystemInteractT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TPhoneSystemInteract interactType_type = ((_o.InteractType != null) ? _o.InteractType.Type : TPhoneSystemInteract.NONE);
		int interactTypeOffset = ((_o.InteractType != null) ? TPhoneSystemInteractUnion.Pack(builder, _o.InteractType) : 0);
		return CreateIPhoneSystemInteract(builder, interactType_type, interactTypeOffset);
	}
}
