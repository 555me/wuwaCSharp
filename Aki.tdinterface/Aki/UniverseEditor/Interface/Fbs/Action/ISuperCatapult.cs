using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISuperCatapult : IFlatbufferObject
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

	public ICatapultParam? Param
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ICatapultParam).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISuperCatapult GetRootAsISuperCatapult(ByteBuffer _bb)
	{
		return GetRootAsISuperCatapult(_bb, default);
	}

	public static ISuperCatapult GetRootAsISuperCatapult(ByteBuffer _bb, ISuperCatapult obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISuperCatapult __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISuperCatapult> CreateISuperCatapult(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, Offset<ICatapultParam> ParamOffset = default(Offset<ICatapultParam>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddParam(builder, ParamOffset);
		AddType(builder, Type);
		return EndISuperCatapult(builder);
	}

	public static void StartISuperCatapult(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddParam(FlatBufferBuilder builder, Offset<ICatapultParam> paramOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, paramOffset.Value, 0);
	}

	public static Offset<ISuperCatapult> EndISuperCatapult(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISuperCatapult>(builder.EndTable());
	}

	public ISuperCatapultT UnPack()
	{
		ISuperCatapultT superCatapultT = new ISuperCatapultT();
		UnPackTo(superCatapultT);
		return superCatapultT;
	}

	public void UnPackTo(ISuperCatapultT _o)
	{
		_o.Type = Type;
		_o.Param = (Param.HasValue ? Param.Value.UnPack() : null);
	}

	public static Offset<ISuperCatapult> Pack(FlatBufferBuilder builder, ISuperCatapultT _o)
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
		Offset<ICatapultParam> paramOffset = ((_o.Param == null) ? default(Offset<ICatapultParam>) : ICatapultParam.Pack(builder, _o.Param));
		return CreateISuperCatapult(builder, _o.Type, paramOffset);
	}
}
