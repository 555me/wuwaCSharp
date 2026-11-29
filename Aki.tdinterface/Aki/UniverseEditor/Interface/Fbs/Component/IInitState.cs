using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInitState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInitStateType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInitStateType.Birth;
			}
			return (EInitStateType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IInitState GetRootAsIInitState(ByteBuffer _bb)
	{
		return GetRootAsIInitState(_bb, default);
	}

	public static IInitState GetRootAsIInitState(ByteBuffer _bb, IInitState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInitState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInitState> CreateIInitState(FlatBufferBuilder builder, EInitStateType Type = EInitStateType.Birth)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIInitState(builder);
	}

	public static void StartIInitState(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EInitStateType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IInitState> EndIInitState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInitState>(builder.EndTable());
	}

	public IInitStateT UnPack()
	{
		IInitStateT initStateT = new IInitStateT();
		UnPackTo(initStateT);
		return initStateT;
	}

	public void UnPackTo(IInitStateT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IInitState> Pack(FlatBufferBuilder builder, IInitStateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIInitState(builder, _o.Type);
	}
}
