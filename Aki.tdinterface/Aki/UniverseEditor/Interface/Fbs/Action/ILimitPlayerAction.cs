using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILimitPlayerAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELimitPlayOperation Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELimitPlayOperation.AllowCamera;
			}
			return (ELimitPlayOperation)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILimitPlayerAction GetRootAsILimitPlayerAction(ByteBuffer _bb)
	{
		return GetRootAsILimitPlayerAction(_bb, default);
	}

	public static ILimitPlayerAction GetRootAsILimitPlayerAction(ByteBuffer _bb, ILimitPlayerAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILimitPlayerAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILimitPlayerAction> CreateILimitPlayerAction(FlatBufferBuilder builder, ELimitPlayOperation Type = ELimitPlayOperation.AllowCamera)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILimitPlayerAction(builder);
	}

	public static void StartILimitPlayerAction(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELimitPlayOperation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILimitPlayerAction> EndILimitPlayerAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILimitPlayerAction>(builder.EndTable());
	}

	public ILimitPlayerActionT UnPack()
	{
		ILimitPlayerActionT limitPlayerActionT = new ILimitPlayerActionT();
		UnPackTo(limitPlayerActionT);
		return limitPlayerActionT;
	}

	public void UnPackTo(ILimitPlayerActionT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILimitPlayerAction> Pack(FlatBufferBuilder builder, ILimitPlayerActionT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILimitPlayerAction(builder, _o.Type);
	}
}
