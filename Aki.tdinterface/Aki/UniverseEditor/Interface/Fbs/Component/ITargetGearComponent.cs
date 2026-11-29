using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITargetGearComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public THitBulletType HitBulletType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return THitBulletType.NONE;
			}
			return (THitBulletType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IHitTimeScaleRatio? AttackerHitTimeScaleRatio
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IHitTimeScaleRatio).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IHitTimeScaleRatio? VictimHitTimeScaleRatio
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IHitTimeScaleRatio).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int AimPartsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string Type
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public bool IsCycle
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CycleInterval
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int CycleStatesLength
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public THitLogicType HitLogicTypeType
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return THitLogicType.NONE;
			}
			return (THitLogicType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISplineMove? Patrol
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return default(ISplineMove).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float HitCd
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(32);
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

	public static ITargetGearComponent GetRootAsITargetGearComponent(ByteBuffer _bb)
	{
		return GetRootAsITargetGearComponent(_bb, default);
	}

	public static ITargetGearComponent GetRootAsITargetGearComponent(ByteBuffer _bb, ITargetGearComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITargetGearComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? HitBullet<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHitBulletTypeAllCharacterAttack HitBulletAsIHitBulletTypeAllCharacterAttack()
	{
		return this.HitBullet<IHitBulletTypeAllCharacterAttack>().Value;
	}

	public IHitBulletTypeCrystalAttack HitBulletAsIHitBulletTypeCrystalAttack()
	{
		return this.HitBullet<IHitBulletTypeCrystalAttack>().Value;
	}

	public IHitBulletTypeFixedBulletId HitBulletAsIHitBulletTypeFixedBulletId()
	{
		return this.HitBullet<IHitBulletTypeFixedBulletId>().Value;
	}

	public IHitBulletTypeOnlyDropAttack HitBulletAsIHitBulletTypeOnlyDropAttack()
	{
		return this.HitBullet<IHitBulletTypeOnlyDropAttack>().Value;
	}

	public IHitBulletTypePlayerAttack HitBulletAsIHitBulletTypePlayerAttack()
	{
		return this.HitBullet<IHitBulletTypePlayerAttack>().Value;
	}

	public IHitBulletTypePlayerOrThrenodianAttack HitBulletAsIHitBulletTypePlayerOrThrenodianAttack()
	{
		return this.HitBullet<IHitBulletTypePlayerOrThrenodianAttack>().Value;
	}

	public IAimPart? AimParts(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IAimPart).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public Span<byte> GetTypeBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetTypeArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public string CycleStates(int j)
	{
		int num = __p.__offset(22);
		if (num == 0)
		{
			return null;
		}
		return __p.__string(__p.__vector(num) + j * 4);
	}

	public TTable? HitLogicType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IHitLogicActionByHitType HitLogicTypeAsIHitLogicActionByHitType()
	{
		return this.HitLogicType<IHitLogicActionByHitType>().Value;
	}

	public IHitLogicChangeByPartHit HitLogicTypeAsIHitLogicChangeByPartHit()
	{
		return this.HitLogicType<IHitLogicChangeByPartHit>().Value;
	}

	public IHitLogicChangeCountDownState HitLogicTypeAsIHitLogicChangeCountDownState()
	{
		return this.HitLogicType<IHitLogicChangeCountDownState>().Value;
	}

	public IHitLogicChangeLockState HitLogicTypeAsIHitLogicChangeLockState()
	{
		return this.HitLogicType<IHitLogicChangeLockState>().Value;
	}

	public IHitLogicChangeNextAndLockTargetState HitLogicTypeAsIHitLogicChangeNextAndLockTargetState()
	{
		return this.HitLogicType<IHitLogicChangeNextAndLockTargetState>().Value;
	}

	public IHitLogicChangeNextState HitLogicTypeAsIHitLogicChangeNextState()
	{
		return this.HitLogicType<IHitLogicChangeNextState>().Value;
	}

	public IHitLogicChangeTargetState HitLogicTypeAsIHitLogicChangeTargetState()
	{
		return this.HitLogicType<IHitLogicChangeTargetState>().Value;
	}

	public static Offset<ITargetGearComponent> CreateITargetGearComponent(FlatBufferBuilder builder, bool Disabled = false, THitBulletType HitBullet_type = THitBulletType.NONE, int HitBulletOffset = 0, Offset<IHitTimeScaleRatio> AttackerHitTimeScaleRatioOffset = default(Offset<IHitTimeScaleRatio>), Offset<IHitTimeScaleRatio> VictimHitTimeScaleRatioOffset = default(Offset<IHitTimeScaleRatio>), VectorOffset AimPartsOffset = default(VectorOffset), StringOffset TypeOffset = default(StringOffset), bool IsCycle = false, int CycleInterval = 0, VectorOffset CycleStatesOffset = default(VectorOffset), THitLogicType HitLogicType_type = THitLogicType.NONE, int HitLogicTypeOffset = 0, Offset<ISplineMove> PatrolOffset = default(Offset<ISplineMove>), float HitCd = 0f, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(15);
		AddHitCd(builder, HitCd);
		AddPatrol(builder, PatrolOffset);
		AddHitLogicType(builder, HitLogicTypeOffset);
		AddCycleStates(builder, CycleStatesOffset);
		AddCycleInterval(builder, CycleInterval);
		AddType(builder, TypeOffset);
		AddAimParts(builder, AimPartsOffset);
		AddVictimHitTimeScaleRatio(builder, VictimHitTimeScaleRatioOffset);
		AddAttackerHitTimeScaleRatio(builder, AttackerHitTimeScaleRatioOffset);
		AddHitBullet(builder, HitBulletOffset);
		AddNullMask(builder, NullMask);
		AddHitLogicTypeType(builder, HitLogicType_type);
		AddIsCycle(builder, IsCycle);
		AddHitBulletType(builder, HitBullet_type);
		AddDisabled(builder, Disabled);
		return EndITargetGearComponent(builder);
	}

	public static void StartITargetGearComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(15);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddHitBulletType(FlatBufferBuilder builder, THitBulletType hitBulletType)
	{
		builder.AddByte(1, (byte)hitBulletType, (byte)0);
	}

	public static void AddHitBullet(FlatBufferBuilder builder, int hitBulletOffset)
	{
		builder.AddOffset(2, hitBulletOffset, 0);
	}

	public static void AddAttackerHitTimeScaleRatio(FlatBufferBuilder builder, Offset<IHitTimeScaleRatio> attackerHitTimeScaleRatioOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, attackerHitTimeScaleRatioOffset.Value, 0);
	}

	public static void AddVictimHitTimeScaleRatio(FlatBufferBuilder builder, Offset<IHitTimeScaleRatio> victimHitTimeScaleRatioOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, victimHitTimeScaleRatioOffset.Value, 0);
	}

	public static void AddAimParts(FlatBufferBuilder builder, VectorOffset aimPartsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, aimPartsOffset.Value, 0);
	}

	public static VectorOffset CreateAimPartsVector(FlatBufferBuilder builder, Offset<IAimPart>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateAimPartsVectorBlock(FlatBufferBuilder builder, Offset<IAimPart>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IAimPart>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAimPartsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IAimPart>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IAimPart>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateAimPartsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IAimPart>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartAimPartsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddType(FlatBufferBuilder builder, StringOffset typeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, typeOffset.Value, 0);
	}

	public static void AddIsCycle(FlatBufferBuilder builder, bool isCycle)
	{
		builder.AddBool(7, isCycle, false);
	}

	public static void AddCycleInterval(FlatBufferBuilder builder, int cycleInterval)
	{
		builder.AddInt(8, cycleInterval, 0);
	}

	public static void AddCycleStates(FlatBufferBuilder builder, VectorOffset cycleStatesOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, cycleStatesOffset.Value, 0);
	}

	public static VectorOffset CreateCycleStatesVector(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateCycleStatesVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCycleStatesVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<StringOffset>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateCycleStatesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<StringOffset>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartCycleStatesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddHitLogicTypeType(FlatBufferBuilder builder, THitLogicType hitLogicTypeType)
	{
		builder.AddByte(10, (byte)hitLogicTypeType, (byte)0);
	}

	public static void AddHitLogicType(FlatBufferBuilder builder, int hitLogicTypeOffset)
	{
		builder.AddOffset(11, hitLogicTypeOffset, 0);
	}

	public static void AddPatrol(FlatBufferBuilder builder, Offset<ISplineMove> patrolOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, patrolOffset.Value, 0);
	}

	public static void AddHitCd(FlatBufferBuilder builder, float hitCd)
	{
		builder.AddFloat(13, hitCd, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(14, nullMask, (byte)0);
	}

	public static Offset<ITargetGearComponent> EndITargetGearComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITargetGearComponent>(builder.EndTable());
	}

	public ITargetGearComponentT UnPack()
	{
		ITargetGearComponentT targetGearComponentT = new ITargetGearComponentT();
		UnPackTo(targetGearComponentT);
		return targetGearComponentT;
	}

	public void UnPackTo(ITargetGearComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.HitBullet = new THitBulletTypeUnion();
		_o.HitBullet.Type = HitBulletType;
		switch (HitBulletType)
		{
		case THitBulletType.IHitBulletTypeAllCharacterAttack:
			_o.HitBullet.Value = (this.HitBullet<IHitBulletTypeAllCharacterAttack>().HasValue ? this.HitBullet<IHitBulletTypeAllCharacterAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypeCrystalAttack:
			_o.HitBullet.Value = (this.HitBullet<IHitBulletTypeCrystalAttack>().HasValue ? this.HitBullet<IHitBulletTypeCrystalAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypeFixedBulletId:
			_o.HitBullet.Value = (this.HitBullet<IHitBulletTypeFixedBulletId>().HasValue ? this.HitBullet<IHitBulletTypeFixedBulletId>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypeOnlyDropAttack:
			_o.HitBullet.Value = (this.HitBullet<IHitBulletTypeOnlyDropAttack>().HasValue ? this.HitBullet<IHitBulletTypeOnlyDropAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypePlayerAttack:
			_o.HitBullet.Value = (this.HitBullet<IHitBulletTypePlayerAttack>().HasValue ? this.HitBullet<IHitBulletTypePlayerAttack>().Value.UnPack() : null);
			break;
		case THitBulletType.IHitBulletTypePlayerOrThrenodianAttack:
			_o.HitBullet.Value = (this.HitBullet<IHitBulletTypePlayerOrThrenodianAttack>().HasValue ? this.HitBullet<IHitBulletTypePlayerOrThrenodianAttack>().Value.UnPack() : null);
			break;
		}
		_o.AttackerHitTimeScaleRatio = (AttackerHitTimeScaleRatio.HasValue ? AttackerHitTimeScaleRatio.Value.UnPack() : null);
		_o.VictimHitTimeScaleRatio = (VictimHitTimeScaleRatio.HasValue ? VictimHitTimeScaleRatio.Value.UnPack() : null);
		_o.AimParts = new List<IAimPartT>();
		for (int i = 0; i < AimPartsLength; i++)
		{
			_o.AimParts.Add(AimParts(i).HasValue ? AimParts(i).Value.UnPack() : null);
		}
		_o.Type = Type;
		_o.IsCycle = IsCycle;
		_o.CycleInterval = CycleInterval;
		_o.CycleStates = new List<string>();
		for (int j = 0; j < CycleStatesLength; j++)
		{
			_o.CycleStates.Add(CycleStates(j));
		}
		_o.HitLogicType = new THitLogicTypeUnion();
		_o.HitLogicType.Type = HitLogicTypeType;
		switch (HitLogicTypeType)
		{
		case THitLogicType.IHitLogicActionByHitType:
			_o.HitLogicType.Value = (this.HitLogicType<IHitLogicActionByHitType>().HasValue ? this.HitLogicType<IHitLogicActionByHitType>().Value.UnPack() : null);
			break;
		case THitLogicType.IHitLogicChangeByPartHit:
			_o.HitLogicType.Value = (this.HitLogicType<IHitLogicChangeByPartHit>().HasValue ? this.HitLogicType<IHitLogicChangeByPartHit>().Value.UnPack() : null);
			break;
		case THitLogicType.IHitLogicChangeCountDownState:
			_o.HitLogicType.Value = (this.HitLogicType<IHitLogicChangeCountDownState>().HasValue ? this.HitLogicType<IHitLogicChangeCountDownState>().Value.UnPack() : null);
			break;
		case THitLogicType.IHitLogicChangeLockState:
			_o.HitLogicType.Value = (this.HitLogicType<IHitLogicChangeLockState>().HasValue ? this.HitLogicType<IHitLogicChangeLockState>().Value.UnPack() : null);
			break;
		case THitLogicType.IHitLogicChangeNextAndLockTargetState:
			_o.HitLogicType.Value = (this.HitLogicType<IHitLogicChangeNextAndLockTargetState>().HasValue ? this.HitLogicType<IHitLogicChangeNextAndLockTargetState>().Value.UnPack() : null);
			break;
		case THitLogicType.IHitLogicChangeNextState:
			_o.HitLogicType.Value = (this.HitLogicType<IHitLogicChangeNextState>().HasValue ? this.HitLogicType<IHitLogicChangeNextState>().Value.UnPack() : null);
			break;
		case THitLogicType.IHitLogicChangeTargetState:
			_o.HitLogicType.Value = (this.HitLogicType<IHitLogicChangeTargetState>().HasValue ? this.HitLogicType<IHitLogicChangeTargetState>().Value.UnPack() : null);
			break;
		}
		_o.Patrol = (Patrol.HasValue ? Patrol.Value.UnPack() : null);
		_o.HitCd = HitCd;
		_o.NullMask = NullMask;
	}

	public static Offset<ITargetGearComponent> Pack(FlatBufferBuilder builder, ITargetGearComponentT _o)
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
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		THitBulletType hitBullet_type = ((_o.HitBullet != null) ? _o.HitBullet.Type : THitBulletType.NONE);
		int hitBulletOffset = ((_o.HitBullet != null) ? THitBulletTypeUnion.Pack(builder, _o.HitBullet) : 0);
		Offset<IHitTimeScaleRatio> attackerHitTimeScaleRatioOffset = ((_o.AttackerHitTimeScaleRatio == null) ? default(Offset<IHitTimeScaleRatio>) : IHitTimeScaleRatio.Pack(builder, _o.AttackerHitTimeScaleRatio));
		Offset<IHitTimeScaleRatio> victimHitTimeScaleRatioOffset = ((_o.VictimHitTimeScaleRatio == null) ? default(Offset<IHitTimeScaleRatio>) : IHitTimeScaleRatio.Pack(builder, _o.VictimHitTimeScaleRatio));
		VectorOffset aimPartsOffset = default;
		if (_o.AimParts != null)
		{
			Offset<IAimPart>[] array = new Offset<IAimPart>[_o.AimParts.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IAimPart.Pack(builder, _o.AimParts[i]);
			}
			aimPartsOffset = CreateAimPartsVector(builder, array);
		}
		StringOffset typeOffset = ((_o.Type == null) ? default(StringOffset) : builder.CreateString(_o.Type));
		VectorOffset cycleStatesOffset = default;
		if (_o.CycleStates != null)
		{
			StringOffset[] array2 = new StringOffset[_o.CycleStates.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = builder.CreateString(_o.CycleStates[j]);
			}
			cycleStatesOffset = CreateCycleStatesVector(builder, array2);
		}
		THitLogicType hitLogicType_type = ((_o.HitLogicType != null) ? _o.HitLogicType.Type : THitLogicType.NONE);
		int hitLogicTypeOffset = ((_o.HitLogicType != null) ? THitLogicTypeUnion.Pack(builder, _o.HitLogicType) : 0);
		Offset<ISplineMove> patrolOffset = ((_o.Patrol == null) ? default(Offset<ISplineMove>) : ISplineMove.Pack(builder, _o.Patrol));
		return CreateITargetGearComponent(builder, _o.Disabled, hitBullet_type, hitBulletOffset, attackerHitTimeScaleRatioOffset, victimHitTimeScaleRatioOffset, aimPartsOffset, typeOffset, _o.IsCycle, _o.CycleInterval, cycleStatesOffset, hitLogicType_type, hitLogicTypeOffset, patrolOffset, _o.HitCd, _o.NullMask);
	}
}
