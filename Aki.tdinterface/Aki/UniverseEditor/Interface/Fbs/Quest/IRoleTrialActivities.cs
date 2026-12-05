using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRoleTrialActivities : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowUiType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowUiType.All;
			}
			return (EShowUiType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRoleTrialActivities GetRootAsIRoleTrialActivities(ByteBuffer _bb)
	{
		return GetRootAsIRoleTrialActivities(_bb, default);
	}

	public static IRoleTrialActivities GetRootAsIRoleTrialActivities(ByteBuffer _bb, IRoleTrialActivities obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleTrialActivities __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleTrialActivities> CreateIRoleTrialActivities(FlatBufferBuilder builder, EShowUiType Type = EShowUiType.All)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoleTrialActivities(builder);
	}

	public static void StartIRoleTrialActivities(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EShowUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoleTrialActivities> EndIRoleTrialActivities(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleTrialActivities>(builder.EndTable());
	}

	public IRoleTrialActivitiesT UnPack()
	{
		IRoleTrialActivitiesT roleTrialActivitiesT = new IRoleTrialActivitiesT();
		UnPackTo(roleTrialActivitiesT);
		return roleTrialActivitiesT;
	}

	public void UnPackTo(IRoleTrialActivitiesT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoleTrialActivities> Pack(FlatBufferBuilder builder, IRoleTrialActivitiesT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoleTrialActivities(builder, _o.Type);
	}
}
