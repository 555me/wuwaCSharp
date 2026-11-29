using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemovePreloadResourceAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TRemovePreloadResourceConfig RemovePreloadResourceObjectTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TRemovePreloadResourceConfig.NONE;
			}
			return (TRemovePreloadResourceConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRemovePreloadResourceAction GetRootAsIRemovePreloadResourceAction(ByteBuffer _bb)
	{
		return GetRootAsIRemovePreloadResourceAction(_bb, default);
	}

	public static IRemovePreloadResourceAction GetRootAsIRemovePreloadResourceAction(ByteBuffer _bb, IRemovePreloadResourceAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemovePreloadResourceAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? RemovePreloadResourceObjectType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IRemovePreloadFlows RemovePreloadResourceObjectTypeAsIRemovePreloadFlows()
	{
		return this.RemovePreloadResourceObjectType<IRemovePreloadFlows>().Value;
	}

	public IRemovePreloadLinkResource RemovePreloadResourceObjectTypeAsIRemovePreloadLinkResource()
	{
		return this.RemovePreloadResourceObjectType<IRemovePreloadLinkResource>().Value;
	}

	public IRemovePreloadResourcePhantomCharacter RemovePreloadResourceObjectTypeAsIRemovePreloadResourcePhantomCharacter()
	{
		return this.RemovePreloadResourceObjectType<IRemovePreloadResourcePhantomCharacter>().Value;
	}

	public IRemovePreloadResourceTrialCharacter RemovePreloadResourceObjectTypeAsIRemovePreloadResourceTrialCharacter()
	{
		return this.RemovePreloadResourceObjectType<IRemovePreloadResourceTrialCharacter>().Value;
	}

	public static Offset<IRemovePreloadResourceAction> CreateIRemovePreloadResourceAction(FlatBufferBuilder builder, TRemovePreloadResourceConfig RemovePreloadResourceObjectType_type = TRemovePreloadResourceConfig.NONE, int RemovePreloadResourceObjectTypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRemovePreloadResourceObjectType(builder, RemovePreloadResourceObjectTypeOffset);
		AddRemovePreloadResourceObjectTypeType(builder, RemovePreloadResourceObjectType_type);
		return EndIRemovePreloadResourceAction(builder);
	}

	public static void StartIRemovePreloadResourceAction(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRemovePreloadResourceObjectTypeType(FlatBufferBuilder builder, TRemovePreloadResourceConfig removePreloadResourceObjectTypeType)
	{
		builder.AddByte(0, (byte)removePreloadResourceObjectTypeType, (byte)0);
	}

	public static void AddRemovePreloadResourceObjectType(FlatBufferBuilder builder, int removePreloadResourceObjectTypeOffset)
	{
		builder.AddOffset(1, removePreloadResourceObjectTypeOffset, 0);
	}

	public static Offset<IRemovePreloadResourceAction> EndIRemovePreloadResourceAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemovePreloadResourceAction>(builder.EndTable());
	}

	public IRemovePreloadResourceActionT UnPack()
	{
		IRemovePreloadResourceActionT removePreloadResourceActionT = new IRemovePreloadResourceActionT();
		UnPackTo(removePreloadResourceActionT);
		return removePreloadResourceActionT;
	}

	public void UnPackTo(IRemovePreloadResourceActionT _o)
	{
		_o.RemovePreloadResourceObjectType = new TRemovePreloadResourceConfigUnion();
		_o.RemovePreloadResourceObjectType.Type = RemovePreloadResourceObjectTypeType;
		switch (RemovePreloadResourceObjectTypeType)
		{
		case TRemovePreloadResourceConfig.IRemovePreloadFlows:
			_o.RemovePreloadResourceObjectType.Value = (this.RemovePreloadResourceObjectType<IRemovePreloadFlows>().HasValue ? this.RemovePreloadResourceObjectType<IRemovePreloadFlows>().Value.UnPack() : null);
			break;
		case TRemovePreloadResourceConfig.IRemovePreloadLinkResource:
			_o.RemovePreloadResourceObjectType.Value = (this.RemovePreloadResourceObjectType<IRemovePreloadLinkResource>().HasValue ? this.RemovePreloadResourceObjectType<IRemovePreloadLinkResource>().Value.UnPack() : null);
			break;
		case TRemovePreloadResourceConfig.IRemovePreloadResourcePhantomCharacter:
			_o.RemovePreloadResourceObjectType.Value = (this.RemovePreloadResourceObjectType<IRemovePreloadResourcePhantomCharacter>().HasValue ? this.RemovePreloadResourceObjectType<IRemovePreloadResourcePhantomCharacter>().Value.UnPack() : null);
			break;
		case TRemovePreloadResourceConfig.IRemovePreloadResourceTrialCharacter:
			_o.RemovePreloadResourceObjectType.Value = (this.RemovePreloadResourceObjectType<IRemovePreloadResourceTrialCharacter>().HasValue ? this.RemovePreloadResourceObjectType<IRemovePreloadResourceTrialCharacter>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IRemovePreloadResourceAction> Pack(FlatBufferBuilder builder, IRemovePreloadResourceActionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TRemovePreloadResourceConfig removePreloadResourceObjectType_type = ((_o.RemovePreloadResourceObjectType != null) ? _o.RemovePreloadResourceObjectType.Type : TRemovePreloadResourceConfig.NONE);
		int removePreloadResourceObjectTypeOffset = ((_o.RemovePreloadResourceObjectType != null) ? TRemovePreloadResourceConfigUnion.Pack(builder, _o.RemovePreloadResourceObjectType) : 0);
		return CreateIRemovePreloadResourceAction(builder, removePreloadResourceObjectType_type, removePreloadResourceObjectTypeOffset);
	}
}
