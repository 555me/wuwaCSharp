using System;
using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Match;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDestructibleItem : IFlatbufferObject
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

	public int DurabilityId
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Durability
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public IDurabilityWorn? DurabilityWorn
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IDurabilityWorn).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDurabilityStateConfig? DurabilityStateConfig
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IDurabilityStateConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? HitPoint
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int DestructionActionsLength
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public ISkillDamage? SkillDamage
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return null;
			}
			return default(ISkillDamage).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IElementDamage? ElementDamage
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return null;
			}
			return default(IElementDamage).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IWeaponDamage? WeaponDamage
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return default(IWeaponDamage).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int MatchRoleOptionTypeLength
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int MatchRoleOptionLength
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(38);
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

	public static IDestructibleItem GetRootAsIDestructibleItem(ByteBuffer _bb)
	{
		return GetRootAsIDestructibleItem(_bb, default);
	}

	public static IDestructibleItem GetRootAsIDestructibleItem(ByteBuffer _bb, IDestructibleItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDestructibleItem __assign(int _i, ByteBuffer _bb)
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

	public IActionInfo? DestructionActions(int j)
	{
		int num = __p.__offset(26);
		if (num == 0)
		{
			return null;
		}
		return default(IActionInfo).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TMatchRoleOption MatchRoleOptionType(int j)
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return TMatchRoleOption.NONE;
		}
		return (TMatchRoleOption)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TMatchRoleOption> GetMatchRoleOptionTypeBytes()
	{
		return __p.__vector_as_span<TMatchRoleOption>(34, 1);
	}

	public TMatchRoleOption[] GetMatchRoleOptionTypeArray()
	{
		int num = __p.__offset(34);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TMatchRoleOption[] array = new TMatchRoleOption[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TMatchRoleOption)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? MatchRoleOption<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(36);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public static Offset<IDestructibleItem> CreateIDestructibleItem(FlatBufferBuilder builder, bool Disabled = false, THitBulletType HitBullet_type = THitBulletType.NONE, int HitBulletOffset = 0, Offset<IHitTimeScaleRatio> AttackerHitTimeScaleRatioOffset = default(Offset<IHitTimeScaleRatio>), Offset<IHitTimeScaleRatio> VictimHitTimeScaleRatioOffset = default(Offset<IHitTimeScaleRatio>), VectorOffset AimPartsOffset = default(VectorOffset), int DurabilityId = 0, int Durability = 0, Offset<IDurabilityWorn> DurabilityWornOffset = default(Offset<IDurabilityWorn>), Offset<IDurabilityStateConfig> DurabilityStateConfigOffset = default(Offset<IDurabilityStateConfig>), Offset<IVectorInfo> HitPointOffset = default(Offset<IVectorInfo>), VectorOffset DestructionActionsOffset = default(VectorOffset), Offset<ISkillDamage> SkillDamageOffset = default(Offset<ISkillDamage>), Offset<IElementDamage> ElementDamageOffset = default(Offset<IElementDamage>), Offset<IWeaponDamage> WeaponDamageOffset = default(Offset<IWeaponDamage>), VectorOffset MatchRoleOption_typeOffset = default(VectorOffset), VectorOffset MatchRoleOptionOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(18);
		AddMatchRoleOption(builder, MatchRoleOptionOffset);
		AddMatchRoleOptionType(builder, MatchRoleOption_typeOffset);
		AddWeaponDamage(builder, WeaponDamageOffset);
		AddElementDamage(builder, ElementDamageOffset);
		AddSkillDamage(builder, SkillDamageOffset);
		AddDestructionActions(builder, DestructionActionsOffset);
		AddHitPoint(builder, HitPointOffset);
		AddDurabilityStateConfig(builder, DurabilityStateConfigOffset);
		AddDurabilityWorn(builder, DurabilityWornOffset);
		AddDurability(builder, Durability);
		AddDurabilityId(builder, DurabilityId);
		AddAimParts(builder, AimPartsOffset);
		AddVictimHitTimeScaleRatio(builder, VictimHitTimeScaleRatioOffset);
		AddAttackerHitTimeScaleRatio(builder, AttackerHitTimeScaleRatioOffset);
		AddHitBullet(builder, HitBulletOffset);
		AddNullMask(builder, NullMask);
		AddHitBulletType(builder, HitBullet_type);
		AddDisabled(builder, Disabled);
		return EndIDestructibleItem(builder);
	}

	public static void StartIDestructibleItem(FlatBufferBuilder builder)
	{
		builder.StartTable(18);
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

	public static void AddDurabilityId(FlatBufferBuilder builder, int durabilityId)
	{
		builder.AddInt(6, durabilityId, 0);
	}

	public static void AddDurability(FlatBufferBuilder builder, int durability)
	{
		builder.AddInt(7, durability, 0);
	}

	public static void AddDurabilityWorn(FlatBufferBuilder builder, Offset<IDurabilityWorn> durabilityWornOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, durabilityWornOffset.Value, 0);
	}

	public static void AddDurabilityStateConfig(FlatBufferBuilder builder, Offset<IDurabilityStateConfig> durabilityStateConfigOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, durabilityStateConfigOffset.Value, 0);
	}

	public static void AddHitPoint(FlatBufferBuilder builder, Offset<IVectorInfo> hitPointOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, hitPointOffset.Value, 0);
	}

	public static void AddDestructionActions(FlatBufferBuilder builder, VectorOffset destructionActionsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, destructionActionsOffset.Value, 0);
	}

	public static VectorOffset CreateDestructionActionsVector(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateDestructionActionsVectorBlock(FlatBufferBuilder builder, Offset<IActionInfo>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDestructionActionsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IActionInfo>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IActionInfo>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateDestructionActionsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IActionInfo>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartDestructionActionsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddSkillDamage(FlatBufferBuilder builder, Offset<ISkillDamage> skillDamageOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(12, skillDamageOffset.Value, 0);
	}

	public static void AddElementDamage(FlatBufferBuilder builder, Offset<IElementDamage> elementDamageOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, elementDamageOffset.Value, 0);
	}

	public static void AddWeaponDamage(FlatBufferBuilder builder, Offset<IWeaponDamage> weaponDamageOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, weaponDamageOffset.Value, 0);
	}

	public static void AddMatchRoleOptionType(FlatBufferBuilder builder, VectorOffset matchRoleOptionTypeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, matchRoleOptionTypeOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionTypeVector(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, TMatchRoleOption[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TMatchRoleOption> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TMatchRoleOption>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TMatchRoleOption>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddMatchRoleOption(FlatBufferBuilder builder, VectorOffset matchRoleOptionOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(16, matchRoleOptionOffset.Value, 0);
	}

	public static VectorOffset CreateMatchRoleOptionVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateMatchRoleOptionVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartMatchRoleOptionVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(17, nullMask, (byte)0);
	}

	public static Offset<IDestructibleItem> EndIDestructibleItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDestructibleItem>(builder.EndTable());
	}

	public IDestructibleItemT UnPack()
	{
		IDestructibleItemT destructibleItemT = new IDestructibleItemT();
		UnPackTo(destructibleItemT);
		return destructibleItemT;
	}

	public void UnPackTo(IDestructibleItemT _o)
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
		_o.DurabilityId = DurabilityId;
		_o.Durability = Durability;
		_o.DurabilityWorn = (DurabilityWorn.HasValue ? DurabilityWorn.Value.UnPack() : null);
		_o.DurabilityStateConfig = (DurabilityStateConfig.HasValue ? DurabilityStateConfig.Value.UnPack() : null);
		_o.HitPoint = (HitPoint.HasValue ? HitPoint.Value.UnPack() : null);
		_o.DestructionActions = new List<IActionInfoT>();
		for (int j = 0; j < DestructionActionsLength; j++)
		{
			_o.DestructionActions.Add(DestructionActions(j).HasValue ? DestructionActions(j).Value.UnPack() : null);
		}
		_o.SkillDamage = (SkillDamage.HasValue ? SkillDamage.Value.UnPack() : null);
		_o.ElementDamage = (ElementDamage.HasValue ? ElementDamage.Value.UnPack() : null);
		_o.WeaponDamage = (WeaponDamage.HasValue ? WeaponDamage.Value.UnPack() : null);
		_o.MatchRoleOption = new List<TMatchRoleOptionUnion>();
		for (int k = 0; k < MatchRoleOptionLength; k++)
		{
			TMatchRoleOptionUnion tMatchRoleOptionUnion = new TMatchRoleOptionUnion();
			tMatchRoleOptionUnion.Type = MatchRoleOptionType(k);
			switch (MatchRoleOptionType(k))
			{
			case TMatchRoleOption.IMatchAssistCharacterRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchAssistCharacterRole>(k).HasValue ? this.MatchRoleOption<IMatchAssistCharacterRole>(k).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPhantomRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPhantomRole>(k).HasValue ? this.MatchRoleOption<IMatchPhantomRole>(k).Value.UnPack() : null);
				break;
			case TMatchRoleOption.IMatchPlayerRole:
				tMatchRoleOptionUnion.Value = (this.MatchRoleOption<IMatchPlayerRole>(k).HasValue ? this.MatchRoleOption<IMatchPlayerRole>(k).Value.UnPack() : null);
				break;
			}
			_o.MatchRoleOption.Add(tMatchRoleOptionUnion);
		}
		_o.NullMask = NullMask;
	}

	public static Offset<IDestructibleItem> Pack(FlatBufferBuilder builder, IDestructibleItemT _o)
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
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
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
		Offset<IDurabilityWorn> durabilityWornOffset = ((_o.DurabilityWorn == null) ? default(Offset<IDurabilityWorn>) : IDurabilityWorn.Pack(builder, _o.DurabilityWorn));
		Offset<IDurabilityStateConfig> durabilityStateConfigOffset = ((_o.DurabilityStateConfig == null) ? default(Offset<IDurabilityStateConfig>) : IDurabilityStateConfig.Pack(builder, _o.DurabilityStateConfig));
		Offset<IVectorInfo> hitPointOffset = ((_o.HitPoint == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.HitPoint));
		VectorOffset destructionActionsOffset = default;
		if (_o.DestructionActions != null)
		{
			Offset<IActionInfo>[] array2 = new Offset<IActionInfo>[_o.DestructionActions.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = IActionInfo.Pack(builder, _o.DestructionActions[j]);
			}
			destructionActionsOffset = CreateDestructionActionsVector(builder, array2);
		}
		Offset<ISkillDamage> skillDamageOffset = ((_o.SkillDamage == null) ? default(Offset<ISkillDamage>) : ISkillDamage.Pack(builder, _o.SkillDamage));
		Offset<IElementDamage> elementDamageOffset = ((_o.ElementDamage == null) ? default(Offset<IElementDamage>) : IElementDamage.Pack(builder, _o.ElementDamage));
		Offset<IWeaponDamage> weaponDamageOffset = ((_o.WeaponDamage == null) ? default(Offset<IWeaponDamage>) : IWeaponDamage.Pack(builder, _o.WeaponDamage));
		VectorOffset matchRoleOption_typeOffset = default;
		if (_o.MatchRoleOption != null)
		{
			TMatchRoleOption[] array3 = new TMatchRoleOption[_o.MatchRoleOption.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = _o.MatchRoleOption[k].Type;
			}
			matchRoleOption_typeOffset = CreateMatchRoleOptionTypeVector(builder, array3);
		}
		VectorOffset matchRoleOptionOffset = default;
		if (_o.MatchRoleOption != null)
		{
			int[] array4 = new int[_o.MatchRoleOption.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = TMatchRoleOptionUnion.Pack(builder, _o.MatchRoleOption[l]);
			}
			matchRoleOptionOffset = CreateMatchRoleOptionVector(builder, array4);
		}
		return CreateIDestructibleItem(builder, _o.Disabled, hitBullet_type, hitBulletOffset, attackerHitTimeScaleRatioOffset, victimHitTimeScaleRatioOffset, aimPartsOffset, _o.DurabilityId, _o.Durability, durabilityWornOffset, durabilityStateConfigOffset, hitPointOffset, destructionActionsOffset, skillDamageOffset, elementDamageOffset, weaponDamageOffset, matchRoleOption_typeOffset, matchRoleOptionOffset, _o.NullMask);
	}
}
