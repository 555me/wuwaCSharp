using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IGiantTriggerRoleState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGiantTriggerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGiantTriggerType.RoleState;
			}
			return (EGiantTriggerType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EGiantRoleState RoleState
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EGiantRoleState.Death;
			}
			return (EGiantRoleState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IGiantTriggerRoleState GetRootAsIGiantTriggerRoleState(ByteBuffer _bb)
	{
		return GetRootAsIGiantTriggerRoleState(_bb, default);
	}

	public static IGiantTriggerRoleState GetRootAsIGiantTriggerRoleState(ByteBuffer _bb, IGiantTriggerRoleState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGiantTriggerRoleState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGiantTriggerRoleState> CreateIGiantTriggerRoleState(FlatBufferBuilder builder, EGiantTriggerType Type = EGiantTriggerType.RoleState, EGiantRoleState RoleState = EGiantRoleState.Death)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRoleState(builder, RoleState);
		AddType(builder, Type);
		return EndIGiantTriggerRoleState(builder);
	}

	public static void StartIGiantTriggerRoleState(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EGiantTriggerType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRoleState(FlatBufferBuilder builder, EGiantRoleState roleState)
	{
		builder.AddByte(1, (byte)roleState, (byte)0);
	}

	public static Offset<IGiantTriggerRoleState> EndIGiantTriggerRoleState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGiantTriggerRoleState>(builder.EndTable());
	}

	public IGiantTriggerRoleStateT UnPack()
	{
		IGiantTriggerRoleStateT giantTriggerRoleStateT = new IGiantTriggerRoleStateT();
		UnPackTo(giantTriggerRoleStateT);
		return giantTriggerRoleStateT;
	}

	public void UnPackTo(IGiantTriggerRoleStateT _o)
	{
		_o.Type = Type;
		_o.RoleState = RoleState;
	}

	public static Offset<IGiantTriggerRoleState> Pack(FlatBufferBuilder builder, IGiantTriggerRoleStateT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGiantTriggerRoleState(builder, _o.Type, _o.RoleState);
	}
}
