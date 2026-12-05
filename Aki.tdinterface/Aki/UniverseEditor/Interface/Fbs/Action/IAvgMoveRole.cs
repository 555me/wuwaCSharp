using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAvgMoveRole : IFlatbufferObject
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

	public EAvgRoleAnimationType AnimationType
	{
		get
		{
			int num = __p.__offset(6);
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
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public EAvgRolePosition TargetPosition
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EAvgRolePosition.Center;
			}
			return (EAvgRolePosition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IEaseData? EaseCurve
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IEaseData).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IAvgMoveRole GetRootAsIAvgMoveRole(ByteBuffer _bb)
	{
		return GetRootAsIAvgMoveRole(_bb, default);
	}

	public static IAvgMoveRole GetRootAsIAvgMoveRole(ByteBuffer _bb, IAvgMoveRole obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAvgMoveRole __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAvgMoveRole> CreateIAvgMoveRole(FlatBufferBuilder builder, int RoleId = 0, EAvgRoleAnimationType AnimationType = EAvgRoleAnimationType.Idle, bool IsAnimationLoop = false, EAvgRolePosition TargetPosition = EAvgRolePosition.Center, Offset<IEaseData> EaseCurveOffset = default(Offset<IEaseData>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddEaseCurve(builder, EaseCurveOffset);
		AddRoleId(builder, RoleId);
		AddNullMask(builder, NullMask);
		AddTargetPosition(builder, TargetPosition);
		AddIsAnimationLoop(builder, IsAnimationLoop);
		AddAnimationType(builder, AnimationType);
		return EndIAvgMoveRole(builder);
	}

	public static void StartIAvgMoveRole(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddRoleId(FlatBufferBuilder builder, int roleId)
	{
		builder.AddInt(0, roleId, 0);
	}

	public static void AddAnimationType(FlatBufferBuilder builder, EAvgRoleAnimationType animationType)
	{
		builder.AddByte(1, (byte)animationType, (byte)0);
	}

	public static void AddIsAnimationLoop(FlatBufferBuilder builder, bool isAnimationLoop)
	{
		builder.AddBool(2, isAnimationLoop, false);
	}

	public static void AddTargetPosition(FlatBufferBuilder builder, EAvgRolePosition targetPosition)
	{
		builder.AddByte(3, (byte)targetPosition, (byte)0);
	}

	public static void AddEaseCurve(FlatBufferBuilder builder, Offset<IEaseData> easeCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, easeCurveOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IAvgMoveRole> EndIAvgMoveRole(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAvgMoveRole>(builder.EndTable());
	}

	public IAvgMoveRoleT UnPack()
	{
		IAvgMoveRoleT avgMoveRoleT = new IAvgMoveRoleT();
		UnPackTo(avgMoveRoleT);
		return avgMoveRoleT;
	}

	public void UnPackTo(IAvgMoveRoleT _o)
	{
		_o.RoleId = RoleId;
		_o.AnimationType = AnimationType;
		_o.IsAnimationLoop = IsAnimationLoop;
		_o.TargetPosition = TargetPosition;
		_o.EaseCurve = (EaseCurve.HasValue ? EaseCurve.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IAvgMoveRole> Pack(FlatBufferBuilder builder, IAvgMoveRoleT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IEaseData> easeCurveOffset = ((_o.EaseCurve == null) ? default(Offset<IEaseData>) : IEaseData.Pack(builder, _o.EaseCurve));
		return CreateIAvgMoveRole(builder, _o.RoleId, _o.AnimationType, _o.IsAnimationLoop, _o.TargetPosition, easeCurveOffset, _o.NullMask);
	}
}
