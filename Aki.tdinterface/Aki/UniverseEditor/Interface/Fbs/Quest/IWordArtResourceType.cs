using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IWordArtResourceType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EWordArtResourceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EWordArtResourceType.Default;
			}
			return (EWordArtResourceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IWordArtResourceType GetRootAsIWordArtResourceType(ByteBuffer _bb)
	{
		return GetRootAsIWordArtResourceType(_bb, default);
	}

	public static IWordArtResourceType GetRootAsIWordArtResourceType(ByteBuffer _bb, IWordArtResourceType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWordArtResourceType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWordArtResourceType> CreateIWordArtResourceType(FlatBufferBuilder builder, EWordArtResourceType Type = EWordArtResourceType.Default)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIWordArtResourceType(builder);
	}

	public static void StartIWordArtResourceType(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EWordArtResourceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IWordArtResourceType> EndIWordArtResourceType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWordArtResourceType>(builder.EndTable());
	}

	public IWordArtResourceTypeT UnPack()
	{
		IWordArtResourceTypeT wordArtResourceTypeT = new IWordArtResourceTypeT();
		UnPackTo(wordArtResourceTypeT);
		return wordArtResourceTypeT;
	}

	public void UnPackTo(IWordArtResourceTypeT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IWordArtResourceType> Pack(FlatBufferBuilder builder, IWordArtResourceTypeT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWordArtResourceType(builder, _o.Type);
	}
}
