using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISitDown : IFlatbufferObject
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

	public bool OnlyAllowForwardStandUp
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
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

	public static ISitDown GetRootAsISitDown(ByteBuffer _bb)
	{
		return GetRootAsISitDown(_bb, default);
	}

	public static ISitDown GetRootAsISitDown(ByteBuffer _bb, ISitDown obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISitDown __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISitDown> CreateISitDown(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, bool OnlyAllowForwardStandUp = false, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddNullMask(builder, NullMask);
		AddOnlyAllowForwardStandUp(builder, OnlyAllowForwardStandUp);
		AddType(builder, Type);
		return EndISitDown(builder);
	}

	public static void StartISitDown(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOnlyAllowForwardStandUp(FlatBufferBuilder builder, bool onlyAllowForwardStandUp)
	{
		builder.AddBool(1, onlyAllowForwardStandUp, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<ISitDown> EndISitDown(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISitDown>(builder.EndTable());
	}

	public ISitDownT UnPack()
	{
		ISitDownT sitDownT = new ISitDownT();
		UnPackTo(sitDownT);
		return sitDownT;
	}

	public void UnPackTo(ISitDownT _o)
	{
		_o.Type = Type;
		_o.OnlyAllowForwardStandUp = OnlyAllowForwardStandUp;
		_o.NullMask = NullMask;
	}

	public static Offset<ISitDown> Pack(FlatBufferBuilder builder, ISitDownT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISitDown(builder, _o.Type, _o.OnlyAllowForwardStandUp, _o.NullMask);
	}
}
