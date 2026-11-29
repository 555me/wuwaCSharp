using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeBehaviorState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int StateId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsInstant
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IChangeBehaviorState GetRootAsIChangeBehaviorState(ByteBuffer _bb)
	{
		return GetRootAsIChangeBehaviorState(_bb, default);
	}

	public static IChangeBehaviorState GetRootAsIChangeBehaviorState(ByteBuffer _bb, IChangeBehaviorState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeBehaviorState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IChangeBehaviorState> CreateIChangeBehaviorState(FlatBufferBuilder builder, int StateId = 0, bool IsInstant = false)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddStateId(builder, StateId);
		AddIsInstant(builder, IsInstant);
		return EndIChangeBehaviorState(builder);
	}

	public static void StartIChangeBehaviorState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddStateId(FlatBufferBuilder builder, int stateId)
	{
		builder.AddInt(0, stateId, 0);
	}

	public static void AddIsInstant(FlatBufferBuilder builder, bool isInstant)
	{
		builder.AddBool(1, isInstant, false);
	}

	public static Offset<IChangeBehaviorState> EndIChangeBehaviorState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeBehaviorState>(builder.EndTable());
	}

	public IChangeBehaviorStateT UnPack()
	{
		IChangeBehaviorStateT changeBehaviorStateT = new IChangeBehaviorStateT();
		UnPackTo(changeBehaviorStateT);
		return changeBehaviorStateT;
	}

	public void UnPackTo(IChangeBehaviorStateT _o)
	{
		_o.StateId = StateId;
		_o.IsInstant = IsInstant;
	}

	public static Offset<IChangeBehaviorState> Pack(FlatBufferBuilder builder, IChangeBehaviorStateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIChangeBehaviorState(builder, _o.StateId, _o.IsInstant);
	}
}
