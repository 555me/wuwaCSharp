using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Aki.Protocol.Ai;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityBattleInfoResponse)]
public sealed class EntityBattleInfoResponse : IMessage<EntityBattleInfoResponse>, IMessage, IEquatable<EntityBattleInfoResponse>, IDeepCloneable<EntityBattleInfoResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 11;

	private long entityId_;

	public const int ErrorCodeFieldNumber = 10;

	private ErrorCode errorCode_;

	public const int FightBuffComponentPbFieldNumber = 7;

	private FightBuffComponentPb fightBuffComponentPb_;

	public const int EntityBattleTagInfoFieldNumber = 1;

	private static readonly FieldCodec<EntityBattleTagInfo> _repeated_entityBattleTagInfo_codec = FieldCodec.ForMessage<EntityBattleTagInfo>(10u, Aki.Protocol.EntityBattleTagInfo.Parser);

	private readonly RepeatedField<EntityBattleTagInfo> entityBattleTagInfo_ = new RepeatedField<EntityBattleTagInfo>();

	public const int AttributesFieldNumber = 9;

	private static readonly FieldCodec<GameplayAttributeData> _repeated_attributes_codec = FieldCodec.ForMessage<GameplayAttributeData>(74u, GameplayAttributeData.Parser);

	private readonly RepeatedField<GameplayAttributeData> attributes_ = new RepeatedField<GameplayAttributeData>();

	public const int FormationAttrsFieldNumber = 6;

	private static readonly FieldCodec<FormationAttr> _repeated_formationAttrs_codec = FieldCodec.ForMessage<FormationAttr>(50u, FormationAttr.Parser);

	private readonly RepeatedField<FormationAttr> formationAttrs_ = new RepeatedField<FormationAttr>();

	public const int PartComponentPbFieldNumber = 15;

	private PartComponentPb partComponentPb_;

	public const int HateListFieldNumber = 13;

	private static readonly FieldCodec<AiHateEntity> _repeated_hateList_codec = FieldCodec.ForMessage<AiHateEntity>(106u, AiHateEntity.Parser);

	private readonly RepeatedField<AiHateEntity> hateList_ = new RepeatedField<AiHateEntity>();

	public const int ShieldComponentPbFieldNumber = 14;

	private ShieldComponentPb shieldComponentPb_;

	public const int PlayerTagInfosFieldNumber = 2;

	private static readonly FieldCodec<EntityBattleTagInfo> _repeated_playerTagInfos_codec = FieldCodec.ForMessage<EntityBattleTagInfo>(18u, Aki.Protocol.EntityBattleTagInfo.Parser);

	private readonly RepeatedField<EntityBattleTagInfo> playerTagInfos_ = new RepeatedField<EntityBattleTagInfo>();

	public const int EntityPassiveSkillInfoFieldNumber = 8;

	private string entityPassiveSkillInfo_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FightBuffComponentPb FightBuffComponentPb
	{
		get
		{
			return fightBuffComponentPb_;
		}
		set
		{
			fightBuffComponentPb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntityBattleTagInfo> EntityBattleTagInfo => entityBattleTagInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GameplayAttributeData> Attributes => attributes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FormationAttr> FormationAttrs => formationAttrs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PartComponentPb PartComponentPb
	{
		get
		{
			return partComponentPb_;
		}
		set
		{
			partComponentPb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AiHateEntity> HateList => hateList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShieldComponentPb ShieldComponentPb
	{
		get
		{
			return shieldComponentPb_;
		}
		set
		{
			shieldComponentPb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EntityBattleTagInfo> PlayerTagInfos => playerTagInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string EntityPassiveSkillInfo
	{
		get
		{
			return entityPassiveSkillInfo_;
		}
		set
		{
			entityPassiveSkillInfo_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static EntityBattleInfoResponse Create()
	{
		return new EntityBattleInfoResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityBattleInfoResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityBattleInfoResponse(EntityBattleInfoResponse other)
		: this()
	{
		entityId_ = other.entityId_;
		errorCode_ = other.errorCode_;
		fightBuffComponentPb_ = ((other.fightBuffComponentPb_ != null) ? other.fightBuffComponentPb_.Clone() : null);
		entityBattleTagInfo_ = other.entityBattleTagInfo_.Clone();
		attributes_ = other.attributes_.Clone();
		formationAttrs_ = other.formationAttrs_.Clone();
		partComponentPb_ = ((other.partComponentPb_ != null) ? other.partComponentPb_.Clone() : null);
		hateList_ = other.hateList_.Clone();
		shieldComponentPb_ = ((other.shieldComponentPb_ != null) ? other.shieldComponentPb_.Clone() : null);
		playerTagInfos_ = other.playerTagInfos_.Clone();
		entityPassiveSkillInfo_ = other.entityPassiveSkillInfo_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityBattleInfoResponse Clone()
	{
		return new EntityBattleInfoResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityBattleInfoResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityBattleInfoResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!object.Equals(FightBuffComponentPb, other.FightBuffComponentPb))
		{
			return false;
		}
		if (!entityBattleTagInfo_.Equals(other.entityBattleTagInfo_))
		{
			return false;
		}
		if (!attributes_.Equals(other.attributes_))
		{
			return false;
		}
		if (!formationAttrs_.Equals(other.formationAttrs_))
		{
			return false;
		}
		if (!object.Equals(PartComponentPb, other.PartComponentPb))
		{
			return false;
		}
		if (!hateList_.Equals(other.hateList_))
		{
			return false;
		}
		if (!object.Equals(ShieldComponentPb, other.ShieldComponentPb))
		{
			return false;
		}
		if (!playerTagInfos_.Equals(other.playerTagInfos_))
		{
			return false;
		}
		if (EntityPassiveSkillInfo != other.EntityPassiveSkillInfo)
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (fightBuffComponentPb_ != null)
		{
			num ^= FightBuffComponentPb.GetHashCode();
		}
		num ^= ((object)entityBattleTagInfo_).GetHashCode();
		num ^= ((object)attributes_).GetHashCode();
		num ^= ((object)formationAttrs_).GetHashCode();
		if (partComponentPb_ != null)
		{
			num ^= PartComponentPb.GetHashCode();
		}
		num ^= ((object)hateList_).GetHashCode();
		if (shieldComponentPb_ != null)
		{
			num ^= ShieldComponentPb.GetHashCode();
		}
		num ^= ((object)playerTagInfos_).GetHashCode();
		if (EntityPassiveSkillInfo.Length != 0)
		{
			num ^= EntityPassiveSkillInfo.GetHashCode();
		}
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
		entityBattleTagInfo_.WriteTo(ref output, _repeated_entityBattleTagInfo_codec);
		playerTagInfos_.WriteTo(ref output, _repeated_playerTagInfos_codec);
		formationAttrs_.WriteTo(ref output, _repeated_formationAttrs_codec);
		if (fightBuffComponentPb_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)FightBuffComponentPb);
		}
		if (EntityPassiveSkillInfo.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(EntityPassiveSkillInfo);
		}
		attributes_.WriteTo(ref output, _repeated_attributes_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)ErrorCode);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(EntityId);
		}
		hateList_.WriteTo(ref output, _repeated_hateList_codec);
		if (shieldComponentPb_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)ShieldComponentPb);
		}
		if (partComponentPb_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)PartComponentPb);
		}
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (fightBuffComponentPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FightBuffComponentPb);
		}
		num += entityBattleTagInfo_.CalculateSize(_repeated_entityBattleTagInfo_codec);
		num += attributes_.CalculateSize(_repeated_attributes_codec);
		num += formationAttrs_.CalculateSize(_repeated_formationAttrs_codec);
		if (partComponentPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PartComponentPb);
		}
		num += hateList_.CalculateSize(_repeated_hateList_codec);
		if (shieldComponentPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ShieldComponentPb);
		}
		num += playerTagInfos_.CalculateSize(_repeated_playerTagInfos_codec);
		if (EntityPassiveSkillInfo.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EntityPassiveSkillInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityBattleInfoResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.fightBuffComponentPb_ != null)
		{
			if (fightBuffComponentPb_ == null)
			{
				FightBuffComponentPb = new FightBuffComponentPb();
			}
			FightBuffComponentPb.MergeFrom(other.FightBuffComponentPb);
		}
		entityBattleTagInfo_.Add((IEnumerable<EntityBattleTagInfo>)other.entityBattleTagInfo_);
		attributes_.Add((IEnumerable<GameplayAttributeData>)other.attributes_);
		formationAttrs_.Add((IEnumerable<FormationAttr>)other.formationAttrs_);
		if (other.partComponentPb_ != null)
		{
			if (partComponentPb_ == null)
			{
				PartComponentPb = new PartComponentPb();
			}
			PartComponentPb.MergeFrom(other.PartComponentPb);
		}
		hateList_.Add((IEnumerable<AiHateEntity>)other.hateList_);
		if (other.shieldComponentPb_ != null)
		{
			if (shieldComponentPb_ == null)
			{
				ShieldComponentPb = new ShieldComponentPb();
			}
			ShieldComponentPb.MergeFrom(other.ShieldComponentPb);
		}
		playerTagInfos_.Add((IEnumerable<EntityBattleTagInfo>)other.playerTagInfos_);
		if (other.EntityPassiveSkillInfo.Length != 0)
		{
			EntityPassiveSkillInfo = other.EntityPassiveSkillInfo;
		}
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
			case 10u:
				entityBattleTagInfo_.AddEntriesFrom(ref input, _repeated_entityBattleTagInfo_codec);
				break;
			case 18u:
				playerTagInfos_.AddEntriesFrom(ref input, _repeated_playerTagInfos_codec);
				break;
			case 50u:
				formationAttrs_.AddEntriesFrom(ref input, _repeated_formationAttrs_codec);
				break;
			case 58u:
				if (fightBuffComponentPb_ == null)
				{
					FightBuffComponentPb = new FightBuffComponentPb();
				}
				input.ReadMessage((IMessage)(object)FightBuffComponentPb);
				break;
			case 66u:
				EntityPassiveSkillInfo = input.ReadString();
				break;
			case 74u:
				attributes_.AddEntriesFrom(ref input, _repeated_attributes_codec);
				break;
			case 80u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 88u:
				EntityId = input.ReadInt64();
				break;
			case 106u:
				hateList_.AddEntriesFrom(ref input, _repeated_hateList_codec);
				break;
			case 114u:
				if (shieldComponentPb_ == null)
				{
					ShieldComponentPb = new ShieldComponentPb();
				}
				input.ReadMessage((IMessage)(object)ShieldComponentPb);
				break;
			case 122u:
				if (partComponentPb_ == null)
				{
					PartComponentPb = new PartComponentPb();
				}
				input.ReadMessage((IMessage)(object)PartComponentPb);
				break;
			}
		}
	}
}
