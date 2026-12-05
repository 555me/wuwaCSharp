using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitLogicChangeCountDownState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EHitLogicType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EHitLogicType.ChangeNextState;
			}
			return (EHitLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IHitLogicChangeCountDownState GetRootAsIHitLogicChangeCountDownState(ByteBuffer _bb)
	{
		return GetRootAsIHitLogicChangeCountDownState(_bb, default);
	}

	public static IHitLogicChangeCountDownState GetRootAsIHitLogicChangeCountDownState(ByteBuffer _bb, IHitLogicChangeCountDownState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitLogicChangeCountDownState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHitLogicChangeCountDownState> CreateIHitLogicChangeCountDownState(FlatBufferBuilder builder, EHitLogicType Type = EHitLogicType.ChangeNextState)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHitLogicChangeCountDownState(builder);
	}

	public static void StartIHitLogicChangeCountDownState(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHitLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHitLogicChangeCountDownState> EndIHitLogicChangeCountDownState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitLogicChangeCountDownState>(builder.EndTable());
	}

	public IHitLogicChangeCountDownStateT UnPack()
	{
		IHitLogicChangeCountDownStateT hitLogicChangeCountDownStateT = new IHitLogicChangeCountDownStateT();
		UnPackTo(hitLogicChangeCountDownStateT);
		return hitLogicChangeCountDownStateT;
	}

	public void UnPackTo(IHitLogicChangeCountDownStateT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHitLogicChangeCountDownState> Pack(FlatBufferBuilder builder, IHitLogicChangeCountDownStateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHitLogicChangeCountDownState(builder, _o.Type);
	}
}
