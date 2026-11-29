using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IProgressBarControlComponent : IFlatbufferObject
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

	public TProgressBarControl ControlType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return TProgressBarControl.NONE;
			}
			return (TProgressBarControl)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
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

	public static IProgressBarControlComponent GetRootAsIProgressBarControlComponent(ByteBuffer _bb)
	{
		return GetRootAsIProgressBarControlComponent(_bb, default);
	}

	public static IProgressBarControlComponent GetRootAsIProgressBarControlComponent(ByteBuffer _bb, IProgressBarControlComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProgressBarControlComponent __assign(int _i, ByteBuffer _bb)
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

	public TTable? Control<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICaptureStrategicPoint ControlAsICaptureStrategicPoint()
	{
		return this.Control<ICaptureStrategicPoint>().Value;
	}

	public ICaptureStrategicPoint2 ControlAsICaptureStrategicPoint2()
	{
		return this.Control<ICaptureStrategicPoint2>().Value;
	}

	public IChargingDevice ControlAsIChargingDevice()
	{
		return this.Control<IChargingDevice>().Value;
	}

	public IMatchTargetChargingDevice ControlAsIMatchTargetChargingDevice()
	{
		return this.Control<IMatchTargetChargingDevice>().Value;
	}

	public ITimedStrikeDevice ControlAsITimedStrikeDevice()
	{
		return this.Control<ITimedStrikeDevice>().Value;
	}

	public static Offset<IProgressBarControlComponent> CreateIProgressBarControlComponent(FlatBufferBuilder builder, bool Disabled = false, THitBulletType HitBullet_type = THitBulletType.NONE, int HitBulletOffset = 0, Offset<IHitTimeScaleRatio> AttackerHitTimeScaleRatioOffset = default(Offset<IHitTimeScaleRatio>), Offset<IHitTimeScaleRatio> VictimHitTimeScaleRatioOffset = default(Offset<IHitTimeScaleRatio>), VectorOffset AimPartsOffset = default(VectorOffset), TProgressBarControl Control_type = TProgressBarControl.NONE, int ControlOffset = 0, byte NullMask = 0)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddControl(builder, ControlOffset);
		AddAimParts(builder, AimPartsOffset);
		AddVictimHitTimeScaleRatio(builder, VictimHitTimeScaleRatioOffset);
		AddAttackerHitTimeScaleRatio(builder, AttackerHitTimeScaleRatioOffset);
		AddHitBullet(builder, HitBulletOffset);
		AddNullMask(builder, NullMask);
		AddControlType(builder, Control_type);
		AddHitBulletType(builder, HitBullet_type);
		AddDisabled(builder, Disabled);
		return EndIProgressBarControlComponent(builder);
	}

	public static void StartIProgressBarControlComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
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

	public static void AddControlType(FlatBufferBuilder builder, TProgressBarControl controlType)
	{
		builder.AddByte(6, (byte)controlType, (byte)0);
	}

	public static void AddControl(FlatBufferBuilder builder, int controlOffset)
	{
		builder.AddOffset(7, controlOffset, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<IProgressBarControlComponent> EndIProgressBarControlComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProgressBarControlComponent>(builder.EndTable());
	}

	public IProgressBarControlComponentT UnPack()
	{
		IProgressBarControlComponentT progressBarControlComponentT = new IProgressBarControlComponentT();
		UnPackTo(progressBarControlComponentT);
		return progressBarControlComponentT;
	}

	public void UnPackTo(IProgressBarControlComponentT _o)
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
		_o.Control = new TProgressBarControlUnion();
		_o.Control.Type = ControlType;
		switch (ControlType)
		{
		case TProgressBarControl.ICaptureStrategicPoint:
			_o.Control.Value = (this.Control<ICaptureStrategicPoint>().HasValue ? this.Control<ICaptureStrategicPoint>().Value.UnPack() : null);
			break;
		case TProgressBarControl.ICaptureStrategicPoint2:
			_o.Control.Value = (this.Control<ICaptureStrategicPoint2>().HasValue ? this.Control<ICaptureStrategicPoint2>().Value.UnPack() : null);
			break;
		case TProgressBarControl.IChargingDevice:
			_o.Control.Value = (this.Control<IChargingDevice>().HasValue ? this.Control<IChargingDevice>().Value.UnPack() : null);
			break;
		case TProgressBarControl.IMatchTargetChargingDevice:
			_o.Control.Value = (this.Control<IMatchTargetChargingDevice>().HasValue ? this.Control<IMatchTargetChargingDevice>().Value.UnPack() : null);
			break;
		case TProgressBarControl.ITimedStrikeDevice:
			_o.Control.Value = (this.Control<ITimedStrikeDevice>().HasValue ? this.Control<ITimedStrikeDevice>().Value.UnPack() : null);
			break;
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IProgressBarControlComponent> Pack(FlatBufferBuilder builder, IProgressBarControlComponentT _o)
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
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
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
		TProgressBarControl control_type = ((_o.Control != null) ? _o.Control.Type : TProgressBarControl.NONE);
		int controlOffset = ((_o.Control != null) ? TProgressBarControlUnion.Pack(builder, _o.Control) : 0);
		return CreateIProgressBarControlComponent(builder, _o.Disabled, hitBullet_type, hitBulletOffset, attackerHitTimeScaleRatioOffset, victimHitTimeScaleRatioOffset, aimPartsOffset, control_type, controlOffset, _o.NullMask);
	}
}
