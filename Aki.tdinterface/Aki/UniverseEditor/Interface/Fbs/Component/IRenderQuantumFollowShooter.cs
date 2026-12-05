using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRenderQuantumFollowShooter : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERenderSpecifiedRangeType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERenderSpecifiedRangeType.FlowerBridge;
			}
			return (ERenderSpecifiedRangeType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity CenterTargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Center
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Size
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? Rotator
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRenderQuantumFollowShooter GetRootAsIRenderQuantumFollowShooter(ByteBuffer _bb)
	{
		return GetRootAsIRenderQuantumFollowShooter(_bb, default);
	}

	public static IRenderQuantumFollowShooter GetRootAsIRenderQuantumFollowShooter(ByteBuffer _bb, IRenderQuantumFollowShooter obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRenderQuantumFollowShooter __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CenterTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity CenterTargetAsIPlayerEntity()
	{
		return this.CenterTarget<IPlayerEntity>().Value;
	}

	public ISelfEntity CenterTargetAsISelfEntity()
	{
		return this.CenterTarget<ISelfEntity>().Value;
	}

	public ITargetEntity CenterTargetAsITargetEntity()
	{
		return this.CenterTarget<ITargetEntity>().Value;
	}

	public ITriggeredEntity CenterTargetAsITriggeredEntity()
	{
		return this.CenterTarget<ITriggeredEntity>().Value;
	}

	public IVehicleEntity CenterTargetAsIVehicleEntity()
	{
		return this.CenterTarget<IVehicleEntity>().Value;
	}

	public static Offset<IRenderQuantumFollowShooter> CreateIRenderQuantumFollowShooter(FlatBufferBuilder builder, ERenderSpecifiedRangeType Type = ERenderSpecifiedRangeType.FlowerBridge, TTargetEntity CenterTarget_type = TTargetEntity.NONE, int CenterTargetOffset = 0, Offset<IVectorInfo> CenterOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> SizeOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> RotatorOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddRotator(builder, RotatorOffset);
		AddSize(builder, SizeOffset);
		AddCenter(builder, CenterOffset);
		AddCenterTarget(builder, CenterTargetOffset);
		AddCenterTargetType(builder, CenterTarget_type);
		AddType(builder, Type);
		return EndIRenderQuantumFollowShooter(builder);
	}

	public static void StartIRenderQuantumFollowShooter(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, ERenderSpecifiedRangeType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCenterTargetType(FlatBufferBuilder builder, TTargetEntity centerTargetType)
	{
		builder.AddByte(1, (byte)centerTargetType, (byte)0);
	}

	public static void AddCenterTarget(FlatBufferBuilder builder, int centerTargetOffset)
	{
		builder.AddOffset(2, centerTargetOffset, 0);
	}

	public static void AddCenter(FlatBufferBuilder builder, Offset<IVectorInfo> centerOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, centerOffset.Value, 0);
	}

	public static void AddSize(FlatBufferBuilder builder, Offset<IVectorInfo> sizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, sizeOffset.Value, 0);
	}

	public static void AddRotator(FlatBufferBuilder builder, Offset<IVectorInfo> rotatorOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, rotatorOffset.Value, 0);
	}

	public static Offset<IRenderQuantumFollowShooter> EndIRenderQuantumFollowShooter(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRenderQuantumFollowShooter>(builder.EndTable());
	}

	public IRenderQuantumFollowShooterT UnPack()
	{
		IRenderQuantumFollowShooterT renderQuantumFollowShooterT = new IRenderQuantumFollowShooterT();
		UnPackTo(renderQuantumFollowShooterT);
		return renderQuantumFollowShooterT;
	}

	public void UnPackTo(IRenderQuantumFollowShooterT _o)
	{
		_o.Type = Type;
		_o.CenterTarget = new TTargetEntityUnion();
		_o.CenterTarget.Type = CenterTargetType;
		switch (CenterTargetType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.CenterTarget.Value = (this.CenterTarget<IPlayerEntity>().HasValue ? this.CenterTarget<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.CenterTarget.Value = (this.CenterTarget<ISelfEntity>().HasValue ? this.CenterTarget<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.CenterTarget.Value = (this.CenterTarget<ITargetEntity>().HasValue ? this.CenterTarget<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.CenterTarget.Value = (this.CenterTarget<ITriggeredEntity>().HasValue ? this.CenterTarget<ITriggeredEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.IVehicleEntity:
			_o.CenterTarget.Value = (this.CenterTarget<IVehicleEntity>().HasValue ? this.CenterTarget<IVehicleEntity>().Value.UnPack() : null);
			break;
		}
		_o.Center = (Center.HasValue ? Center.Value.UnPack() : null);
		_o.Size = (Size.HasValue ? Size.Value.UnPack() : null);
		_o.Rotator = (Rotator.HasValue ? Rotator.Value.UnPack() : null);
	}

	public static Offset<IRenderQuantumFollowShooter> Pack(FlatBufferBuilder builder, IRenderQuantumFollowShooterT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity centerTarget_type = ((_o.CenterTarget != null) ? _o.CenterTarget.Type : TTargetEntity.NONE);
		int centerTargetOffset = ((_o.CenterTarget != null) ? TTargetEntityUnion.Pack(builder, _o.CenterTarget) : 0);
		Offset<IVectorInfo> centerOffset = ((_o.Center == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Center));
		Offset<IVectorInfo> sizeOffset = ((_o.Size == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Size));
		Offset<IVectorInfo> rotatorOffset = ((_o.Rotator == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rotator));
		return CreateIRenderQuantumFollowShooter(builder, _o.Type, centerTarget_type, centerTargetOffset, centerOffset, sizeOffset, rotatorOffset);
	}
}
