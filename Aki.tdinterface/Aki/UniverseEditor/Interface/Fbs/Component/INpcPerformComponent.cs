using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct INpcPerformComponent : IFlatbufferObject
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

	public IBaseRoleNpcPerform? SpecialNpcPerformConfig
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IBaseRoleNpcPerform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsStare
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public INpcHitShow? NpcHitShow
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(INpcHitShow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsShowStrike
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public INpcBumpShow? NpcBumpShow
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(INpcBumpShow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public INpcAwakeShow? ShowOnAwake
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(INpcAwakeShow).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TNpcStandbyShowOption ShowOnStandbyType
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return TNpcStandbyShowOption.NONE;
			}
			return (TNpcStandbyShowOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public INpcPerformOnInteract? ShowOnInteract
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(INpcPerformOnInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int ConditionalShowOnInteractsLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TNpcUiInteractOption ShowOnUiInteractType
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return TNpcUiInteractOption.NONE;
			}
			return (TNpcUiInteractOption)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ShowOnRideInVehicleTypeLength
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ShowOnRideInVehicleLength
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public INpcPerformOnMonsterCloseby? NpcMonsterClosePerform
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return default(INpcPerformOnMonsterCloseby).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public INpcPerformState? NpcPerformState
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return null;
			}
			return default(INpcPerformState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public INpcDeathInteract? DeathInteract
	{
		get
		{
			int num = __p.__offset(38);
			if (num == 0)
			{
				return null;
			}
			return default(INpcDeathInteract).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool FixedPosition
	{
		get
		{
			int num = __p.__offset(40);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public string DefaultAbpState
	{
		get
		{
			int num = __p.__offset(42);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int DefaultFaceExpressionId
	{
		get
		{
			int num = __p.__offset(44);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public INpcDefaultPerform? DefaultPerform
	{
		get
		{
			int num = __p.__offset(46);
			if (num == 0)
			{
				return null;
			}
			return default(INpcDefaultPerform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int NpcSpecialMarksTypeLength
	{
		get
		{
			int num = __p.__offset(48);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int NpcSpecialMarksLength
	{
		get
		{
			int num = __p.__offset(50);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ExtraMovementAbilitiesLength
	{
		get
		{
			int num = __p.__offset(52);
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
			int num = __p.__offset(54);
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

	public static INpcPerformComponent GetRootAsINpcPerformComponent(ByteBuffer _bb)
	{
		return GetRootAsINpcPerformComponent(_bb, default);
	}

	public static INpcPerformComponent GetRootAsINpcPerformComponent(ByteBuffer _bb, INpcPerformComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcPerformComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ShowOnStandby<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(20);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INpcStandbyShowFinitely ShowOnStandbyAsINpcStandbyShowFinitely()
	{
		return this.ShowOnStandby<INpcStandbyShowFinitely>().Value;
	}

	public INpcStandbyShowLooply ShowOnStandbyAsINpcStandbyShowLooply()
	{
		return this.ShowOnStandby<INpcStandbyShowLooply>().Value;
	}

	public INpcStandbySit ShowOnStandbyAsINpcStandbySit()
	{
		return this.ShowOnStandby<INpcStandbySit>().Value;
	}

	public IConditionalNpcPerformOnInteract? ConditionalShowOnInteracts(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(IConditionalNpcPerformOnInteract).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? ShowOnUiInteract<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(28);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INpcUiInteractOnAntiqueShop ShowOnUiInteractAsINpcUiInteractOnAntiqueShop()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnAntiqueShop>().Value;
	}

	public INpcUiInteractOnChengXiaoShanShop ShowOnUiInteractAsINpcUiInteractOnChengXiaoShanShop()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnChengXiaoShanShop>().Value;
	}

	public INpcUiInteractOnDollGrabDelivery ShowOnUiInteractAsINpcUiInteractOnDollGrabDelivery()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnDollGrabDelivery>().Value;
	}

	public INpcUiInteractOnGramophone ShowOnUiInteractAsINpcUiInteractOnGramophone()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnGramophone>().Value;
	}

	public INpcUiInteractOnHandInItem ShowOnUiInteractAsINpcUiInteractOnHandInItem()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnHandInItem>().Value;
	}

	public INpcUiInteractOnShop ShowOnUiInteractAsINpcUiInteractOnShop()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnShop>().Value;
	}

	public INpcUiInteractOnShopNew ShowOnUiInteractAsINpcUiInteractOnShopNew()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnShopNew>().Value;
	}

	public INpcUiInteractOnSoundBox3 ShowOnUiInteractAsINpcUiInteractOnSoundBox3()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnSoundBox3>().Value;
	}

	public INpcUiInteractOnSoundBox35 ShowOnUiInteractAsINpcUiInteractOnSoundBox35()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnSoundBox35>().Value;
	}

	public INpcUiInteractOnSunSpirit ShowOnUiInteractAsINpcUiInteractOnSunSpirit()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnSunSpirit>().Value;
	}

	public INpcUiInteractOnVillageInfr ShowOnUiInteractAsINpcUiInteractOnVillageInfr()
	{
		return this.ShowOnUiInteract<INpcUiInteractOnVillageInfr>().Value;
	}

	public TNpcRideInVehiclePerformType ShowOnRideInVehicleType(int j)
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return TNpcRideInVehiclePerformType.NONE;
		}
		return (TNpcRideInVehiclePerformType)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TNpcRideInVehiclePerformType> GetShowOnRideInVehicleTypeBytes()
	{
		return __p.__vector_as_span<TNpcRideInVehiclePerformType>(30, 1);
	}

	public TNpcRideInVehiclePerformType[] GetShowOnRideInVehicleTypeArray()
	{
		int num = __p.__offset(30);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TNpcRideInVehiclePerformType[] array = new TNpcRideInVehiclePerformType[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TNpcRideInVehiclePerformType)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? ShowOnRideInVehicle<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(32);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public Span<byte> GetDefaultAbpStateBytes()
	{
		return __p.__vector_as_span<byte>(42, 1);
	}

	public byte[] GetDefaultAbpStateArray()
	{
		return __p.__vector_as_array<byte>(42);
	}

	public TNpcSpecialMark NpcSpecialMarksType(int j)
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return TNpcSpecialMark.NONE;
		}
		return (TNpcSpecialMark)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<TNpcSpecialMark> GetNpcSpecialMarksTypeBytes()
	{
		return __p.__vector_as_span<TNpcSpecialMark>(48, 1);
	}

	public TNpcSpecialMark[] GetNpcSpecialMarksTypeArray()
	{
		int num = __p.__offset(48);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		TNpcSpecialMark[] array = new TNpcSpecialMark[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (TNpcSpecialMark)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public TTable? NpcSpecialMarks<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(50);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public EExtraMovementAbility ExtraMovementAbilities(int j)
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return EExtraMovementAbility.Diving;
		}
		return (EExtraMovementAbility)__p.bb.Get(__p.__vector(num) + j);
	}

	public Span<EExtraMovementAbility> GetExtraMovementAbilitiesBytes()
	{
		return __p.__vector_as_span<EExtraMovementAbility>(52, 1);
	}

	public EExtraMovementAbility[] GetExtraMovementAbilitiesArray()
	{
		int num = __p.__offset(52);
		if (num == 0)
		{
			return null;
		}
		int num2 = __p.__vector(num);
		int num3 = __p.__vector_len(num);
		EExtraMovementAbility[] array = new EExtraMovementAbility[num3];
		for (int i = 0; i < num3; i++)
		{
			array[i] = (EExtraMovementAbility)__p.bb.Get(num2 + i);
		}
		return array;
	}

	public static Offset<INpcPerformComponent> CreateINpcPerformComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IBaseRoleNpcPerform> SpecialNpcPerformConfigOffset = default(Offset<IBaseRoleNpcPerform>), bool IsStare = false, Offset<INpcHitShow> NpcHitShowOffset = default(Offset<INpcHitShow>), bool IsShowStrike = false, Offset<INpcBumpShow> NpcBumpShowOffset = default(Offset<INpcBumpShow>), Offset<INpcAwakeShow> ShowOnAwakeOffset = default(Offset<INpcAwakeShow>), TNpcStandbyShowOption ShowOnStandby_type = TNpcStandbyShowOption.NONE, int ShowOnStandbyOffset = 0, Offset<INpcPerformOnInteract> ShowOnInteractOffset = default(Offset<INpcPerformOnInteract>), VectorOffset ConditionalShowOnInteractsOffset = default(VectorOffset), TNpcUiInteractOption ShowOnUiInteract_type = TNpcUiInteractOption.NONE, int ShowOnUiInteractOffset = 0, VectorOffset ShowOnRideInVehicle_typeOffset = default(VectorOffset), VectorOffset ShowOnRideInVehicleOffset = default(VectorOffset), Offset<INpcPerformOnMonsterCloseby> NpcMonsterClosePerformOffset = default(Offset<INpcPerformOnMonsterCloseby>), Offset<INpcPerformState> NpcPerformStateOffset = default(Offset<INpcPerformState>), Offset<INpcDeathInteract> DeathInteractOffset = default(Offset<INpcDeathInteract>), bool FixedPosition = false, StringOffset DefaultAbpStateOffset = default(StringOffset), int DefaultFaceExpressionId = 0, Offset<INpcDefaultPerform> DefaultPerformOffset = default(Offset<INpcDefaultPerform>), VectorOffset NpcSpecialMarks_typeOffset = default(VectorOffset), VectorOffset NpcSpecialMarksOffset = default(VectorOffset), VectorOffset ExtraMovementAbilitiesOffset = default(VectorOffset), byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(26);
		AddExtraMovementAbilities(builder, ExtraMovementAbilitiesOffset);
		AddNpcSpecialMarks(builder, NpcSpecialMarksOffset);
		AddNpcSpecialMarksType(builder, NpcSpecialMarks_typeOffset);
		AddDefaultPerform(builder, DefaultPerformOffset);
		AddDefaultFaceExpressionId(builder, DefaultFaceExpressionId);
		AddDefaultAbpState(builder, DefaultAbpStateOffset);
		AddDeathInteract(builder, DeathInteractOffset);
		AddNpcPerformState(builder, NpcPerformStateOffset);
		AddNpcMonsterClosePerform(builder, NpcMonsterClosePerformOffset);
		AddShowOnRideInVehicle(builder, ShowOnRideInVehicleOffset);
		AddShowOnRideInVehicleType(builder, ShowOnRideInVehicle_typeOffset);
		AddShowOnUiInteract(builder, ShowOnUiInteractOffset);
		AddConditionalShowOnInteracts(builder, ConditionalShowOnInteractsOffset);
		AddShowOnInteract(builder, ShowOnInteractOffset);
		AddShowOnStandby(builder, ShowOnStandbyOffset);
		AddShowOnAwake(builder, ShowOnAwakeOffset);
		AddNpcBumpShow(builder, NpcBumpShowOffset);
		AddNpcHitShow(builder, NpcHitShowOffset);
		AddSpecialNpcPerformConfig(builder, SpecialNpcPerformConfigOffset);
		AddNullMask(builder, NullMask);
		AddFixedPosition(builder, FixedPosition);
		AddShowOnUiInteractType(builder, ShowOnUiInteract_type);
		AddShowOnStandbyType(builder, ShowOnStandby_type);
		AddIsShowStrike(builder, IsShowStrike);
		AddIsStare(builder, IsStare);
		AddDisabled(builder, Disabled);
		return EndINpcPerformComponent(builder);
	}

	public static void StartINpcPerformComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(26);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddSpecialNpcPerformConfig(FlatBufferBuilder builder, Offset<IBaseRoleNpcPerform> specialNpcPerformConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, specialNpcPerformConfigOffset.Value, 0);
	}

	public static void AddIsStare(FlatBufferBuilder builder, bool isStare)
	{
		builder.AddBool(2, isStare, false);
	}

	public static void AddNpcHitShow(FlatBufferBuilder builder, Offset<INpcHitShow> npcHitShowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, npcHitShowOffset.Value, 0);
	}

	public static void AddIsShowStrike(FlatBufferBuilder builder, bool isShowStrike)
	{
		builder.AddBool(4, isShowStrike, false);
	}

	public static void AddNpcBumpShow(FlatBufferBuilder builder, Offset<INpcBumpShow> npcBumpShowOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, npcBumpShowOffset.Value, 0);
	}

	public static void AddShowOnAwake(FlatBufferBuilder builder, Offset<INpcAwakeShow> showOnAwakeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, showOnAwakeOffset.Value, 0);
	}

	public static void AddShowOnStandbyType(FlatBufferBuilder builder, TNpcStandbyShowOption showOnStandbyType)
	{
		builder.AddByte(7, (byte)showOnStandbyType, (byte)0);
	}

	public static void AddShowOnStandby(FlatBufferBuilder builder, int showOnStandbyOffset)
	{
		builder.AddOffset(8, showOnStandbyOffset, 0);
	}

	public static void AddShowOnInteract(FlatBufferBuilder builder, Offset<INpcPerformOnInteract> showOnInteractOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, showOnInteractOffset.Value, 0);
	}

	public static void AddConditionalShowOnInteracts(FlatBufferBuilder builder, VectorOffset conditionalShowOnInteractsOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, conditionalShowOnInteractsOffset.Value, 0);
	}

	public static VectorOffset CreateConditionalShowOnInteractsVector(FlatBufferBuilder builder, Offset<IConditionalNpcPerformOnInteract>[] data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num].Value);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionalShowOnInteractsVectorBlock(FlatBufferBuilder builder, Offset<IConditionalNpcPerformOnInteract>[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<Offset<IConditionalNpcPerformOnInteract>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionalShowOnInteractsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<IConditionalNpcPerformOnInteract>> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<Offset<IConditionalNpcPerformOnInteract>>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateConditionalShowOnInteractsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<Offset<IConditionalNpcPerformOnInteract>>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartConditionalShowOnInteractsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddShowOnUiInteractType(FlatBufferBuilder builder, TNpcUiInteractOption showOnUiInteractType)
	{
		builder.AddByte(11, (byte)showOnUiInteractType, (byte)0);
	}

	public static void AddShowOnUiInteract(FlatBufferBuilder builder, int showOnUiInteractOffset)
	{
		builder.AddOffset(12, showOnUiInteractOffset, 0);
	}

	public static void AddShowOnRideInVehicleType(FlatBufferBuilder builder, VectorOffset showOnRideInVehicleTypeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(13, showOnRideInVehicleTypeOffset.Value, 0);
	}

	public static VectorOffset CreateShowOnRideInVehicleTypeVector(FlatBufferBuilder builder, TNpcRideInVehiclePerformType[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateShowOnRideInVehicleTypeVectorBlock(FlatBufferBuilder builder, TNpcRideInVehiclePerformType[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TNpcRideInVehiclePerformType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShowOnRideInVehicleTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TNpcRideInVehiclePerformType> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TNpcRideInVehiclePerformType>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShowOnRideInVehicleTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TNpcRideInVehiclePerformType>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartShowOnRideInVehicleTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddShowOnRideInVehicle(FlatBufferBuilder builder, VectorOffset showOnRideInVehicleOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, showOnRideInVehicleOffset.Value, 0);
	}

	public static VectorOffset CreateShowOnRideInVehicleVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateShowOnRideInVehicleVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShowOnRideInVehicleVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateShowOnRideInVehicleVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartShowOnRideInVehicleVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddNpcMonsterClosePerform(FlatBufferBuilder builder, Offset<INpcPerformOnMonsterCloseby> npcMonsterClosePerformOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, npcMonsterClosePerformOffset.Value, 0);
	}

	public static void AddNpcPerformState(FlatBufferBuilder builder, Offset<INpcPerformState> npcPerformStateOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(16, npcPerformStateOffset.Value, 0);
	}

	public static void AddDeathInteract(FlatBufferBuilder builder, Offset<INpcDeathInteract> deathInteractOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(17, deathInteractOffset.Value, 0);
	}

	public static void AddFixedPosition(FlatBufferBuilder builder, bool fixedPosition)
	{
		builder.AddBool(18, fixedPosition, false);
	}

	public static void AddDefaultAbpState(FlatBufferBuilder builder, StringOffset defaultAbpStateOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(19, defaultAbpStateOffset.Value, 0);
	}

	public static void AddDefaultFaceExpressionId(FlatBufferBuilder builder, int defaultFaceExpressionId)
	{
		builder.AddInt(20, defaultFaceExpressionId, 0);
	}

	public static void AddDefaultPerform(FlatBufferBuilder builder, Offset<INpcDefaultPerform> defaultPerformOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(21, defaultPerformOffset.Value, 0);
	}

	public static void AddNpcSpecialMarksType(FlatBufferBuilder builder, VectorOffset npcSpecialMarksTypeOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(22, npcSpecialMarksTypeOffset.Value, 0);
	}

	public static VectorOffset CreateNpcSpecialMarksTypeVector(FlatBufferBuilder builder, TNpcSpecialMark[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcSpecialMarksTypeVectorBlock(FlatBufferBuilder builder, TNpcSpecialMark[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<TNpcSpecialMark>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcSpecialMarksTypeVectorBlock(FlatBufferBuilder builder, ArraySegment<TNpcSpecialMark> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<TNpcSpecialMark>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcSpecialMarksTypeVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<TNpcSpecialMark>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNpcSpecialMarksTypeVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddNpcSpecialMarks(FlatBufferBuilder builder, VectorOffset npcSpecialMarksOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(23, npcSpecialMarksOffset.Value, 0);
	}

	public static VectorOffset CreateNpcSpecialMarksVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddOffset(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcSpecialMarksVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcSpecialMarksVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateNpcSpecialMarksVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartNpcSpecialMarksVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddExtraMovementAbilities(FlatBufferBuilder builder, VectorOffset extraMovementAbilitiesOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(24, extraMovementAbilitiesOffset.Value, 0);
	}

	public static VectorOffset CreateExtraMovementAbilitiesVector(FlatBufferBuilder builder, EExtraMovementAbility[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddByte((byte)data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreateExtraMovementAbilitiesVectorBlock(FlatBufferBuilder builder, EExtraMovementAbility[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Length, 1);
		builder.Add<EExtraMovementAbility>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExtraMovementAbilitiesVectorBlock(FlatBufferBuilder builder, ArraySegment<EExtraMovementAbility> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, data.Count, 1);
		builder.Add<EExtraMovementAbility>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreateExtraMovementAbilitiesVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<EExtraMovementAbility>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartExtraMovementAbilitiesVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(1, numElems, 1);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(25, nullMask, (byte)0);
	}

	public static Offset<INpcPerformComponent> EndINpcPerformComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INpcPerformComponent>(builder.EndTable());
	}

	public INpcPerformComponentT UnPack()
	{
		INpcPerformComponentT npcPerformComponentT = new INpcPerformComponentT();
		UnPackTo(npcPerformComponentT);
		return npcPerformComponentT;
	}

	public void UnPackTo(INpcPerformComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.SpecialNpcPerformConfig = (SpecialNpcPerformConfig.HasValue ? SpecialNpcPerformConfig.Value.UnPack() : null);
		_o.IsStare = IsStare;
		_o.NpcHitShow = (NpcHitShow.HasValue ? NpcHitShow.Value.UnPack() : null);
		_o.IsShowStrike = IsShowStrike;
		_o.NpcBumpShow = (NpcBumpShow.HasValue ? NpcBumpShow.Value.UnPack() : null);
		_o.ShowOnAwake = (ShowOnAwake.HasValue ? ShowOnAwake.Value.UnPack() : null);
		_o.ShowOnStandby = new TNpcStandbyShowOptionUnion();
		_o.ShowOnStandby.Type = ShowOnStandbyType;
		switch (ShowOnStandbyType)
		{
		case TNpcStandbyShowOption.INpcStandbyShowFinitely:
			_o.ShowOnStandby.Value = (this.ShowOnStandby<INpcStandbyShowFinitely>().HasValue ? this.ShowOnStandby<INpcStandbyShowFinitely>().Value.UnPack() : null);
			break;
		case TNpcStandbyShowOption.INpcStandbyShowLooply:
			_o.ShowOnStandby.Value = (this.ShowOnStandby<INpcStandbyShowLooply>().HasValue ? this.ShowOnStandby<INpcStandbyShowLooply>().Value.UnPack() : null);
			break;
		case TNpcStandbyShowOption.INpcStandbySit:
			_o.ShowOnStandby.Value = (this.ShowOnStandby<INpcStandbySit>().HasValue ? this.ShowOnStandby<INpcStandbySit>().Value.UnPack() : null);
			break;
		}
		_o.ShowOnInteract = (ShowOnInteract.HasValue ? ShowOnInteract.Value.UnPack() : null);
		_o.ConditionalShowOnInteracts = new List<IConditionalNpcPerformOnInteractT>();
		for (int i = 0; i < ConditionalShowOnInteractsLength; i++)
		{
			_o.ConditionalShowOnInteracts.Add(ConditionalShowOnInteracts(i).HasValue ? ConditionalShowOnInteracts(i).Value.UnPack() : null);
		}
		_o.ShowOnUiInteract = new TNpcUiInteractOptionUnion();
		_o.ShowOnUiInteract.Type = ShowOnUiInteractType;
		switch (ShowOnUiInteractType)
		{
		case TNpcUiInteractOption.INpcUiInteractOnAntiqueShop:
			_o.ShowOnUiInteract.Value = (this.ShowOnUiInteract<INpcUiInteractOnAntiqueShop>().HasValue ? this.ShowOnUiInteract<INpcUiInteractOnAntiqueShop>().Value.UnPack() : null);
			break;
		case TNpcUiInteractOption.INpcUiInteractOnChengXiaoShanShop:
			_o.ShowOnUiInteract.Value = (this.ShowOnUiInteract<INpcUiInteractOnChengXiaoShanShop>().HasValue ? this.ShowOnUiInteract<INpcUiInteractOnChengXiaoShanShop>().Value.UnPack() : null);
			break;
		case TNpcUiInteractOption.INpcUiInteractOnDollGrabDelivery:
			_o.ShowOnUiInteract.Value = (this.ShowOnUiInteract<INpcUiInteractOnDollGrabDelivery>().HasValue ? this.ShowOnUiInteract<INpcUiInteractOnDollGrabDelivery>().Value.UnPack() : null);
			break;
		case TNpcUiInteractOption.INpcUiInteractOnGramophone:
			_o.ShowOnUiInteract.Value = (this.ShowOnUiInteract<INpcUiInteractOnGramophone>().HasValue ? this.ShowOnUiInteract<INpcUiInteractOnGramophone>().Value.UnPack() : null);
			break;
		case TNpcUiInteractOption.INpcUiInteractOnHandInItem:
			_o.ShowOnUiInteract.Value = (this.ShowOnUiInteract<INpcUiInteractOnHandInItem>().HasValue ? this.ShowOnUiInteract<INpcUiInteractOnHandInItem>().Value.UnPack() : null);
			break;
		case TNpcUiInteractOption.INpcUiInteractOnShop:
			_o.ShowOnUiInteract.Value = (this.ShowOnUiInteract<INpcUiInteractOnShop>().HasValue ? this.ShowOnUiInteract<INpcUiInteractOnShop>().Value.UnPack() : null);
			break;
		case TNpcUiInteractOption.INpcUiInteractOnShopNew:
			_o.ShowOnUiInteract.Value = (this.ShowOnUiInteract<INpcUiInteractOnShopNew>().HasValue ? this.ShowOnUiInteract<INpcUiInteractOnShopNew>().Value.UnPack() : null);
			break;
		case TNpcUiInteractOption.INpcUiInteractOnSoundBox3:
			_o.ShowOnUiInteract.Value = (this.ShowOnUiInteract<INpcUiInteractOnSoundBox3>().HasValue ? this.ShowOnUiInteract<INpcUiInteractOnSoundBox3>().Value.UnPack() : null);
			break;
		case TNpcUiInteractOption.INpcUiInteractOnSoundBox35:
			_o.ShowOnUiInteract.Value = (this.ShowOnUiInteract<INpcUiInteractOnSoundBox35>().HasValue ? this.ShowOnUiInteract<INpcUiInteractOnSoundBox35>().Value.UnPack() : null);
			break;
		case TNpcUiInteractOption.INpcUiInteractOnSunSpirit:
			_o.ShowOnUiInteract.Value = (this.ShowOnUiInteract<INpcUiInteractOnSunSpirit>().HasValue ? this.ShowOnUiInteract<INpcUiInteractOnSunSpirit>().Value.UnPack() : null);
			break;
		case TNpcUiInteractOption.INpcUiInteractOnVillageInfr:
			_o.ShowOnUiInteract.Value = (this.ShowOnUiInteract<INpcUiInteractOnVillageInfr>().HasValue ? this.ShowOnUiInteract<INpcUiInteractOnVillageInfr>().Value.UnPack() : null);
			break;
		}
		_o.ShowOnRideInVehicle = new List<TNpcRideInVehiclePerformTypeUnion>();
		for (int j = 0; j < ShowOnRideInVehicleLength; j++)
		{
			TNpcRideInVehiclePerformTypeUnion tNpcRideInVehiclePerformTypeUnion = new TNpcRideInVehiclePerformTypeUnion();
			tNpcRideInVehiclePerformTypeUnion.Type = ShowOnRideInVehicleType(j);
			switch (ShowOnRideInVehicleType(j))
			{
			case TNpcRideInVehiclePerformType.ICyberpunkShareEmptyVehiclePerform:
				tNpcRideInVehiclePerformTypeUnion.Value = (this.ShowOnRideInVehicle<ICyberpunkShareEmptyVehiclePerform>(j).HasValue ? this.ShowOnRideInVehicle<ICyberpunkShareEmptyVehiclePerform>(j).Value.UnPack() : null);
				break;
			case TNpcRideInVehiclePerformType.INpcRideInAutoGongduolaPerform:
				tNpcRideInVehiclePerformTypeUnion.Value = (this.ShowOnRideInVehicle<INpcRideInAutoGongduolaPerform>(j).HasValue ? this.ShowOnRideInVehicle<INpcRideInAutoGongduolaPerform>(j).Value.UnPack() : null);
				break;
			case TNpcRideInVehiclePerformType.INpcRideInGongduolaPerform:
				tNpcRideInVehiclePerformTypeUnion.Value = (this.ShowOnRideInVehicle<INpcRideInGongduolaPerform>(j).HasValue ? this.ShowOnRideInVehicle<INpcRideInGongduolaPerform>(j).Value.UnPack() : null);
				break;
			case TNpcRideInVehiclePerformType.IWoodenOxenAndFlowingHorsesPerform:
				tNpcRideInVehiclePerformTypeUnion.Value = (this.ShowOnRideInVehicle<IWoodenOxenAndFlowingHorsesPerform>(j).HasValue ? this.ShowOnRideInVehicle<IWoodenOxenAndFlowingHorsesPerform>(j).Value.UnPack() : null);
				break;
			}
			_o.ShowOnRideInVehicle.Add(tNpcRideInVehiclePerformTypeUnion);
		}
		_o.NpcMonsterClosePerform = (NpcMonsterClosePerform.HasValue ? NpcMonsterClosePerform.Value.UnPack() : null);
		_o.NpcPerformState = (NpcPerformState.HasValue ? NpcPerformState.Value.UnPack() : null);
		_o.DeathInteract = (DeathInteract.HasValue ? DeathInteract.Value.UnPack() : null);
		_o.FixedPosition = FixedPosition;
		_o.DefaultAbpState = DefaultAbpState;
		_o.DefaultFaceExpressionId = DefaultFaceExpressionId;
		_o.DefaultPerform = (DefaultPerform.HasValue ? DefaultPerform.Value.UnPack() : null);
		_o.NpcSpecialMarks = new List<TNpcSpecialMarkUnion>();
		for (int k = 0; k < NpcSpecialMarksLength; k++)
		{
			TNpcSpecialMarkUnion tNpcSpecialMarkUnion = new TNpcSpecialMarkUnion();
			tNpcSpecialMarkUnion.Type = NpcSpecialMarksType(k);
			switch (NpcSpecialMarksType(k))
			{
			case TNpcSpecialMark.INpcSpecialMarkIgnoreCameraHideNpc:
				tNpcSpecialMarkUnion.Value = (this.NpcSpecialMarks<INpcSpecialMarkIgnoreCameraHideNpc>(k).HasValue ? this.NpcSpecialMarks<INpcSpecialMarkIgnoreCameraHideNpc>(k).Value.UnPack() : null);
				break;
			case TNpcSpecialMark.INpcSpecialMarkTrafficLight:
				tNpcSpecialMarkUnion.Value = (this.NpcSpecialMarks<INpcSpecialMarkTrafficLight>(k).HasValue ? this.NpcSpecialMarks<INpcSpecialMarkTrafficLight>(k).Value.UnPack() : null);
				break;
			case TNpcSpecialMark.INpcSpecialMarkTriggerBlueprintFootprintEvent:
				tNpcSpecialMarkUnion.Value = (this.NpcSpecialMarks<INpcSpecialMarkTriggerBlueprintFootprintEvent>(k).HasValue ? this.NpcSpecialMarks<INpcSpecialMarkTriggerBlueprintFootprintEvent>(k).Value.UnPack() : null);
				break;
			}
			_o.NpcSpecialMarks.Add(tNpcSpecialMarkUnion);
		}
		_o.ExtraMovementAbilities = new List<EExtraMovementAbility>();
		for (int l = 0; l < ExtraMovementAbilitiesLength; l++)
		{
			_o.ExtraMovementAbilities.Add(ExtraMovementAbilities(l));
		}
		_o.NullMask = NullMask;
	}

	public static Offset<INpcPerformComponent> Pack(FlatBufferBuilder builder, INpcPerformComponentT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IBaseRoleNpcPerform> specialNpcPerformConfigOffset = ((_o.SpecialNpcPerformConfig == null) ? default(Offset<IBaseRoleNpcPerform>) : IBaseRoleNpcPerform.Pack(builder, _o.SpecialNpcPerformConfig));
		Offset<INpcHitShow> npcHitShowOffset = ((_o.NpcHitShow == null) ? default(Offset<INpcHitShow>) : INpcHitShow.Pack(builder, _o.NpcHitShow));
		Offset<INpcBumpShow> npcBumpShowOffset = ((_o.NpcBumpShow == null) ? default(Offset<INpcBumpShow>) : INpcBumpShow.Pack(builder, _o.NpcBumpShow));
		Offset<INpcAwakeShow> showOnAwakeOffset = ((_o.ShowOnAwake == null) ? default(Offset<INpcAwakeShow>) : INpcAwakeShow.Pack(builder, _o.ShowOnAwake));
		TNpcStandbyShowOption showOnStandby_type = ((_o.ShowOnStandby != null) ? _o.ShowOnStandby.Type : TNpcStandbyShowOption.NONE);
		int showOnStandbyOffset = ((_o.ShowOnStandby != null) ? TNpcStandbyShowOptionUnion.Pack(builder, _o.ShowOnStandby) : 0);
		Offset<INpcPerformOnInteract> showOnInteractOffset = ((_o.ShowOnInteract == null) ? default(Offset<INpcPerformOnInteract>) : INpcPerformOnInteract.Pack(builder, _o.ShowOnInteract));
		VectorOffset conditionalShowOnInteractsOffset = default;
		if (_o.ConditionalShowOnInteracts != null)
		{
			Offset<IConditionalNpcPerformOnInteract>[] array = new Offset<IConditionalNpcPerformOnInteract>[_o.ConditionalShowOnInteracts.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = IConditionalNpcPerformOnInteract.Pack(builder, _o.ConditionalShowOnInteracts[i]);
			}
			conditionalShowOnInteractsOffset = CreateConditionalShowOnInteractsVector(builder, array);
		}
		TNpcUiInteractOption showOnUiInteract_type = ((_o.ShowOnUiInteract != null) ? _o.ShowOnUiInteract.Type : TNpcUiInteractOption.NONE);
		int showOnUiInteractOffset = ((_o.ShowOnUiInteract != null) ? TNpcUiInteractOptionUnion.Pack(builder, _o.ShowOnUiInteract) : 0);
		VectorOffset showOnRideInVehicle_typeOffset = default;
		if (_o.ShowOnRideInVehicle != null)
		{
			TNpcRideInVehiclePerformType[] array2 = new TNpcRideInVehiclePerformType[_o.ShowOnRideInVehicle.Count];
			for (int j = 0; j < array2.Length; j++)
			{
				array2[j] = _o.ShowOnRideInVehicle[j].Type;
			}
			showOnRideInVehicle_typeOffset = CreateShowOnRideInVehicleTypeVector(builder, array2);
		}
		VectorOffset showOnRideInVehicleOffset = default;
		if (_o.ShowOnRideInVehicle != null)
		{
			int[] array3 = new int[_o.ShowOnRideInVehicle.Count];
			for (int k = 0; k < array3.Length; k++)
			{
				array3[k] = TNpcRideInVehiclePerformTypeUnion.Pack(builder, _o.ShowOnRideInVehicle[k]);
			}
			showOnRideInVehicleOffset = CreateShowOnRideInVehicleVector(builder, array3);
		}
		Offset<INpcPerformOnMonsterCloseby> npcMonsterClosePerformOffset = ((_o.NpcMonsterClosePerform == null) ? default(Offset<INpcPerformOnMonsterCloseby>) : INpcPerformOnMonsterCloseby.Pack(builder, _o.NpcMonsterClosePerform));
		Offset<INpcPerformState> npcPerformStateOffset = ((_o.NpcPerformState == null) ? default(Offset<INpcPerformState>) : INpcPerformState.Pack(builder, _o.NpcPerformState));
		Offset<INpcDeathInteract> deathInteractOffset = ((_o.DeathInteract == null) ? default(Offset<INpcDeathInteract>) : INpcDeathInteract.Pack(builder, _o.DeathInteract));
		StringOffset defaultAbpStateOffset = ((_o.DefaultAbpState == null) ? default(StringOffset) : builder.CreateString(_o.DefaultAbpState));
		Offset<INpcDefaultPerform> defaultPerformOffset = ((_o.DefaultPerform == null) ? default(Offset<INpcDefaultPerform>) : INpcDefaultPerform.Pack(builder, _o.DefaultPerform));
		VectorOffset npcSpecialMarks_typeOffset = default;
		if (_o.NpcSpecialMarks != null)
		{
			TNpcSpecialMark[] array4 = new TNpcSpecialMark[_o.NpcSpecialMarks.Count];
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l] = _o.NpcSpecialMarks[l].Type;
			}
			npcSpecialMarks_typeOffset = CreateNpcSpecialMarksTypeVector(builder, array4);
		}
		VectorOffset npcSpecialMarksOffset = default;
		if (_o.NpcSpecialMarks != null)
		{
			int[] array5 = new int[_o.NpcSpecialMarks.Count];
			for (int m = 0; m < array5.Length; m++)
			{
				array5[m] = TNpcSpecialMarkUnion.Pack(builder, _o.NpcSpecialMarks[m]);
			}
			npcSpecialMarksOffset = CreateNpcSpecialMarksVector(builder, array5);
		}
		VectorOffset extraMovementAbilitiesOffset = default;
		if (_o.ExtraMovementAbilities != null)
		{
			EExtraMovementAbility[] data = _o.ExtraMovementAbilities.ToArray();
			extraMovementAbilitiesOffset = CreateExtraMovementAbilitiesVector(builder, data);
		}
		return CreateINpcPerformComponent(builder, _o.Disabled, specialNpcPerformConfigOffset, _o.IsStare, npcHitShowOffset, _o.IsShowStrike, npcBumpShowOffset, showOnAwakeOffset, showOnStandby_type, showOnStandbyOffset, showOnInteractOffset, conditionalShowOnInteractsOffset, showOnUiInteract_type, showOnUiInteractOffset, showOnRideInVehicle_typeOffset, showOnRideInVehicleOffset, npcMonsterClosePerformOffset, npcPerformStateOffset, deathInteractOffset, _o.FixedPosition, defaultAbpStateOffset, _o.DefaultFaceExpressionId, defaultPerformOffset, npcSpecialMarks_typeOffset, npcSpecialMarksOffset, extraMovementAbilitiesOffset, _o.NullMask);
	}
}
