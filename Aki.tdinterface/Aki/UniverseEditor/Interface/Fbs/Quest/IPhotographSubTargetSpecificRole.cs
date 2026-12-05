using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPhotographSubTargetSpecificRole : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhotographSubTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhotographSubTargetType.SpecificRole;
			}
			return (EPhotographSubTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int RoleId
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

	public EOnCameraCheckType OnCameraCheckType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EOnCameraCheckType.All;
			}
			return (EOnCameraCheckType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IPhotographSubTargetSpecificRole GetRootAsIPhotographSubTargetSpecificRole(ByteBuffer _bb)
	{
		return GetRootAsIPhotographSubTargetSpecificRole(_bb, default);
	}

	public static IPhotographSubTargetSpecificRole GetRootAsIPhotographSubTargetSpecificRole(ByteBuffer _bb, IPhotographSubTargetSpecificRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographSubTargetSpecificRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographSubTargetSpecificRole> CreateIPhotographSubTargetSpecificRole(FlatBufferBuilder builder, EPhotographSubTargetType Type = EPhotographSubTargetType.SpecificRole, int RoleId = 0, EOnCameraCheckType OnCameraCheckType = EOnCameraCheckType.All, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCondition(builder, ConditionOffset);
		AddRoleId(builder, RoleId);
		AddNullMask(builder, NullMask);
		AddOnCameraCheckType(builder, OnCameraCheckType);
		AddType(builder, Type);
		return EndIPhotographSubTargetSpecificRole(builder);
	}

	public static void StartIPhotographSubTargetSpecificRole(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotographSubTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRoleId(FlatBufferBuilder builder, int roleId)
	{
		builder.AddInt(1, roleId, 0);
	}

	public static void AddOnCameraCheckType(FlatBufferBuilder builder, EOnCameraCheckType onCameraCheckType)
	{
		builder.AddByte(2, (byte)onCameraCheckType, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, conditionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPhotographSubTargetSpecificRole> EndIPhotographSubTargetSpecificRole(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographSubTargetSpecificRole>(builder.EndTable());
	}

	public IPhotographSubTargetSpecificRoleT UnPack()
	{
		IPhotographSubTargetSpecificRoleT photographSubTargetSpecificRoleT = new IPhotographSubTargetSpecificRoleT();
		UnPackTo(photographSubTargetSpecificRoleT);
		return photographSubTargetSpecificRoleT;
	}

	public void UnPackTo(IPhotographSubTargetSpecificRoleT _o)
	{
		_o.Type = Type;
		_o.RoleId = RoleId;
		_o.OnCameraCheckType = OnCameraCheckType;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IPhotographSubTargetSpecificRole> Pack(FlatBufferBuilder builder, IPhotographSubTargetSpecificRoleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		return CreateIPhotographSubTargetSpecificRole(builder, _o.Type, _o.RoleId, _o.OnCameraCheckType, conditionOffset, _o.NullMask);
	}
}
