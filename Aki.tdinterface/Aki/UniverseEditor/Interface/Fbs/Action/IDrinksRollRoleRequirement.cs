using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDrinksRollRoleRequirement : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RoleId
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

	public int RequirementId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDrinksRollRoleRequirement GetRootAsIDrinksRollRoleRequirement(ByteBuffer _bb)
	{
		return GetRootAsIDrinksRollRoleRequirement(_bb, default);
	}

	public static IDrinksRollRoleRequirement GetRootAsIDrinksRollRoleRequirement(ByteBuffer _bb, IDrinksRollRoleRequirement obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDrinksRollRoleRequirement __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDrinksRollRoleRequirement> CreateIDrinksRollRoleRequirement(FlatBufferBuilder builder, int RoleId = 0, int RequirementId = 0, byte NullMask = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddRequirementId(builder, RequirementId);
		AddRoleId(builder, RoleId);
		AddNullMask(builder, NullMask);
		return EndIDrinksRollRoleRequirement(builder);
	}

	public static void StartIDrinksRollRoleRequirement(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddRoleId(FlatBufferBuilder builder, int roleId)
	{
		builder.AddInt(0, roleId, 0);
	}

	public static void AddRequirementId(FlatBufferBuilder builder, int requirementId)
	{
		builder.AddInt(1, requirementId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(2, nullMask, (byte)0);
	}

	public static Offset<IDrinksRollRoleRequirement> EndIDrinksRollRoleRequirement(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDrinksRollRoleRequirement>(builder.EndTable());
	}

	public IDrinksRollRoleRequirementT UnPack()
	{
		IDrinksRollRoleRequirementT drinksRollRoleRequirementT = new IDrinksRollRoleRequirementT();
		UnPackTo(drinksRollRoleRequirementT);
		return drinksRollRoleRequirementT;
	}

	public void UnPackTo(IDrinksRollRoleRequirementT _o)
	{
		_o.RoleId = RoleId;
		_o.RequirementId = RequirementId;
		_o.NullMask = NullMask;
	}

	public static Offset<IDrinksRollRoleRequirement> Pack(FlatBufferBuilder builder, IDrinksRollRoleRequirementT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDrinksRollRoleRequirement(builder, _o.RoleId, _o.RequirementId, _o.NullMask);
	}
}
