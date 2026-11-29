using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPhotographSubTargetAnyRole : IFlatbufferObject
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

	public EOnCameraCheckType OnCameraCheckType
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPhotographSubTargetAnyRole GetRootAsIPhotographSubTargetAnyRole(ByteBuffer _bb)
	{
		return GetRootAsIPhotographSubTargetAnyRole(_bb, default);
	}

	public static IPhotographSubTargetAnyRole GetRootAsIPhotographSubTargetAnyRole(ByteBuffer _bb, IPhotographSubTargetAnyRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographSubTargetAnyRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographSubTargetAnyRole> CreateIPhotographSubTargetAnyRole(FlatBufferBuilder builder, EPhotographSubTargetType Type = EPhotographSubTargetType.SpecificRole, EOnCameraCheckType OnCameraCheckType = EOnCameraCheckType.All, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCondition(builder, ConditionOffset);
		AddOnCameraCheckType(builder, OnCameraCheckType);
		AddType(builder, Type);
		return EndIPhotographSubTargetAnyRole(builder);
	}

	public static void StartIPhotographSubTargetAnyRole(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotographSubTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddOnCameraCheckType(FlatBufferBuilder builder, EOnCameraCheckType onCameraCheckType)
	{
		builder.AddByte(1, (byte)onCameraCheckType, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, conditionOffset.Value, 0);
	}

	public static Offset<IPhotographSubTargetAnyRole> EndIPhotographSubTargetAnyRole(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographSubTargetAnyRole>(builder.EndTable());
	}

	public IPhotographSubTargetAnyRoleT UnPack()
	{
		IPhotographSubTargetAnyRoleT photographSubTargetAnyRoleT = new IPhotographSubTargetAnyRoleT();
		UnPackTo(photographSubTargetAnyRoleT);
		return photographSubTargetAnyRoleT;
	}

	public void UnPackTo(IPhotographSubTargetAnyRoleT _o)
	{
		_o.Type = Type;
		_o.OnCameraCheckType = OnCameraCheckType;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
	}

	public static Offset<IPhotographSubTargetAnyRole> Pack(FlatBufferBuilder builder, IPhotographSubTargetAnyRoleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		return CreateIPhotographSubTargetAnyRole(builder, _o.Type, _o.OnCameraCheckType, conditionOffset);
	}
}
