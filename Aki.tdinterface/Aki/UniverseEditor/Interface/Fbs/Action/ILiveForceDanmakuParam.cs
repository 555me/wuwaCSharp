using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ILiveForceDanmakuParam : IFlatbufferObject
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

	public ELiveForceDanmakuState State
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ELiveForceDanmakuState.Force;
			}
			return (ELiveForceDanmakuState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ILiveForceDanmakuParam GetRootAsILiveForceDanmakuParam(ByteBuffer _bb)
	{
		return GetRootAsILiveForceDanmakuParam(_bb, default);
	}

	public static ILiveForceDanmakuParam GetRootAsILiveForceDanmakuParam(ByteBuffer _bb, ILiveForceDanmakuParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILiveForceDanmakuParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ILiveForceDanmakuParam> CreateILiveForceDanmakuParam(FlatBufferBuilder builder, ELiveParamType Type = ELiveParamType.Heat, ELiveForceDanmakuState State = ELiveForceDanmakuState.Force)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddState(builder, State);
		AddType(builder, Type);
		return EndILiveForceDanmakuParam(builder);
	}

	public static void StartILiveForceDanmakuParam(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELiveParamType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddState(FlatBufferBuilder builder, ELiveForceDanmakuState state)
	{
		builder.AddByte(1, (byte)state, (byte)0);
	}

	public static Offset<ILiveForceDanmakuParam> EndILiveForceDanmakuParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ILiveForceDanmakuParam>(builder.EndTable());
	}

	public ILiveForceDanmakuParamT UnPack()
	{
		ILiveForceDanmakuParamT liveForceDanmakuParamT = new ILiveForceDanmakuParamT();
		UnPackTo(liveForceDanmakuParamT);
		return liveForceDanmakuParamT;
	}

	public void UnPackTo(ILiveForceDanmakuParamT _o)
	{
		_o.Type = Type;
		_o.State = State;
	}

	public static Offset<ILiveForceDanmakuParam> Pack(FlatBufferBuilder builder, ILiveForceDanmakuParamT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateILiveForceDanmakuParam(builder, _o.Type, _o.State);
	}
}
