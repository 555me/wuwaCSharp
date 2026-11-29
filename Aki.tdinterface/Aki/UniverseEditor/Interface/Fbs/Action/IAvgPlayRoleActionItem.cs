using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAvgPlayRoleActionItem : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAvgPlayRoleActionType ActionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAvgPlayRoleActionType.Enter;
			}
			return (EAvgPlayRoleActionType)__p.bb.Get(num + __p.bb_pos);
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

	public EAvgRolePosition PositionConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return EAvgRolePosition.Center;
			}
			return (EAvgRolePosition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EAvgRoleAnimationType AnimationType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EAvgRoleAnimationType.Idle;
			}
			return (EAvgRoleAnimationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsAnimationLoop
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EAvgVisualEffect VisualEffect
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EAvgVisualEffect.Default;
			}
			return (EAvgVisualEffect)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IAvgPlayRoleActionItem GetRootAsIAvgPlayRoleActionItem(ByteBuffer _bb)
	{
		return GetRootAsIAvgPlayRoleActionItem(_bb, default);
	}

	public static IAvgPlayRoleActionItem GetRootAsIAvgPlayRoleActionItem(ByteBuffer _bb, IAvgPlayRoleActionItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAvgPlayRoleActionItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAvgPlayRoleActionItem> CreateIAvgPlayRoleActionItem(FlatBufferBuilder builder, EAvgPlayRoleActionType ActionType = EAvgPlayRoleActionType.Enter, int RoleId = 0, EAvgRolePosition PositionConfig = EAvgRolePosition.Center, EAvgRoleAnimationType AnimationType = EAvgRoleAnimationType.Idle, bool IsAnimationLoop = false, EAvgVisualEffect VisualEffect = EAvgVisualEffect.Default, byte NullMask = 0)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddRoleId(builder, RoleId);
		AddNullMask(builder, NullMask);
		AddVisualEffect(builder, VisualEffect);
		AddIsAnimationLoop(builder, IsAnimationLoop);
		AddAnimationType(builder, AnimationType);
		AddPositionConfig(builder, PositionConfig);
		AddActionType(builder, ActionType);
		return EndIAvgPlayRoleActionItem(builder);
	}

	public static void StartIAvgPlayRoleActionItem(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
	}

	public static void AddActionType(FlatBufferBuilder builder, EAvgPlayRoleActionType actionType)
	{
		builder.AddByte(0, (byte)actionType, (byte)0);
	}

	public static void AddRoleId(FlatBufferBuilder builder, int roleId)
	{
		builder.AddInt(1, roleId, 0);
	}

	public static void AddPositionConfig(FlatBufferBuilder builder, EAvgRolePosition positionConfig)
	{
		builder.AddByte(2, (byte)positionConfig, (byte)0);
	}

	public static void AddAnimationType(FlatBufferBuilder builder, EAvgRoleAnimationType animationType)
	{
		builder.AddByte(3, (byte)animationType, (byte)0);
	}

	public static void AddIsAnimationLoop(FlatBufferBuilder builder, bool isAnimationLoop)
	{
		builder.AddBool(4, isAnimationLoop, false);
	}

	public static void AddVisualEffect(FlatBufferBuilder builder, EAvgVisualEffect visualEffect)
	{
		builder.AddByte(5, (byte)visualEffect, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IAvgPlayRoleActionItem> EndIAvgPlayRoleActionItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAvgPlayRoleActionItem>(builder.EndTable());
	}

	public IAvgPlayRoleActionItemT UnPack()
	{
		IAvgPlayRoleActionItemT avgPlayRoleActionItemT = new IAvgPlayRoleActionItemT();
		UnPackTo(avgPlayRoleActionItemT);
		return avgPlayRoleActionItemT;
	}

	public void UnPackTo(IAvgPlayRoleActionItemT _o)
	{
		_o.ActionType = ActionType;
		_o.RoleId = RoleId;
		_o.PositionConfig = PositionConfig;
		_o.AnimationType = AnimationType;
		_o.IsAnimationLoop = IsAnimationLoop;
		_o.VisualEffect = VisualEffect;
		_o.NullMask = NullMask;
	}

	public static Offset<IAvgPlayRoleActionItem> Pack(FlatBufferBuilder builder, IAvgPlayRoleActionItemT _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAvgPlayRoleActionItem(builder, _o.ActionType, _o.RoleId, _o.PositionConfig, _o.AnimationType, _o.IsAnimationLoop, _o.VisualEffect, _o.NullMask);
	}
}
