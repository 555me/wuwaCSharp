using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IGroupAiPatrol : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGroupAiMode Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGroupAiMode.Default;
			}
			return (EGroupAiMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Leader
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

	public int SplineEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PlayerPlaceholderEntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public EGroupAiFormationBasis FormationBasis
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EGroupAiFormationBasis.Spline;
			}
			return (EGroupAiFormationBasis)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsPreciseFormation
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IGroupAiEcologyGameplayAbp? EcologyGameplayAbp
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IGroupAiEcologyGameplayAbp).__assign(num + __p.bb_pos, __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static IGroupAiPatrol GetRootAsIGroupAiPatrol(ByteBuffer _bb)
	{
		return GetRootAsIGroupAiPatrol(_bb, default);
	}

	public static IGroupAiPatrol GetRootAsIGroupAiPatrol(ByteBuffer _bb, IGroupAiPatrol obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IGroupAiPatrol __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IGroupAiPatrol> CreateIGroupAiPatrol(FlatBufferBuilder builder, EGroupAiMode Type = EGroupAiMode.Default, int Leader = 0, int SplineEntityId = 0, int PlayerPlaceholderEntityId = 0, EGroupAiFormationBasis FormationBasis = EGroupAiFormationBasis.Spline, bool IsPreciseFormation = false, IGroupAiEcologyGameplayAbpT EcologyGameplayAbp = null, byte NullMask = 0)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddEcologyGameplayAbp(builder, IGroupAiEcologyGameplayAbp.Pack(builder, EcologyGameplayAbp));
		AddPlayerPlaceholderEntityId(builder, PlayerPlaceholderEntityId);
		AddSplineEntityId(builder, SplineEntityId);
		AddLeader(builder, Leader);
		AddNullMask(builder, NullMask);
		AddIsPreciseFormation(builder, IsPreciseFormation);
		AddFormationBasis(builder, FormationBasis);
		AddType(builder, Type);
		return EndIGroupAiPatrol(builder);
	}

	public static void StartIGroupAiPatrol(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, EGroupAiMode type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLeader(FlatBufferBuilder builder, int leader)
	{
		builder.AddInt(1, leader, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(2, splineEntityId, 0);
	}

	public static void AddPlayerPlaceholderEntityId(FlatBufferBuilder builder, int playerPlaceholderEntityId)
	{
		builder.AddInt(3, playerPlaceholderEntityId, 0);
	}

	public static void AddFormationBasis(FlatBufferBuilder builder, EGroupAiFormationBasis formationBasis)
	{
		builder.AddByte(4, (byte)formationBasis, (byte)0);
	}

	public static void AddIsPreciseFormation(FlatBufferBuilder builder, bool isPreciseFormation)
	{
		builder.AddBool(5, isPreciseFormation, false);
	}

	public static void AddEcologyGameplayAbp(FlatBufferBuilder builder, Offset<IGroupAiEcologyGameplayAbp> ecologyGameplayAbpOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddStruct(6, ecologyGameplayAbpOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IGroupAiPatrol> EndIGroupAiPatrol(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IGroupAiPatrol>(builder.EndTable());
	}

	public IGroupAiPatrolT UnPack()
	{
		IGroupAiPatrolT groupAiPatrolT = new IGroupAiPatrolT();
		UnPackTo(groupAiPatrolT);
		return groupAiPatrolT;
	}

	public void UnPackTo(IGroupAiPatrolT _o)
	{
		_o.Type = Type;
		_o.Leader = Leader;
		_o.SplineEntityId = SplineEntityId;
		_o.PlayerPlaceholderEntityId = PlayerPlaceholderEntityId;
		_o.FormationBasis = FormationBasis;
		_o.IsPreciseFormation = IsPreciseFormation;
		_o.EcologyGameplayAbp = (EcologyGameplayAbp.HasValue ? EcologyGameplayAbp.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IGroupAiPatrol> Pack(FlatBufferBuilder builder, IGroupAiPatrolT _o)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIGroupAiPatrol(builder, _o.Type, _o.Leader, _o.SplineEntityId, _o.PlayerPlaceholderEntityId, _o.FormationBasis, _o.IsPreciseFormation, _o.EcologyGameplayAbp, _o.NullMask);
	}
}
