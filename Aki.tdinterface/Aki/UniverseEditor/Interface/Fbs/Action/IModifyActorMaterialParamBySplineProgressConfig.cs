using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IModifyActorMaterialParamBySplineProgressConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EModifyActorMaterialParamBySplineProgressType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EModifyActorMaterialParamBySplineProgressType.EnterSpline;
			}
			return (EModifyActorMaterialParamBySplineProgressType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TModifyActorMaterialParamBySplineProgressTarget MoveTargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TModifyActorMaterialParamBySplineProgressTarget.NONE;
			}
			return (TModifyActorMaterialParamBySplineProgressTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IModifyActorMaterialParamBySplineProgressConfig GetRootAsIModifyActorMaterialParamBySplineProgressConfig(ByteBuffer _bb)
	{
		return GetRootAsIModifyActorMaterialParamBySplineProgressConfig(_bb, default);
	}

	public static IModifyActorMaterialParamBySplineProgressConfig GetRootAsIModifyActorMaterialParamBySplineProgressConfig(ByteBuffer _bb, IModifyActorMaterialParamBySplineProgressConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IModifyActorMaterialParamBySplineProgressConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IModifyActorMaterialParamByEntitySplineProgress MoveTargetAsIModifyActorMaterialParamByEntitySplineProgress()
	{
		return this.MoveTarget<IModifyActorMaterialParamByEntitySplineProgress>().Value;
	}

	public IModifyActorMaterialParamByPlayerSplineProgress MoveTargetAsIModifyActorMaterialParamByPlayerSplineProgress()
	{
		return this.MoveTarget<IModifyActorMaterialParamByPlayerSplineProgress>().Value;
	}

	public static Offset<IModifyActorMaterialParamBySplineProgressConfig> CreateIModifyActorMaterialParamBySplineProgressConfig(FlatBufferBuilder builder, EModifyActorMaterialParamBySplineProgressType Type = EModifyActorMaterialParamBySplineProgressType.EnterSpline, TModifyActorMaterialParamBySplineProgressTarget MoveTarget_type = TModifyActorMaterialParamBySplineProgressTarget.NONE, int MoveTargetOffset = 0, int SplineEntityId = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddSplineEntityId(builder, SplineEntityId);
		AddMoveTarget(builder, MoveTargetOffset);
		AddMoveTargetType(builder, MoveTarget_type);
		AddType(builder, Type);
		return EndIModifyActorMaterialParamBySplineProgressConfig(builder);
	}

	public static void StartIModifyActorMaterialParamBySplineProgressConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EModifyActorMaterialParamBySplineProgressType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMoveTargetType(FlatBufferBuilder builder, TModifyActorMaterialParamBySplineProgressTarget moveTargetType)
	{
		builder.AddByte(1, (byte)moveTargetType, (byte)0);
	}

	public static void AddMoveTarget(FlatBufferBuilder builder, int moveTargetOffset)
	{
		builder.AddOffset(2, moveTargetOffset, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(3, splineEntityId, 0);
	}

	public static Offset<IModifyActorMaterialParamBySplineProgressConfig> EndIModifyActorMaterialParamBySplineProgressConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IModifyActorMaterialParamBySplineProgressConfig>(builder.EndTable());
	}

	public IModifyActorMaterialParamBySplineProgressConfigT UnPack()
	{
		IModifyActorMaterialParamBySplineProgressConfigT modifyActorMaterialParamBySplineProgressConfigT = new IModifyActorMaterialParamBySplineProgressConfigT();
		UnPackTo(modifyActorMaterialParamBySplineProgressConfigT);
		return modifyActorMaterialParamBySplineProgressConfigT;
	}

	public void UnPackTo(IModifyActorMaterialParamBySplineProgressConfigT _o)
	{
		_o.Type = Type;
		_o.MoveTarget = new TModifyActorMaterialParamBySplineProgressTargetUnion();
		_o.MoveTarget.Type = MoveTargetType;
		switch (MoveTargetType)
		{
		case TModifyActorMaterialParamBySplineProgressTarget.IModifyActorMaterialParamByEntitySplineProgress:
			_o.MoveTarget.Value = (this.MoveTarget<IModifyActorMaterialParamByEntitySplineProgress>().HasValue ? this.MoveTarget<IModifyActorMaterialParamByEntitySplineProgress>().Value.UnPack() : null);
			break;
		case TModifyActorMaterialParamBySplineProgressTarget.IModifyActorMaterialParamByPlayerSplineProgress:
			_o.MoveTarget.Value = (this.MoveTarget<IModifyActorMaterialParamByPlayerSplineProgress>().HasValue ? this.MoveTarget<IModifyActorMaterialParamByPlayerSplineProgress>().Value.UnPack() : null);
			break;
		}
		_o.SplineEntityId = SplineEntityId;
	}

	public static Offset<IModifyActorMaterialParamBySplineProgressConfig> Pack(FlatBufferBuilder builder, IModifyActorMaterialParamBySplineProgressConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TModifyActorMaterialParamBySplineProgressTarget moveTarget_type = ((_o.MoveTarget != null) ? _o.MoveTarget.Type : TModifyActorMaterialParamBySplineProgressTarget.NONE);
		int moveTargetOffset = ((_o.MoveTarget != null) ? TModifyActorMaterialParamBySplineProgressTargetUnion.Pack(builder, _o.MoveTarget) : 0);
		return CreateIModifyActorMaterialParamBySplineProgressConfig(builder, _o.Type, moveTarget_type, moveTargetOffset, _o.SplineEntityId);
	}
}
