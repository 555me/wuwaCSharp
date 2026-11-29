using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPhotographTargetPlayer : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPhotographTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPhotographTargetType.Player;
			}
			return (EPhotographTargetType)__p.bb.Get(num + __p.bb_pos);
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

	public IConditionGroup? CommonCondition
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

	public static IPhotographTargetPlayer GetRootAsIPhotographTargetPlayer(ByteBuffer _bb)
	{
		return GetRootAsIPhotographTargetPlayer(_bb, default);
	}

	public static IPhotographTargetPlayer GetRootAsIPhotographTargetPlayer(ByteBuffer _bb, IPhotographTargetPlayer obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographTargetPlayer __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPhotographTargetPlayer> CreateIPhotographTargetPlayer(FlatBufferBuilder builder, EPhotographTargetType Type = EPhotographTargetType.Player, int RoleId = 0, EOnCameraCheckType OnCameraCheckType = EOnCameraCheckType.All, Offset<IConditionGroup> CommonConditionOffset = default(Offset<IConditionGroup>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCommonCondition(builder, CommonConditionOffset);
		AddRoleId(builder, RoleId);
		AddNullMask(builder, NullMask);
		AddOnCameraCheckType(builder, OnCameraCheckType);
		AddType(builder, Type);
		return EndIPhotographTargetPlayer(builder);
	}

	public static void StartIPhotographTargetPlayer(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EPhotographTargetType type)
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

	public static void AddCommonCondition(FlatBufferBuilder builder, Offset<IConditionGroup> commonConditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, commonConditionOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IPhotographTargetPlayer> EndIPhotographTargetPlayer(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographTargetPlayer>(builder.EndTable());
	}

	public IPhotographTargetPlayerT UnPack()
	{
		IPhotographTargetPlayerT photographTargetPlayerT = new IPhotographTargetPlayerT();
		UnPackTo(photographTargetPlayerT);
		return photographTargetPlayerT;
	}

	public void UnPackTo(IPhotographTargetPlayerT _o)
	{
		_o.Type = Type;
		_o.RoleId = RoleId;
		_o.OnCameraCheckType = OnCameraCheckType;
		_o.CommonCondition = (CommonCondition.HasValue ? CommonCondition.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IPhotographTargetPlayer> Pack(FlatBufferBuilder builder, IPhotographTargetPlayerT _o)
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
		Offset<IConditionGroup> commonConditionOffset = ((_o.CommonCondition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.CommonCondition));
		return CreateIPhotographTargetPlayer(builder, _o.Type, _o.RoleId, _o.OnCameraCheckType, commonConditionOffset, _o.NullMask);
	}
}
