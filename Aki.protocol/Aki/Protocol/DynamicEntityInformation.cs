using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DynamicEntityInformation : IMessage<DynamicEntityInformation>, IMessage, IEquatable<DynamicEntityInformation>, IDeepCloneable<DynamicEntityInformation>, IBufferMessage
{
	private static readonly MessageParser<DynamicEntityInformation> _parser = new MessageParser<DynamicEntityInformation>((Func<DynamicEntityInformation>)(() => new DynamicEntityInformation()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private long id_;

	public const int EntityTypeFieldNumber = 2;

	private int entityType_;

	public const int ConfigIdFieldNumber = 3;

	private int configId_;

	public const int PlayerIdFieldNumber = 4;

	private int playerId_;

	public const int OwnerIdFieldNumber = 5;

	private long ownerId_;

	public const int MovementInformationFieldNumber = 6;

	private MovementInformation movementInformation_;

	public const int GameAttributesFieldNumber = 7;

	private static readonly FieldCodec<GameplayAttributeData> _repeated_gameAttributes_codec = FieldCodec.ForMessage<GameplayAttributeData>(58u, GameplayAttributeData.Parser);

	private readonly RepeatedField<GameplayAttributeData> gameAttributes_ = new RepeatedField<GameplayAttributeData>();

	public const int InitAttributeFieldNumber = 8;

	private bool initAttribute_;

	public const int IsVisibleFieldNumber = 9;

	private bool isVisible_;

	public const int AnimationStatesFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_animationStates_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> animationStates_ = new RepeatedField<int>();

	public const int InitGameplayTagFieldNumber = 11;

	private bool initGameplayTag_;

	public const int GameplayTagsFieldNumber = 12;

	private static readonly FieldCodec<GameplayTagData> _repeated_gameplayTags_codec = FieldCodec.ForMessage<GameplayTagData>(98u, GameplayTagData.Parser);

	private readonly RepeatedField<GameplayTagData> gameplayTags_ = new RepeatedField<GameplayTagData>();

	public const int LevelFieldNumber = 13;

	private int level_;

	public const int BlackboardParamsFieldNumber = 14;

	private static readonly FieldCodec<BlackboardParam> _repeated_blackboardParams_codec = FieldCodec.ForMessage<BlackboardParam>(114u, BlackboardParam.Parser);

	private readonly RepeatedField<BlackboardParam> blackboardParams_ = new RepeatedField<BlackboardParam>();

	public const int TagsFieldNumber = 15;

	private static readonly FieldCodec<string> _repeated_tags_codec = FieldCodec.ForString(122u);

	private readonly RepeatedField<string> tags_ = new RepeatedField<string>();

	public const int PrivateTagsFieldNumber = 16;

	private static readonly FieldCodec<PrivateTag> _repeated_privateTags_codec = FieldCodec.ForMessage<PrivateTag>(130u, PrivateTag.Parser);

	private readonly RepeatedField<PrivateTag> privateTags_ = new RepeatedField<PrivateTag>();

	public const int DeathStatusFieldNumber = 17;

	private bool deathStatus_;

	public const int HardnessModeIdFieldNumber = 19;

	private int hardnessModeId_;

	public const int PartLifeInfosFieldNumber = 20;

	private static readonly FieldCodec<PartInformation> _repeated_partLifeInfos_codec = FieldCodec.ForMessage<PartInformation>(162u, PartInformation.Parser);

	private readonly RepeatedField<PartInformation> partLifeInfos_ = new RepeatedField<PartInformation>();

	public const int VisionSkillInfosFieldNumber = 21;

	private static readonly FieldCodec<VisionSkillInformation> _repeated_visionSkillInfos_codec = FieldCodec.ForMessage<VisionSkillInformation>(170u, VisionSkillInformation.Parser);

	private readonly RepeatedField<VisionSkillInformation> visionSkillInfos_ = new RepeatedField<VisionSkillInformation>();

	public const int FightBuffInfosFieldNumber = 22;

	private static readonly FieldCodec<FightBuffInformation> _repeated_fightBuffInfos_codec = FieldCodec.ForMessage<FightBuffInformation>(178u, FightBuffInformation.Parser);

	private readonly RepeatedField<FightBuffInformation> fightBuffInfos_ = new RepeatedField<FightBuffInformation>();

	public const int CreatureGroupFieldNumber = 23;

	private int creatureGroup_;

	public const int ListenInformationFieldNumber = 24;

	private ListenInformation listenInformation_;

	public const int SysBuffInfosFieldNumber = 25;

	private static readonly FieldCodec<SysBuffInformation> _repeated_sysBuffInfos_codec = FieldCodec.ForMessage<SysBuffInformation>(202u, SysBuffInformation.Parser);

	private readonly RepeatedField<SysBuffInformation> sysBuffInfos_ = new RepeatedField<SysBuffInformation>();

	public const int LivingStatusFieldNumber = 26;

	private LivingStatus livingStatus_;

	public const int EntityCommonTagsFieldNumber = 27;

	private static readonly FieldCodec<int> _repeated_entityCommonTags_codec = FieldCodec.ForInt32(218u);

	private readonly RepeatedField<int> entityCommonTags_ = new RepeatedField<int>();

	public const int WeaponConfIdFieldNumber = 28;

	private int weaponConfId_;

	public const int DurabilityValueFieldNumber = 29;

	private int durabilityValue_;

	public const int InitLocationFieldNumber = 30;

	private Vector initLocation_;

	public const int SummonInfoFieldNumber = 31;

	private SummonInfo summonInfo_;

	public const int ComponentPbsFieldNumber = 32;

	private static readonly FieldCodec<EntityComponentPb> _repeated_componentPbs_codec = FieldCodec.ForMessage<EntityComponentPb>(258u, EntityComponentPb.Parser);

	private readonly RepeatedField<EntityComponentPb> componentPbs_ = new RepeatedField<EntityComponentPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DynamicEntityInformation> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityType
	{
		get
		{
			return entityType_;
		}
		set
		{
			entityType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long OwnerId
	{
		get
		{
			return ownerId_;
		}
		set
		{
			ownerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MovementInformation MovementInformation
	{
		get
		{
			return movementInformation_;
		}
		set
		{
			movementInformation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GameplayAttributeData> GameAttributes => gameAttributes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool InitAttribute
	{
		get
		{
			return initAttribute_;
		}
		set
		{
			initAttribute_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsVisible
	{
		get
		{
			return isVisible_;
		}
		set
		{
			isVisible_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> AnimationStates => animationStates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool InitGameplayTag
	{
		get
		{
			return initGameplayTag_;
		}
		set
		{
			initGameplayTag_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GameplayTagData> GameplayTags => gameplayTags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BlackboardParam> BlackboardParams => blackboardParams_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> Tags => tags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PrivateTag> PrivateTags => privateTags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DeathStatus
	{
		get
		{
			return deathStatus_;
		}
		set
		{
			deathStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HardnessModeId
	{
		get
		{
			return hardnessModeId_;
		}
		set
		{
			hardnessModeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PartInformation> PartLifeInfos => partLifeInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<VisionSkillInformation> VisionSkillInfos => visionSkillInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FightBuffInformation> FightBuffInfos => fightBuffInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CreatureGroup
	{
		get
		{
			return creatureGroup_;
		}
		set
		{
			creatureGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListenInformation ListenInformation
	{
		get
		{
			return listenInformation_;
		}
		set
		{
			listenInformation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SysBuffInformation> SysBuffInfos => sysBuffInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivingStatus LivingStatus
	{
		get
		{
			return livingStatus_;
		}
		set
		{
			livingStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> EntityCommonTags => entityCommonTags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeaponConfId
	{
		get
		{
			return weaponConfId_;
		}
		set
		{
			weaponConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DurabilityValue
	{
		get
		{
			return durabilityValue_;
		}
		set
		{
			durabilityValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector InitLocation
	{
		get
		{
			return initLocation_;
		}
		set
		{
			initLocation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonInfo SummonInfo
	{
		get
		{
			return summonInfo_;
		}
		set
		{
			summonInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntityComponentPb> ComponentPbs => componentPbs_;

	public static DynamicEntityInformation Create()
	{
		return new DynamicEntityInformation();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DynamicEntityInformation()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DynamicEntityInformation(DynamicEntityInformation other)
		: this()
	{
		id_ = other.id_;
		entityType_ = other.entityType_;
		configId_ = other.configId_;
		playerId_ = other.playerId_;
		ownerId_ = other.ownerId_;
		movementInformation_ = ((other.movementInformation_ != null) ? other.movementInformation_.Clone() : null);
		gameAttributes_ = other.gameAttributes_.Clone();
		initAttribute_ = other.initAttribute_;
		isVisible_ = other.isVisible_;
		animationStates_ = other.animationStates_.Clone();
		initGameplayTag_ = other.initGameplayTag_;
		gameplayTags_ = other.gameplayTags_.Clone();
		level_ = other.level_;
		blackboardParams_ = other.blackboardParams_.Clone();
		tags_ = other.tags_.Clone();
		privateTags_ = other.privateTags_.Clone();
		deathStatus_ = other.deathStatus_;
		hardnessModeId_ = other.hardnessModeId_;
		partLifeInfos_ = other.partLifeInfos_.Clone();
		visionSkillInfos_ = other.visionSkillInfos_.Clone();
		fightBuffInfos_ = other.fightBuffInfos_.Clone();
		creatureGroup_ = other.creatureGroup_;
		listenInformation_ = ((other.listenInformation_ != null) ? other.listenInformation_.Clone() : null);
		sysBuffInfos_ = other.sysBuffInfos_.Clone();
		livingStatus_ = other.livingStatus_;
		entityCommonTags_ = other.entityCommonTags_.Clone();
		weaponConfId_ = other.weaponConfId_;
		durabilityValue_ = other.durabilityValue_;
		initLocation_ = ((other.initLocation_ != null) ? other.initLocation_.Clone() : null);
		summonInfo_ = ((other.summonInfo_ != null) ? other.summonInfo_.Clone() : null);
		componentPbs_ = other.componentPbs_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DynamicEntityInformation Clone()
	{
		return new DynamicEntityInformation(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DynamicEntityInformation);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DynamicEntityInformation other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (EntityType != other.EntityType)
		{
			return false;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (OwnerId != other.OwnerId)
		{
			return false;
		}
		if (!object.Equals(MovementInformation, other.MovementInformation))
		{
			return false;
		}
		if (!gameAttributes_.Equals(other.gameAttributes_))
		{
			return false;
		}
		if (InitAttribute != other.InitAttribute)
		{
			return false;
		}
		if (IsVisible != other.IsVisible)
		{
			return false;
		}
		if (!animationStates_.Equals(other.animationStates_))
		{
			return false;
		}
		if (InitGameplayTag != other.InitGameplayTag)
		{
			return false;
		}
		if (!gameplayTags_.Equals(other.gameplayTags_))
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (!blackboardParams_.Equals(other.blackboardParams_))
		{
			return false;
		}
		if (!tags_.Equals(other.tags_))
		{
			return false;
		}
		if (!privateTags_.Equals(other.privateTags_))
		{
			return false;
		}
		if (DeathStatus != other.DeathStatus)
		{
			return false;
		}
		if (HardnessModeId != other.HardnessModeId)
		{
			return false;
		}
		if (!partLifeInfos_.Equals(other.partLifeInfos_))
		{
			return false;
		}
		if (!visionSkillInfos_.Equals(other.visionSkillInfos_))
		{
			return false;
		}
		if (!fightBuffInfos_.Equals(other.fightBuffInfos_))
		{
			return false;
		}
		if (CreatureGroup != other.CreatureGroup)
		{
			return false;
		}
		if (!object.Equals(ListenInformation, other.ListenInformation))
		{
			return false;
		}
		if (!sysBuffInfos_.Equals(other.sysBuffInfos_))
		{
			return false;
		}
		if (LivingStatus != other.LivingStatus)
		{
			return false;
		}
		if (!entityCommonTags_.Equals(other.entityCommonTags_))
		{
			return false;
		}
		if (WeaponConfId != other.WeaponConfId)
		{
			return false;
		}
		if (DurabilityValue != other.DurabilityValue)
		{
			return false;
		}
		if (!object.Equals(InitLocation, other.InitLocation))
		{
			return false;
		}
		if (!object.Equals(SummonInfo, other.SummonInfo))
		{
			return false;
		}
		if (!componentPbs_.Equals(other.componentPbs_))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (EntityType != 0)
		{
			num ^= EntityType.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (OwnerId != 0L)
		{
			num ^= OwnerId.GetHashCode();
		}
		if (movementInformation_ != null)
		{
			num ^= MovementInformation.GetHashCode();
		}
		num ^= ((object)gameAttributes_).GetHashCode();
		if (InitAttribute)
		{
			num ^= InitAttribute.GetHashCode();
		}
		if (IsVisible)
		{
			num ^= IsVisible.GetHashCode();
		}
		num ^= ((object)animationStates_).GetHashCode();
		if (InitGameplayTag)
		{
			num ^= InitGameplayTag.GetHashCode();
		}
		num ^= ((object)gameplayTags_).GetHashCode();
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= ((object)blackboardParams_).GetHashCode();
		num ^= ((object)tags_).GetHashCode();
		num ^= ((object)privateTags_).GetHashCode();
		if (DeathStatus)
		{
			num ^= DeathStatus.GetHashCode();
		}
		if (HardnessModeId != 0)
		{
			num ^= HardnessModeId.GetHashCode();
		}
		num ^= ((object)partLifeInfos_).GetHashCode();
		num ^= ((object)visionSkillInfos_).GetHashCode();
		num ^= ((object)fightBuffInfos_).GetHashCode();
		if (CreatureGroup != 0)
		{
			num ^= CreatureGroup.GetHashCode();
		}
		if (listenInformation_ != null)
		{
			num ^= ListenInformation.GetHashCode();
		}
		num ^= ((object)sysBuffInfos_).GetHashCode();
		if (LivingStatus != LivingStatus.Alive)
		{
			num ^= LivingStatus.GetHashCode();
		}
		num ^= ((object)entityCommonTags_).GetHashCode();
		if (WeaponConfId != 0)
		{
			num ^= WeaponConfId.GetHashCode();
		}
		if (DurabilityValue != 0)
		{
			num ^= DurabilityValue.GetHashCode();
		}
		if (initLocation_ != null)
		{
			num ^= InitLocation.GetHashCode();
		}
		if (summonInfo_ != null)
		{
			num ^= SummonInfo.GetHashCode();
		}
		num ^= ((object)componentPbs_).GetHashCode();
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (Id != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(Id);
		}
		if (EntityType != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(EntityType);
		}
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ConfigId);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(PlayerId);
		}
		if (OwnerId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(OwnerId);
		}
		if (movementInformation_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)MovementInformation);
		}
		gameAttributes_.WriteTo(ref output, _repeated_gameAttributes_codec);
		if (InitAttribute)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(InitAttribute);
		}
		if (IsVisible)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsVisible);
		}
		animationStates_.WriteTo(ref output, _repeated_animationStates_codec);
		if (InitGameplayTag)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(InitGameplayTag);
		}
		gameplayTags_.WriteTo(ref output, _repeated_gameplayTags_codec);
		if (Level != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Level);
		}
		blackboardParams_.WriteTo(ref output, _repeated_blackboardParams_codec);
		tags_.WriteTo(ref output, _repeated_tags_codec);
		privateTags_.WriteTo(ref output, _repeated_privateTags_codec);
		if (DeathStatus)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteBool(DeathStatus);
		}
		if (HardnessModeId != 0)
		{
			output.WriteRawTag((byte)152, (byte)1);
			output.WriteInt32(HardnessModeId);
		}
		partLifeInfos_.WriteTo(ref output, _repeated_partLifeInfos_codec);
		visionSkillInfos_.WriteTo(ref output, _repeated_visionSkillInfos_codec);
		fightBuffInfos_.WriteTo(ref output, _repeated_fightBuffInfos_codec);
		if (CreatureGroup != 0)
		{
			output.WriteRawTag((byte)184, (byte)1);
			output.WriteInt32(CreatureGroup);
		}
		if (listenInformation_ != null)
		{
			output.WriteRawTag((byte)194, (byte)1);
			output.WriteMessage((IMessage)(object)ListenInformation);
		}
		sysBuffInfos_.WriteTo(ref output, _repeated_sysBuffInfos_codec);
		if (LivingStatus != LivingStatus.Alive)
		{
			output.WriteRawTag((byte)208, (byte)1);
			output.WriteEnum((int)LivingStatus);
		}
		entityCommonTags_.WriteTo(ref output, _repeated_entityCommonTags_codec);
		if (WeaponConfId != 0)
		{
			output.WriteRawTag((byte)224, (byte)1);
			output.WriteInt32(WeaponConfId);
		}
		if (DurabilityValue != 0)
		{
			output.WriteRawTag((byte)232, (byte)1);
			output.WriteInt32(DurabilityValue);
		}
		if (initLocation_ != null)
		{
			output.WriteRawTag((byte)242, (byte)1);
			output.WriteMessage((IMessage)(object)InitLocation);
		}
		if (summonInfo_ != null)
		{
			output.WriteRawTag((byte)250, (byte)1);
			output.WriteMessage((IMessage)(object)SummonInfo);
		}
		componentPbs_.WriteTo(ref output, _repeated_componentPbs_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		if (EntityType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityType);
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (OwnerId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OwnerId);
		}
		if (movementInformation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MovementInformation);
		}
		num += gameAttributes_.CalculateSize(_repeated_gameAttributes_codec);
		if (InitAttribute)
		{
			num += 2;
		}
		if (IsVisible)
		{
			num += 2;
		}
		num += animationStates_.CalculateSize(_repeated_animationStates_codec);
		if (InitGameplayTag)
		{
			num += 2;
		}
		num += gameplayTags_.CalculateSize(_repeated_gameplayTags_codec);
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += blackboardParams_.CalculateSize(_repeated_blackboardParams_codec);
		num += tags_.CalculateSize(_repeated_tags_codec);
		num += privateTags_.CalculateSize(_repeated_privateTags_codec);
		if (DeathStatus)
		{
			num += 3;
		}
		if (HardnessModeId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(HardnessModeId);
		}
		num += partLifeInfos_.CalculateSize(_repeated_partLifeInfos_codec);
		num += visionSkillInfos_.CalculateSize(_repeated_visionSkillInfos_codec);
		num += fightBuffInfos_.CalculateSize(_repeated_fightBuffInfos_codec);
		if (CreatureGroup != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CreatureGroup);
		}
		if (listenInformation_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ListenInformation);
		}
		num += sysBuffInfos_.CalculateSize(_repeated_sysBuffInfos_codec);
		if (LivingStatus != LivingStatus.Alive)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)LivingStatus);
		}
		num += entityCommonTags_.CalculateSize(_repeated_entityCommonTags_codec);
		if (WeaponConfId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(WeaponConfId);
		}
		if (DurabilityValue != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DurabilityValue);
		}
		if (initLocation_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)InitLocation);
		}
		if (summonInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SummonInfo);
		}
		num += componentPbs_.CalculateSize(_repeated_componentPbs_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DynamicEntityInformation other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0L)
		{
			Id = other.Id;
		}
		if (other.EntityType != 0)
		{
			EntityType = other.EntityType;
		}
		if (other.ConfigId != 0)
		{
			ConfigId = other.ConfigId;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.OwnerId != 0L)
		{
			OwnerId = other.OwnerId;
		}
		if (other.movementInformation_ != null)
		{
			if (movementInformation_ == null)
			{
				MovementInformation = new MovementInformation();
			}
			MovementInformation.MergeFrom(other.MovementInformation);
		}
		gameAttributes_.Add((IEnumerable<GameplayAttributeData>)other.gameAttributes_);
		if (other.InitAttribute)
		{
			InitAttribute = other.InitAttribute;
		}
		if (other.IsVisible)
		{
			IsVisible = other.IsVisible;
		}
		animationStates_.Add((IEnumerable<int>)other.animationStates_);
		if (other.InitGameplayTag)
		{
			InitGameplayTag = other.InitGameplayTag;
		}
		gameplayTags_.Add((IEnumerable<GameplayTagData>)other.gameplayTags_);
		if (other.Level != 0)
		{
			Level = other.Level;
		}
		blackboardParams_.Add((IEnumerable<BlackboardParam>)other.blackboardParams_);
		tags_.Add((IEnumerable<string>)other.tags_);
		privateTags_.Add((IEnumerable<PrivateTag>)other.privateTags_);
		if (other.DeathStatus)
		{
			DeathStatus = other.DeathStatus;
		}
		if (other.HardnessModeId != 0)
		{
			HardnessModeId = other.HardnessModeId;
		}
		partLifeInfos_.Add((IEnumerable<PartInformation>)other.partLifeInfos_);
		visionSkillInfos_.Add((IEnumerable<VisionSkillInformation>)other.visionSkillInfos_);
		fightBuffInfos_.Add((IEnumerable<FightBuffInformation>)other.fightBuffInfos_);
		if (other.CreatureGroup != 0)
		{
			CreatureGroup = other.CreatureGroup;
		}
		if (other.listenInformation_ != null)
		{
			if (listenInformation_ == null)
			{
				ListenInformation = new ListenInformation();
			}
			ListenInformation.MergeFrom(other.ListenInformation);
		}
		sysBuffInfos_.Add((IEnumerable<SysBuffInformation>)other.sysBuffInfos_);
		if (other.LivingStatus != LivingStatus.Alive)
		{
			LivingStatus = other.LivingStatus;
		}
		entityCommonTags_.Add((IEnumerable<int>)other.entityCommonTags_);
		if (other.WeaponConfId != 0)
		{
			WeaponConfId = other.WeaponConfId;
		}
		if (other.DurabilityValue != 0)
		{
			DurabilityValue = other.DurabilityValue;
		}
		if (other.initLocation_ != null)
		{
			if (initLocation_ == null)
			{
				InitLocation = new Vector();
			}
			InitLocation.MergeFrom(other.InitLocation);
		}
		if (other.summonInfo_ != null)
		{
			if (summonInfo_ == null)
			{
				SummonInfo = new SummonInfo();
			}
			SummonInfo.MergeFrom(other.SummonInfo);
		}
		componentPbs_.Add((IEnumerable<EntityComponentPb>)other.componentPbs_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				Id = input.ReadInt64();
				break;
			case 16u:
				EntityType = input.ReadInt32();
				break;
			case 24u:
				ConfigId = input.ReadInt32();
				break;
			case 32u:
				PlayerId = input.ReadInt32();
				break;
			case 40u:
				OwnerId = input.ReadInt64();
				break;
			case 50u:
				if (movementInformation_ == null)
				{
					MovementInformation = new MovementInformation();
				}
				input.ReadMessage((IMessage)(object)MovementInformation);
				break;
			case 58u:
				gameAttributes_.AddEntriesFrom(ref input, _repeated_gameAttributes_codec);
				break;
			case 64u:
				InitAttribute = input.ReadBool();
				break;
			case 72u:
				IsVisible = input.ReadBool();
				break;
			case 80u:
			case 82u:
				animationStates_.AddEntriesFrom(ref input, _repeated_animationStates_codec);
				break;
			case 88u:
				InitGameplayTag = input.ReadBool();
				break;
			case 98u:
				gameplayTags_.AddEntriesFrom(ref input, _repeated_gameplayTags_codec);
				break;
			case 104u:
				Level = input.ReadInt32();
				break;
			case 114u:
				blackboardParams_.AddEntriesFrom(ref input, _repeated_blackboardParams_codec);
				break;
			case 122u:
				tags_.AddEntriesFrom(ref input, _repeated_tags_codec);
				break;
			case 130u:
				privateTags_.AddEntriesFrom(ref input, _repeated_privateTags_codec);
				break;
			case 136u:
				DeathStatus = input.ReadBool();
				break;
			case 152u:
				HardnessModeId = input.ReadInt32();
				break;
			case 162u:
				partLifeInfos_.AddEntriesFrom(ref input, _repeated_partLifeInfos_codec);
				break;
			case 170u:
				visionSkillInfos_.AddEntriesFrom(ref input, _repeated_visionSkillInfos_codec);
				break;
			case 178u:
				fightBuffInfos_.AddEntriesFrom(ref input, _repeated_fightBuffInfos_codec);
				break;
			case 184u:
				CreatureGroup = input.ReadInt32();
				break;
			case 194u:
				if (listenInformation_ == null)
				{
					ListenInformation = new ListenInformation();
				}
				input.ReadMessage((IMessage)(object)ListenInformation);
				break;
			case 202u:
				sysBuffInfos_.AddEntriesFrom(ref input, _repeated_sysBuffInfos_codec);
				break;
			case 208u:
				LivingStatus = (LivingStatus)input.ReadEnum();
				break;
			case 216u:
			case 218u:
				entityCommonTags_.AddEntriesFrom(ref input, _repeated_entityCommonTags_codec);
				break;
			case 224u:
				WeaponConfId = input.ReadInt32();
				break;
			case 232u:
				DurabilityValue = input.ReadInt32();
				break;
			case 242u:
				if (initLocation_ == null)
				{
					InitLocation = new Vector();
				}
				input.ReadMessage((IMessage)(object)InitLocation);
				break;
			case 250u:
				if (summonInfo_ == null)
				{
					SummonInfo = new SummonInfo();
				}
				input.ReadMessage((IMessage)(object)SummonInfo);
				break;
			case 258u:
				componentPbs_.AddEntriesFrom(ref input, _repeated_componentPbs_codec);
				break;
			}
		}
	}
}
