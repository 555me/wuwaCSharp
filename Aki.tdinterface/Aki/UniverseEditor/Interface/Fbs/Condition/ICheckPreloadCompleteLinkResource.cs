using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPreloadCompleteLinkResource : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckPreloadCompleteObjectType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckPreloadCompleteObjectType.PreloadLinkResource;
			}
			return (ECheckPreloadCompleteObjectType)__p.bb.Get(num + __p.bb_pos);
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

	public static ICheckPreloadCompleteLinkResource GetRootAsICheckPreloadCompleteLinkResource(ByteBuffer _bb)
	{
		return GetRootAsICheckPreloadCompleteLinkResource(_bb, default);
	}

	public static ICheckPreloadCompleteLinkResource GetRootAsICheckPreloadCompleteLinkResource(ByteBuffer _bb, ICheckPreloadCompleteLinkResource obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPreloadCompleteLinkResource __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPreloadCompleteLinkResource> CreateICheckPreloadCompleteLinkResource(FlatBufferBuilder builder, ECheckPreloadCompleteObjectType Type = ECheckPreloadCompleteObjectType.PreloadLinkResource, int LinkResourceId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddLinkResourceId(builder, LinkResourceId);
		AddType(builder, Type);
		return EndICheckPreloadCompleteLinkResource(builder);
	}

	public static void StartICheckPreloadCompleteLinkResource(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckPreloadCompleteObjectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLinkResourceId(FlatBufferBuilder builder, int linkResourceId)
	{
		builder.AddInt(1, linkResourceId, 0);
	}

	public static Offset<ICheckPreloadCompleteLinkResource> EndICheckPreloadCompleteLinkResource(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPreloadCompleteLinkResource>(builder.EndTable());
	}

	public ICheckPreloadCompleteLinkResourceT UnPack()
	{
		ICheckPreloadCompleteLinkResourceT checkPreloadCompleteLinkResourceT = new ICheckPreloadCompleteLinkResourceT();
		UnPackTo(checkPreloadCompleteLinkResourceT);
		return checkPreloadCompleteLinkResourceT;
	}

	public void UnPackTo(ICheckPreloadCompleteLinkResourceT _o)
	{
		_o.Type = Type;
		_o.LinkResourceId = LinkResourceId;
	}

	public static Offset<ICheckPreloadCompleteLinkResource> Pack(FlatBufferBuilder builder, ICheckPreloadCompleteLinkResourceT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckPreloadCompleteLinkResource(builder, _o.Type, _o.LinkResourceId);
	}
}
