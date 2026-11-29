using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayerSplineMoveTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMoveTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMoveTargetType.Entity;
			}
			return (ESplineMoveTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IThreeStageSplineMoveMontage? CustomMoveMontage
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IThreeStageSplineMoveMontage).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPlayerSplineMoveTarget GetRootAsIPlayerSplineMoveTarget(ByteBuffer _bb)
	{
		return GetRootAsIPlayerSplineMoveTarget(_bb, default);
	}

	public static IPlayerSplineMoveTarget GetRootAsIPlayerSplineMoveTarget(ByteBuffer _bb, IPlayerSplineMoveTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerSplineMoveTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayerSplineMoveTarget> CreateIPlayerSplineMoveTarget(FlatBufferBuilder builder, ESplineMoveTargetType Type = ESplineMoveTargetType.Entity, Offset<IThreeStageSplineMoveMontage> CustomMoveMontageOffset = default(Offset<IThreeStageSplineMoveMontage>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCustomMoveMontage(builder, CustomMoveMontageOffset);
		AddType(builder, Type);
		return EndIPlayerSplineMoveTarget(builder);
	}

	public static void StartIPlayerSplineMoveTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineMoveTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCustomMoveMontage(FlatBufferBuilder builder, Offset<IThreeStageSplineMoveMontage> customMoveMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, customMoveMontageOffset.Value, 0);
	}

	public static Offset<IPlayerSplineMoveTarget> EndIPlayerSplineMoveTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerSplineMoveTarget>(builder.EndTable());
	}

	public IPlayerSplineMoveTargetT UnPack()
	{
		IPlayerSplineMoveTargetT playerSplineMoveTargetT = new IPlayerSplineMoveTargetT();
		UnPackTo(playerSplineMoveTargetT);
		return playerSplineMoveTargetT;
	}

	public void UnPackTo(IPlayerSplineMoveTargetT _o)
	{
		_o.Type = Type;
		_o.CustomMoveMontage = (CustomMoveMontage.HasValue ? CustomMoveMontage.Value.UnPack() : null);
	}

	public static Offset<IPlayerSplineMoveTarget> Pack(FlatBufferBuilder builder, IPlayerSplineMoveTargetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IThreeStageSplineMoveMontage> customMoveMontageOffset = ((_o.CustomMoveMontage == null) ? default(Offset<IThreeStageSplineMoveMontage>) : IThreeStageSplineMoveMontage.Pack(builder, _o.CustomMoveMontage));
		return CreateIPlayerSplineMoveTarget(builder, _o.Type, customMoveMontageOffset);
	}
}
