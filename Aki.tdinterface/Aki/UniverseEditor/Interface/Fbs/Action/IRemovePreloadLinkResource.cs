using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRemovePreloadLinkResource : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERemovePreloadResourceObjectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
			}
			return (ERemovePreloadResourceObjectType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LinkResourceId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRemovePreloadLinkResource GetRootAsIRemovePreloadLinkResource(ByteBuffer _bb)
	{
		return GetRootAsIRemovePreloadLinkResource(_bb, default);
	}

	public static IRemovePreloadLinkResource GetRootAsIRemovePreloadLinkResource(ByteBuffer _bb, IRemovePreloadLinkResource obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRemovePreloadLinkResource __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRemovePreloadLinkResource> CreateIRemovePreloadLinkResource(FlatBufferBuilder builder, ERemovePreloadResourceObjectType Type = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter, int LinkResourceId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLinkResourceId(builder, LinkResourceId);
		AddType(builder, Type);
		return EndIRemovePreloadLinkResource(builder);
	}

	public static void StartIRemovePreloadLinkResource(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ERemovePreloadResourceObjectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLinkResourceId(FlatBufferBuilder builder, int linkResourceId)
	{
		builder.AddInt(1, linkResourceId, 0);
	}

	public static Offset<IRemovePreloadLinkResource> EndIRemovePreloadLinkResource(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRemovePreloadLinkResource>(builder.EndTable());
	}

	public IRemovePreloadLinkResourceT UnPack()
	{
		IRemovePreloadLinkResourceT removePreloadLinkResourceT = new IRemovePreloadLinkResourceT();
		UnPackTo(removePreloadLinkResourceT);
		return removePreloadLinkResourceT;
	}

	public void UnPackTo(IRemovePreloadLinkResourceT _o)
	{
		_o.Type = Type;
		_o.LinkResourceId = LinkResourceId;
	}

	public static Offset<IRemovePreloadLinkResource> Pack(FlatBufferBuilder builder, IRemovePreloadLinkResourceT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRemovePreloadLinkResource(builder, _o.Type, _o.LinkResourceId);
	}
}
