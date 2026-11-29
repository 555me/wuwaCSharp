using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPreloadComplete : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ICheckPreloadCompleteLinkResource? PreloadObjectType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICheckPreloadCompleteLinkResource).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckPreloadComplete GetRootAsICheckPreloadComplete(ByteBuffer _bb)
	{
		return GetRootAsICheckPreloadComplete(_bb, default);
	}

	public static ICheckPreloadComplete GetRootAsICheckPreloadComplete(ByteBuffer _bb, ICheckPreloadComplete obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPreloadComplete __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPreloadComplete> CreateICheckPreloadComplete(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, Offset<ICheckPreloadCompleteLinkResource> PreloadObjectTypeOffset = default(Offset<ICheckPreloadCompleteLinkResource>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPreloadObjectType(builder, PreloadObjectTypeOffset);
		AddType(builder, Type);
		return EndICheckPreloadComplete(builder);
	}

	public static void StartICheckPreloadComplete(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPreloadObjectType(FlatBufferBuilder builder, Offset<ICheckPreloadCompleteLinkResource> preloadObjectTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, preloadObjectTypeOffset.Value, 0);
	}

	public static Offset<ICheckPreloadComplete> EndICheckPreloadComplete(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPreloadComplete>(builder.EndTable());
	}

	public ICheckPreloadCompleteT UnPack()
	{
		ICheckPreloadCompleteT checkPreloadCompleteT = new ICheckPreloadCompleteT();
		UnPackTo(checkPreloadCompleteT);
		return checkPreloadCompleteT;
	}

	public void UnPackTo(ICheckPreloadCompleteT _o)
	{
		_o.Type = Type;
		_o.PreloadObjectType = (PreloadObjectType.HasValue ? PreloadObjectType.Value.UnPack() : null);
	}

	public static Offset<ICheckPreloadComplete> Pack(FlatBufferBuilder builder, ICheckPreloadCompleteT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ICheckPreloadCompleteLinkResource> preloadObjectTypeOffset = ((_o.PreloadObjectType == null) ? default(Offset<ICheckPreloadCompleteLinkResource>) : ICheckPreloadCompleteLinkResource.Pack(builder, _o.PreloadObjectType));
		return CreateICheckPreloadComplete(builder, _o.Type, preloadObjectTypeOffset);
	}
}
