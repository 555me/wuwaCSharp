using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IHitLogicChangeLockState : IFlatbufferObject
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

	public static IHitLogicChangeLockState GetRootAsIHitLogicChangeLockState(ByteBuffer _bb)
	{
		return GetRootAsIHitLogicChangeLockState(_bb, default);
	}

	public static IHitLogicChangeLockState GetRootAsIHitLogicChangeLockState(ByteBuffer _bb, IHitLogicChangeLockState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IHitLogicChangeLockState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IHitLogicChangeLockState> CreateIHitLogicChangeLockState(FlatBufferBuilder builder, EHitLogicType Type = EHitLogicType.ChangeNextState)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIHitLogicChangeLockState(builder);
	}

	public static void StartIHitLogicChangeLockState(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EHitLogicType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IHitLogicChangeLockState> EndIHitLogicChangeLockState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IHitLogicChangeLockState>(builder.EndTable());
	}

	public IHitLogicChangeLockStateT UnPack()
	{
		IHitLogicChangeLockStateT hitLogicChangeLockStateT = new IHitLogicChangeLockStateT();
		UnPackTo(hitLogicChangeLockStateT);
		return hitLogicChangeLockStateT;
	}

	public void UnPackTo(IHitLogicChangeLockStateT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IHitLogicChangeLockState> Pack(FlatBufferBuilder builder, IHitLogicChangeLockStateT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIHitLogicChangeLockState(builder, _o.Type);
	}
}
