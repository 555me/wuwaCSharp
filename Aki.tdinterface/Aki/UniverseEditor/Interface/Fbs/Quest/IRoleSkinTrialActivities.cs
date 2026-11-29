using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IRoleSkinTrialActivities : IFlatbufferObject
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

	public static IRoleSkinTrialActivities GetRootAsIRoleSkinTrialActivities(ByteBuffer _bb)
	{
		return GetRootAsIRoleSkinTrialActivities(_bb, default);
	}

	public static IRoleSkinTrialActivities GetRootAsIRoleSkinTrialActivities(ByteBuffer _bb, IRoleSkinTrialActivities obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRoleSkinTrialActivities __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRoleSkinTrialActivities> CreateIRoleSkinTrialActivities(FlatBufferBuilder builder, EShowUiType Type = EShowUiType.All)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRoleSkinTrialActivities(builder);
	}

	public static void StartIRoleSkinTrialActivities(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EShowUiType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRoleSkinTrialActivities> EndIRoleSkinTrialActivities(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRoleSkinTrialActivities>(builder.EndTable());
	}

	public IRoleSkinTrialActivitiesT UnPack()
	{
		IRoleSkinTrialActivitiesT roleSkinTrialActivitiesT = new IRoleSkinTrialActivitiesT();
		UnPackTo(roleSkinTrialActivitiesT);
		return roleSkinTrialActivitiesT;
	}

	public void UnPackTo(IRoleSkinTrialActivitiesT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRoleSkinTrialActivities> Pack(FlatBufferBuilder builder, IRoleSkinTrialActivitiesT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRoleSkinTrialActivities(builder, _o.Type);
	}
}
