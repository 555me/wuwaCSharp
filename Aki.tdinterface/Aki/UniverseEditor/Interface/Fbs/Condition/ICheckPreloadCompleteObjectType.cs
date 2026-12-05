using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckPreloadCompleteObjectType : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckPreloadCompleteObjectType GetRootAsICheckPreloadCompleteObjectType(ByteBuffer _bb)
	{
		return GetRootAsICheckPreloadCompleteObjectType(_bb, default);
	}

	public static ICheckPreloadCompleteObjectType GetRootAsICheckPreloadCompleteObjectType(ByteBuffer _bb, ICheckPreloadCompleteObjectType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckPreloadCompleteObjectType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckPreloadCompleteObjectType> CreateICheckPreloadCompleteObjectType(FlatBufferBuilder builder, ECheckPreloadCompleteObjectType Type = ECheckPreloadCompleteObjectType.PreloadLinkResource)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndICheckPreloadCompleteObjectType(builder);
	}

	public static void StartICheckPreloadCompleteObjectType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckPreloadCompleteObjectType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ICheckPreloadCompleteObjectType> EndICheckPreloadCompleteObjectType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckPreloadCompleteObjectType>(builder.EndTable());
	}

	public ICheckPreloadCompleteObjectTypeT UnPack()
	{
		ICheckPreloadCompleteObjectTypeT checkPreloadCompleteObjectTypeT = new ICheckPreloadCompleteObjectTypeT();
		UnPackTo(checkPreloadCompleteObjectTypeT);
		return checkPreloadCompleteObjectTypeT;
	}

	public void UnPackTo(ICheckPreloadCompleteObjectTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ICheckPreloadCompleteObjectType> Pack(FlatBufferBuilder builder, ICheckPreloadCompleteObjectTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICheckPreloadCompleteObjectType(builder, _o.Type);
	}
}
