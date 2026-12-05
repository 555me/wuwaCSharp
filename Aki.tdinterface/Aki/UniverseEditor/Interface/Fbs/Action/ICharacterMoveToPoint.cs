using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICharacterMoveToPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TTargetEntity TargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Pos
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ECharacterMoveToPointType MoveType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ECharacterMoveToPointType.Walk;
			}
			return (ECharacterMoveToPointType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICharacterMoveToPoint GetRootAsICharacterMoveToPoint(ByteBuffer _bb)
	{
		return GetRootAsICharacterMoveToPoint(_bb, default);
	}

	public static ICharacterMoveToPoint GetRootAsICharacterMoveToPoint(ByteBuffer _bb, ICharacterMoveToPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICharacterMoveToPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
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

	public IVehicleEntity TargetAsIVehicleEntity()
	{
		return this.Target<IVehicleEntity>().Value;
	}

	public static Offset<ICharacterMoveToPoint> CreateICharacterMoveToPoint(FlatBufferBuilder builder, TTargetEntity Target_type = TTargetEntity.NONE, int TargetOffset = 0, Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>), ECharacterMoveToPointType MoveType = ECharacterMoveToPointType.Walk)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPos(builder, PosOffset);
		AddTarget(builder, TargetOffset);
		AddMoveType(builder, MoveType);
		AddTargetType(builder, Target_type);
		return EndICharacterMoveToPoint(builder);
	}

	public static void StartICharacterMoveToPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TTargetEntity targetType)
	{
		builder.AddByte(0, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(1, targetOffset, 0);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, posOffset.Value, 0);
	}

	public static void AddMoveType(FlatBufferBuilder builder, ECharacterMoveToPointType moveType)
	{
		builder.AddByte(3, (byte)moveType, (byte)0);
	}

	public static Offset<ICharacterMoveToPoint> EndICharacterMoveToPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICharacterMoveToPoint>(builder.EndTable());
	}

	public ICharacterMoveToPointT UnPack()
	{
		ICharacterMoveToPointT characterMoveToPointT = new ICharacterMoveToPointT();
		UnPackTo(characterMoveToPointT);
		return characterMoveToPointT;
	}

	public void UnPackTo(ICharacterMoveToPointT _o)
	{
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
		case TTargetEntity.IVehicleEntity:
			_o.Target.Value = (this.Target<IVehicleEntity>().HasValue ? this.Target<IVehicleEntity>().Value.UnPack() : null);
			break;
		}
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
		_o.MoveType = MoveType;
	}

	public static Offset<ICharacterMoveToPoint> Pack(FlatBufferBuilder builder, ICharacterMoveToPointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity target_type = ((_o.Target != null) ? _o.Target.Type : TTargetEntity.NONE);
		int targetOffset = ((_o.Target != null) ? TTargetEntityUnion.Pack(builder, _o.Target) : 0);
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		return CreateICharacterMoveToPoint(builder, target_type, targetOffset, posOffset, _o.MoveType);
	}
}
