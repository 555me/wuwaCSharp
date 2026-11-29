using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPhoneBoardTypeBase : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhoneBoardType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhoneBoardType.MessageBoard;
			}
			return (EPhoneBoardType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhoneBoardTypeBase GetRootAsIPhoneBoardTypeBase(ByteBuffer _bb)
	{
		return GetRootAsIPhoneBoardTypeBase(_bb, default);
	}

	public static IPhoneBoardTypeBase GetRootAsIPhoneBoardTypeBase(ByteBuffer _bb, IPhoneBoardTypeBase obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhoneBoardTypeBase __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhoneBoardTypeBase> CreateIPhoneBoardTypeBase(FlatBufferBuilder builder, EPhoneBoardType Type = EPhoneBoardType.MessageBoard)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIPhoneBoardTypeBase(builder);
	}

	public static void StartIPhoneBoardTypeBase(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EPhoneBoardType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IPhoneBoardTypeBase> EndIPhoneBoardTypeBase(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhoneBoardTypeBase>(builder.EndTable());
	}

	public IPhoneBoardTypeBaseT UnPack()
	{
		IPhoneBoardTypeBaseT phoneBoardTypeBaseT = new IPhoneBoardTypeBaseT();
		UnPackTo(phoneBoardTypeBaseT);
		return phoneBoardTypeBaseT;
	}

	public void UnPackTo(IPhoneBoardTypeBaseT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IPhoneBoardTypeBase> Pack(FlatBufferBuilder builder, IPhoneBoardTypeBaseT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPhoneBoardTypeBase(builder, _o.Type);
	}
}
