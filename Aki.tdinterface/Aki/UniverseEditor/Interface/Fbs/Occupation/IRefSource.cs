using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public struct IRefSource : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERefSourceType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERefSourceType.AwakeEntity;
			}
			return (ERefSourceType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRefSource GetRootAsIRefSource(ByteBuffer _bb)
	{
		return GetRootAsIRefSource(_bb, default);
	}

	public static IRefSource GetRootAsIRefSource(ByteBuffer _bb, IRefSource obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRefSource __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRefSource> CreateIRefSource(FlatBufferBuilder builder, ERefSourceType Type = ERefSourceType.AwakeEntity)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRefSource(builder);
	}

	public static void StartIRefSource(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERefSourceType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRefSource> EndIRefSource(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRefSource>(builder.EndTable());
	}

	public IRefSourceT UnPack()
	{
		IRefSourceT refSourceT = new IRefSourceT();
		UnPackTo(refSourceT);
		return refSourceT;
	}

	public void UnPackTo(IRefSourceT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRefSource> Pack(FlatBufferBuilder builder, IRefSourceT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRefSource(builder, _o.Type);
	}
}
