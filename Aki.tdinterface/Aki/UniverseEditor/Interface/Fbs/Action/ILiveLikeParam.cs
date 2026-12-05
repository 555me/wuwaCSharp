using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveLikeParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELiveParamType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELiveParamType.Heat;
			}
			return (ELiveParamType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ELiveLikeState State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ELiveLikeState.Enable;
			}
			return (ELiveLikeState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiveLikeParam GetRootAsILiveLikeParam(ByteBuffer _bb)
	{
		return GetRootAsILiveLikeParam(_bb, default);
	}

	public static ILiveLikeParam GetRootAsILiveLikeParam(ByteBuffer _bb, ILiveLikeParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveLikeParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveLikeParam> CreateILiveLikeParam(FlatBufferBuilder builder, ELiveParamType Type = ELiveParamType.Heat, ELiveLikeState State = ELiveLikeState.Enable)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddState(builder, State);
		AddType(builder, Type);
		return EndILiveLikeParam(builder);
	}

	public static void StartILiveLikeParam(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveParamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddState(FlatBufferBuilder builder, ELiveLikeState state)
	{
		builder.AddByte(1, (byte)state, (byte)0);
	}

	public static Offset<ILiveLikeParam> EndILiveLikeParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveLikeParam>(builder.EndTable());
	}

	public ILiveLikeParamT UnPack()
	{
		ILiveLikeParamT liveLikeParamT = new ILiveLikeParamT();
		UnPackTo(liveLikeParamT);
		return liveLikeParamT;
	}

	public void UnPackTo(ILiveLikeParamT _o)
	{
		_o.Type = Type;
		_o.State = State;
	}

	public static Offset<ILiveLikeParam> Pack(FlatBufferBuilder builder, ILiveLikeParamT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveLikeParam(builder, _o.Type, _o.State);
	}
}
