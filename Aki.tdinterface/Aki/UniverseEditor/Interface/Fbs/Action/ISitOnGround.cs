using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISitOnGround : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISitOnGround GetRootAsISitOnGround(ByteBuffer _bb)
	{
		return GetRootAsISitOnGround(_bb, default);
	}

	public static ISitOnGround GetRootAsISitOnGround(ByteBuffer _bb, ISitOnGround obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISitOnGround __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISitOnGround> CreateISitOnGround(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISitOnGround(builder);
	}

	public static void StartISitOnGround(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISitOnGround> EndISitOnGround(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISitOnGround>(builder.EndTable());
	}

	public ISitOnGroundT UnPack()
	{
		ISitOnGroundT sitOnGroundT = new ISitOnGroundT();
		UnPackTo(sitOnGroundT);
		return sitOnGroundT;
	}

	public void UnPackTo(ISitOnGroundT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISitOnGround> Pack(FlatBufferBuilder builder, ISitOnGroundT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISitOnGround(builder, _o.Type);
	}
}
