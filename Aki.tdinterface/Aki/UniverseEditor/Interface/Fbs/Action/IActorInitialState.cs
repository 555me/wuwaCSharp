using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IActorInitialState : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IActorInitialMontage? InitialMontage
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IActorInitialMontage).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IActorLookAtData_Union InitialLookAtType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return IActorLookAtData_Union.NONE;
			}
			return (IActorLookAtData_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IActorInitialEffect? InitialEffects
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IActorInitialEffect).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int InitialFaceExpressionId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static IActorInitialState GetRootAsIActorInitialState(ByteBuffer _bb)
	{
		return GetRootAsIActorInitialState(_bb, default);
	}

	public static IActorInitialState GetRootAsIActorInitialState(ByteBuffer _bb, IActorInitialState obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IActorInitialState __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InitialLookAt<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorLookAtData InitialLookAtAsIActorLookAtData()
	{
		return this.InitialLookAt<IActorLookAtData>().Value;
	}

	public IActorLookAtLockable InitialLookAtAsIActorLookAtLockable()
	{
		return this.InitialLookAt<IActorLookAtLockable>().Value;
	}

	public IActorLookAtTalkerData InitialLookAtAsIActorLookAtTalkerData()
	{
		return this.InitialLookAt<IActorLookAtTalkerData>().Value;
	}

	public IActorLookAtEmptyData InitialLookAtAsIActorLookAtEmptyData()
	{
		return this.InitialLookAt<IActorLookAtEmptyData>().Value;
	}

	public IActorLookAtEntityData InitialLookAtAsIActorLookAtEntityData()
	{
		return this.InitialLookAt<IActorLookAtEntityData>().Value;
	}

	public IActorLookAtPositionData InitialLookAtAsIActorLookAtPositionData()
	{
		return this.InitialLookAt<IActorLookAtPositionData>().Value;
	}

	public IActorLookAtPlayerData InitialLookAtAsIActorLookAtPlayerData()
	{
		return this.InitialLookAt<IActorLookAtPlayerData>().Value;
	}

	public IActorLookAtOtherActor InitialLookAtAsIActorLookAtOtherActor()
	{
		return this.InitialLookAt<IActorLookAtOtherActor>().Value;
	}

	public IActorLookAtUnLock InitialLookAtAsIActorLookAtUnLock()
	{
		return this.InitialLookAt<IActorLookAtUnLock>().Value;
	}

	public static Offset<IActorInitialState> CreateIActorInitialState(FlatBufferBuilder builder, Offset<IActorInitialMontage> InitialMontageOffset = default(Offset<IActorInitialMontage>), IActorLookAtData_Union InitialLookAt_type = IActorLookAtData_Union.NONE, int InitialLookAtOffset = 0, Offset<IActorInitialEffect> InitialEffectsOffset = default(Offset<IActorInitialEffect>), int InitialFaceExpressionId = 0, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddInitialFaceExpressionId(builder, InitialFaceExpressionId);
		AddInitialEffects(builder, InitialEffectsOffset);
		AddInitialLookAt(builder, InitialLookAtOffset);
		AddInitialMontage(builder, InitialMontageOffset);
		AddNullMask(builder, NullMask);
		AddInitialLookAtType(builder, InitialLookAt_type);
		return EndIActorInitialState(builder);
	}

	public static void StartIActorInitialState(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddInitialMontage(FlatBufferBuilder builder, Offset<IActorInitialMontage> initialMontageOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, initialMontageOffset.Value, 0);
	}

	public static void AddInitialLookAtType(FlatBufferBuilder builder, IActorLookAtData_Union initialLookAtType)
	{
		builder.AddByte(1, (byte)initialLookAtType, (byte)0);
	}

	public static void AddInitialLookAt(FlatBufferBuilder builder, int initialLookAtOffset)
	{
		builder.AddOffset(2, initialLookAtOffset, 0);
	}

	public static void AddInitialEffects(FlatBufferBuilder builder, Offset<IActorInitialEffect> initialEffectsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, initialEffectsOffset.Value, 0);
	}

	public static void AddInitialFaceExpressionId(FlatBufferBuilder builder, int initialFaceExpressionId)
	{
		builder.AddInt(4, initialFaceExpressionId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IActorInitialState> EndIActorInitialState(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IActorInitialState>(builder.EndTable());
	}

	public IActorInitialStateT UnPack()
	{
		IActorInitialStateT actorInitialStateT = new IActorInitialStateT();
		UnPackTo(actorInitialStateT);
		return actorInitialStateT;
	}

	public void UnPackTo(IActorInitialStateT _o)
	{
		_o.InitialMontage = (InitialMontage.HasValue ? InitialMontage.Value.UnPack() : null);
		_o.InitialLookAt = new IActorLookAtData_UnionUnion();
		_o.InitialLookAt.Type = InitialLookAtType;
		switch (InitialLookAtType)
		{
		case IActorLookAtData_Union.IActorLookAtData:
			_o.InitialLookAt.Value = (this.InitialLookAt<IActorLookAtData>().HasValue ? this.InitialLookAt<IActorLookAtData>().Value.UnPack() : null);
			break;
		case IActorLookAtData_Union.IActorLookAtLockable:
			_o.InitialLookAt.Value = (this.InitialLookAt<IActorLookAtLockable>().HasValue ? this.InitialLookAt<IActorLookAtLockable>().Value.UnPack() : null);
			break;
		case IActorLookAtData_Union.IActorLookAtTalkerData:
			_o.InitialLookAt.Value = (this.InitialLookAt<IActorLookAtTalkerData>().HasValue ? this.InitialLookAt<IActorLookAtTalkerData>().Value.UnPack() : null);
			break;
		case IActorLookAtData_Union.IActorLookAtEmptyData:
			_o.InitialLookAt.Value = (this.InitialLookAt<IActorLookAtEmptyData>().HasValue ? this.InitialLookAt<IActorLookAtEmptyData>().Value.UnPack() : null);
			break;
		case IActorLookAtData_Union.IActorLookAtEntityData:
			_o.InitialLookAt.Value = (this.InitialLookAt<IActorLookAtEntityData>().HasValue ? this.InitialLookAt<IActorLookAtEntityData>().Value.UnPack() : null);
			break;
		case IActorLookAtData_Union.IActorLookAtPositionData:
			_o.InitialLookAt.Value = (this.InitialLookAt<IActorLookAtPositionData>().HasValue ? this.InitialLookAt<IActorLookAtPositionData>().Value.UnPack() : null);
			break;
		case IActorLookAtData_Union.IActorLookAtPlayerData:
			_o.InitialLookAt.Value = (this.InitialLookAt<IActorLookAtPlayerData>().HasValue ? this.InitialLookAt<IActorLookAtPlayerData>().Value.UnPack() : null);
			break;
		case IActorLookAtData_Union.IActorLookAtOtherActor:
			_o.InitialLookAt.Value = (this.InitialLookAt<IActorLookAtOtherActor>().HasValue ? this.InitialLookAt<IActorLookAtOtherActor>().Value.UnPack() : null);
			break;
		case IActorLookAtData_Union.IActorLookAtUnLock:
			_o.InitialLookAt.Value = (this.InitialLookAt<IActorLookAtUnLock>().HasValue ? this.InitialLookAt<IActorLookAtUnLock>().Value.UnPack() : null);
			break;
		}
		_o.InitialEffects = (InitialEffects.HasValue ? InitialEffects.Value.UnPack() : null);
		_o.InitialFaceExpressionId = InitialFaceExpressionId;
		_o.NullMask = NullMask;
	}

	public static Offset<IActorInitialState> Pack(FlatBufferBuilder builder, IActorInitialStateT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IActorInitialMontage> initialMontageOffset = ((_o.InitialMontage == null) ? default(Offset<IActorInitialMontage>) : IActorInitialMontage.Pack(builder, _o.InitialMontage));
		IActorLookAtData_Union initialLookAt_type = ((_o.InitialLookAt != null) ? _o.InitialLookAt.Type : IActorLookAtData_Union.NONE);
		int initialLookAtOffset = ((_o.InitialLookAt != null) ? IActorLookAtData_UnionUnion.Pack(builder, _o.InitialLookAt) : 0);
		Offset<IActorInitialEffect> initialEffectsOffset = ((_o.InitialEffects == null) ? default(Offset<IActorInitialEffect>) : IActorInitialEffect.Pack(builder, _o.InitialEffects));
		return CreateIActorInitialState(builder, initialMontageOffset, initialLookAt_type, initialLookAtOffset, initialEffectsOffset, _o.InitialFaceExpressionId, _o.NullMask);
	}
}
