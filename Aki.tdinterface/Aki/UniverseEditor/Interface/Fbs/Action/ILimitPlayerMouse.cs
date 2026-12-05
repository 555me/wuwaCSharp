using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILimitPlayerMouse : IFlatbufferObject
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

	public static ILimitPlayerMouse GetRootAsILimitPlayerMouse(ByteBuffer _bb)
	{
		return GetRootAsILimitPlayerMouse(_bb, default);
	}

	public static ILimitPlayerMouse GetRootAsILimitPlayerMouse(ByteBuffer _bb, ILimitPlayerMouse obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILimitPlayerMouse __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILimitPlayerMouse> CreateILimitPlayerMouse(FlatBufferBuilder builder, ELimitPlayOperation Type = ELimitPlayOperation.AllowCamera)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndILimitPlayerMouse(builder);
	}

	public static void StartILimitPlayerMouse(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ELimitPlayOperation type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ILimitPlayerMouse> EndILimitPlayerMouse(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILimitPlayerMouse>(builder.EndTable());
	}

	public ILimitPlayerMouseT UnPack()
	{
		ILimitPlayerMouseT limitPlayerMouseT = new ILimitPlayerMouseT();
		UnPackTo(limitPlayerMouseT);
		return limitPlayerMouseT;
	}

	public void UnPackTo(ILimitPlayerMouseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ILimitPlayerMouse> Pack(FlatBufferBuilder builder, ILimitPlayerMouseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILimitPlayerMouse(builder, _o.Type);
	}
}
