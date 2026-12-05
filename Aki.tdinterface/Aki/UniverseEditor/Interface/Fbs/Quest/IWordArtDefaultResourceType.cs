using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IWordArtDefaultResourceType : IFlatbufferObject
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

	public float Scale
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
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

	public static IWordArtDefaultResourceType GetRootAsIWordArtDefaultResourceType(ByteBuffer _bb)
	{
		return GetRootAsIWordArtDefaultResourceType(_bb, default);
	}

	public static IWordArtDefaultResourceType GetRootAsIWordArtDefaultResourceType(ByteBuffer _bb, IWordArtDefaultResourceType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IWordArtDefaultResourceType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IWordArtDefaultResourceType> CreateIWordArtDefaultResourceType(FlatBufferBuilder builder, EWordArtResourceType Type = EWordArtResourceType.Default, float Scale = 0f, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddScale(builder, Scale);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIWordArtDefaultResourceType(builder);
	}

	public static void StartIWordArtDefaultResourceType(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EWordArtResourceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddScale(FlatBufferBuilder builder, float scale)
	{
		builder.AddFloat(1, scale, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IWordArtDefaultResourceType> EndIWordArtDefaultResourceType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IWordArtDefaultResourceType>(builder.EndTable());
	}

	public IWordArtDefaultResourceTypeT UnPack()
	{
		IWordArtDefaultResourceTypeT wordArtDefaultResourceTypeT = new IWordArtDefaultResourceTypeT();
		UnPackTo(wordArtDefaultResourceTypeT);
		return wordArtDefaultResourceTypeT;
	}

	public void UnPackTo(IWordArtDefaultResourceTypeT _o)
	{
		_o.Type = Type;
		_o.Scale = Scale;
		_o.NullMask = NullMask;
	}

	public static Offset<IWordArtDefaultResourceType> Pack(FlatBufferBuilder builder, IWordArtDefaultResourceTypeT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIWordArtDefaultResourceType(builder, _o.Type, _o.Scale, _o.NullMask);
	}
}
