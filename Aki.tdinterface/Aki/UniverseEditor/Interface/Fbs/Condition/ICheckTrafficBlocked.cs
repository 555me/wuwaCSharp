using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckTrafficBlocked : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsBlocked
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TTargetEntity TargetType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ITrafficMatchTarget? MatchTarget
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ITrafficMatchTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICheckTrafficBlocked GetRootAsICheckTrafficBlocked(ByteBuffer _bb)
	{
		return GetRootAsICheckTrafficBlocked(_bb, default);
	}

	public static ICheckTrafficBlocked GetRootAsICheckTrafficBlocked(ByteBuffer _bb, ICheckTrafficBlocked obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckTrafficBlocked __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity TargetAsIPlayerEntity()
	{
		return this.Target<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetAsISelfEntity()
	{
		return this.Target<ISelfEntity>().Value;
	}

	public ITargetEntity TargetAsITargetEntity()
	{
		return this.Target<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetAsITriggeredEntity()
	{
		return this.Target<ITriggeredEntity>().Value;
	}

	public static Offset<ICheckTrafficBlocked> CreateICheckTrafficBlocked(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, bool IsBlocked = false, TTargetEntity Target_type = TTargetEntity.NONE, int TargetOffset = 0, Offset<ITrafficMatchTarget> MatchTargetOffset = default(Offset<ITrafficMatchTarget>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMatchTarget(builder, MatchTargetOffset);
		AddTarget(builder, TargetOffset);
		AddTargetType(builder, Target_type);
		AddIsBlocked(builder, IsBlocked);
		AddType(builder, Type);
		return EndICheckTrafficBlocked(builder);
	}

	public static void StartICheckTrafficBlocked(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddIsBlocked(FlatBufferBuilder builder, bool isBlocked)
	{
		builder.AddBool(1, isBlocked, false);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TTargetEntity targetType)
	{
		builder.AddByte(2, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(3, targetOffset, 0);
	}

	public static void AddMatchTarget(FlatBufferBuilder builder, Offset<ITrafficMatchTarget> matchTargetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, matchTargetOffset.Value, 0);
	}

	public static Offset<ICheckTrafficBlocked> EndICheckTrafficBlocked(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckTrafficBlocked>(builder.EndTable());
	}

	public ICheckTrafficBlockedT UnPack()
	{
		ICheckTrafficBlockedT checkTrafficBlockedT = new ICheckTrafficBlockedT();
		UnPackTo(checkTrafficBlockedT);
		return checkTrafficBlockedT;
	}

	public void UnPackTo(ICheckTrafficBlockedT _o)
	{
		_o.Type = Type;
		_o.IsBlocked = IsBlocked;
		_o.Target = new TTargetEntityUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.Target.Value = (this.Target<IPlayerEntity>().HasValue ? this.Target<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.Target.Value = (this.Target<ISelfEntity>().HasValue ? this.Target<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.Target.Value = (this.Target<ITargetEntity>().HasValue ? this.Target<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.Target.Value = (this.Target<ITriggeredEntity>().HasValue ? this.Target<ITriggeredEntity>().Value.UnPack() : null);
			break;
		}
		_o.MatchTarget = (MatchTarget.HasValue ? MatchTarget.Value.UnPack() : null);
	}

	public static Offset<ICheckTrafficBlocked> Pack(FlatBufferBuilder builder, ICheckTrafficBlockedT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity target_type = ((_o.Target != null) ? _o.Target.Type : TTargetEntity.NONE);
		int targetOffset = ((_o.Target != null) ? TTargetEntityUnion.Pack(builder, _o.Target) : 0);
		Offset<ITrafficMatchTarget> matchTargetOffset = ((_o.MatchTarget == null) ? default(Offset<ITrafficMatchTarget>) : ITrafficMatchTarget.Pack(builder, _o.MatchTarget));
		return CreateICheckTrafficBlocked(builder, _o.Type, _o.IsBlocked, target_type, targetOffset, matchTargetOffset);
	}
}
