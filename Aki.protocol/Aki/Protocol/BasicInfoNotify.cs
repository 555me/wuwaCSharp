using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BasicInfoNotify)]
public sealed class BasicInfoNotify : IMessage<BasicInfoNotify>, IMessage, IEquatable<BasicInfoNotify>, IDeepCloneable<BasicInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 4;

	private int id_;

	public const int AttributesFieldNumber = 9;

	private static readonly FieldCodec<PlayerAttr> _repeated_attributes_codec = FieldCodec.ForMessage<PlayerAttr>(74u, PlayerAttr.Parser);

	private readonly RepeatedField<PlayerAttr> attributes_ = new RepeatedField<PlayerAttr>();

	public const int MingSuGenInfosFieldNumber = 15;

	private static readonly FieldCodec<MingSuGenInfo> _repeated_mingSuGenInfos_codec = FieldCodec.ForMessage<MingSuGenInfo>(122u, MingSuGenInfo.Parser);

	private readonly RepeatedField<MingSuGenInfo> mingSuGenInfos_ = new RepeatedField<MingSuGenInfo>();

	public const int DragonPoolInfosFieldNumber = 6;

	private static readonly FieldCodec<DragonPoolInfo> _repeated_dragonPoolInfos_codec = FieldCodec.ForMessage<DragonPoolInfo>(50u, DragonPoolInfo.Parser);

	private readonly RepeatedField<DragonPoolInfo> dragonPoolInfos_ = new RepeatedField<DragonPoolInfo>();

	public const int RoleShowListFieldNumber = 11;

	private static readonly FieldCodec<RoleShowEntry> _repeated_roleShowList_codec = FieldCodec.ForMessage<RoleShowEntry>(90u, RoleShowEntry.Parser);

	private readonly RepeatedField<RoleShowEntry> roleShowList_ = new RepeatedField<RoleShowEntry>();

	public const int CurCardIdFieldNumber = 2;

	private int curCardId_;

	public const int BirthdayFieldNumber = 7;

	private int birthday_;

	public const int CardUnlockListFieldNumber = 8;

	private static readonly FieldCodec<CardShowEntry> _repeated_cardUnlockList_codec = FieldCodec.ForMessage<CardShowEntry>(66u, CardShowEntry.Parser);

	private readonly RepeatedField<CardShowEntry> cardUnlockList_ = new RepeatedField<CardShowEntry>();

	public const int RandomSeedFieldNumber = 12;

	private int randomSeed_;

	public const int DisplayBirthDayFieldNumber = 1;

	private bool displayBirthDay_;

	public const int LastModifyNameTimeFieldNumber = 10;

	private long lastModifyNameTime_;

	public const int ModifyNameFieldNumber = 14;

	private string modifyName_ = "";

	public const int BusinessComplianceFieldNumber = 5;

	private bool businessCompliance_;

	public const int NewbieGuideV2FieldNumber = 13;

	private bool newbieGuideV2_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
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
	public RepeatedField<PlayerAttr> Attributes => attributes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MingSuGenInfo> MingSuGenInfos => mingSuGenInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DragonPoolInfo> DragonPoolInfos => dragonPoolInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleShowEntry> RoleShowList => roleShowList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurCardId
	{
		get
		{
			return curCardId_;
		}
		set
		{
			curCardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Birthday
	{
		get
		{
			return birthday_;
		}
		set
		{
			birthday_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CardShowEntry> CardUnlockList => cardUnlockList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RandomSeed
	{
		get
		{
			return randomSeed_;
		}
		set
		{
			randomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DisplayBirthDay
	{
		get
		{
			return displayBirthDay_;
		}
		set
		{
			displayBirthDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LastModifyNameTime
	{
		get
		{
			return lastModifyNameTime_;
		}
		set
		{
			lastModifyNameTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ModifyName
	{
		get
		{
			return modifyName_;
		}
		set
		{
			modifyName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BusinessCompliance
	{
		get
		{
			return businessCompliance_;
		}
		set
		{
			businessCompliance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NewbieGuideV2
	{
		get
		{
			return newbieGuideV2_;
		}
		set
		{
			newbieGuideV2_ = value;
		}
	}

	public static BasicInfoNotify Create()
	{
		return new BasicInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BasicInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BasicInfoNotify(BasicInfoNotify other)
		: this()
	{
		id_ = other.id_;
		attributes_ = other.attributes_.Clone();
		mingSuGenInfos_ = other.mingSuGenInfos_.Clone();
		dragonPoolInfos_ = other.dragonPoolInfos_.Clone();
		roleShowList_ = other.roleShowList_.Clone();
		curCardId_ = other.curCardId_;
		birthday_ = other.birthday_;
		cardUnlockList_ = other.cardUnlockList_.Clone();
		randomSeed_ = other.randomSeed_;
		displayBirthDay_ = other.displayBirthDay_;
		lastModifyNameTime_ = other.lastModifyNameTime_;
		modifyName_ = other.modifyName_;
		businessCompliance_ = other.businessCompliance_;
		newbieGuideV2_ = other.newbieGuideV2_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BasicInfoNotify Clone()
	{
		return new BasicInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BasicInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BasicInfoNotify other)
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
		if (!attributes_.Equals(other.attributes_))
		{
			return false;
		}
		if (!mingSuGenInfos_.Equals(other.mingSuGenInfos_))
		{
			return false;
		}
		if (!dragonPoolInfos_.Equals(other.dragonPoolInfos_))
		{
			return false;
		}
		if (!roleShowList_.Equals(other.roleShowList_))
		{
			return false;
		}
		if (CurCardId != other.CurCardId)
		{
			return false;
		}
		if (Birthday != other.Birthday)
		{
			return false;
		}
		if (!cardUnlockList_.Equals(other.cardUnlockList_))
		{
			return false;
		}
		if (RandomSeed != other.RandomSeed)
		{
			return false;
		}
		if (DisplayBirthDay != other.DisplayBirthDay)
		{
			return false;
		}
		if (LastModifyNameTime != other.LastModifyNameTime)
		{
			return false;
		}
		if (ModifyName != other.ModifyName)
		{
			return false;
		}
		if (BusinessCompliance != other.BusinessCompliance)
		{
			return false;
		}
		if (NewbieGuideV2 != other.NewbieGuideV2)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= ((object)attributes_).GetHashCode();
		num ^= ((object)mingSuGenInfos_).GetHashCode();
		num ^= ((object)dragonPoolInfos_).GetHashCode();
		num ^= ((object)roleShowList_).GetHashCode();
		if (CurCardId != 0)
		{
			num ^= CurCardId.GetHashCode();
		}
		if (Birthday != 0)
		{
			num ^= Birthday.GetHashCode();
		}
		num ^= ((object)cardUnlockList_).GetHashCode();
		if (RandomSeed != 0)
		{
			num ^= RandomSeed.GetHashCode();
		}
		if (DisplayBirthDay)
		{
			num ^= DisplayBirthDay.GetHashCode();
		}
		if (LastModifyNameTime != 0L)
		{
			num ^= LastModifyNameTime.GetHashCode();
		}
		if (ModifyName.Length != 0)
		{
			num ^= ModifyName.GetHashCode();
		}
		if (BusinessCompliance)
		{
			num ^= BusinessCompliance.GetHashCode();
		}
		if (NewbieGuideV2)
		{
			num ^= NewbieGuideV2.GetHashCode();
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
		if (DisplayBirthDay)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(DisplayBirthDay);
		}
		if (CurCardId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurCardId);
		}
		if (Id != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Id);
		}
		if (BusinessCompliance)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(BusinessCompliance);
		}
		dragonPoolInfos_.WriteTo(ref output, _repeated_dragonPoolInfos_codec);
		if (Birthday != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Birthday);
		}
		cardUnlockList_.WriteTo(ref output, _repeated_cardUnlockList_codec);
		attributes_.WriteTo(ref output, _repeated_attributes_codec);
		if (LastModifyNameTime != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(LastModifyNameTime);
		}
		roleShowList_.WriteTo(ref output, _repeated_roleShowList_codec);
		if (RandomSeed != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(RandomSeed);
		}
		if (NewbieGuideV2)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(NewbieGuideV2);
		}
		if (ModifyName.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(ModifyName);
		}
		mingSuGenInfos_.WriteTo(ref output, _repeated_mingSuGenInfos_codec);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += attributes_.CalculateSize(_repeated_attributes_codec);
		num += mingSuGenInfos_.CalculateSize(_repeated_mingSuGenInfos_codec);
		num += dragonPoolInfos_.CalculateSize(_repeated_dragonPoolInfos_codec);
		num += roleShowList_.CalculateSize(_repeated_roleShowList_codec);
		if (CurCardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurCardId);
		}
		if (Birthday != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Birthday);
		}
		num += cardUnlockList_.CalculateSize(_repeated_cardUnlockList_codec);
		if (RandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomSeed);
		}
		if (DisplayBirthDay)
		{
			num += 2;
		}
		if (LastModifyNameTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastModifyNameTime);
		}
		if (ModifyName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ModifyName);
		}
		if (BusinessCompliance)
		{
			num += 2;
		}
		if (NewbieGuideV2)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BasicInfoNotify other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			attributes_.Add((IEnumerable<PlayerAttr>)other.attributes_);
			mingSuGenInfos_.Add((IEnumerable<MingSuGenInfo>)other.mingSuGenInfos_);
			dragonPoolInfos_.Add((IEnumerable<DragonPoolInfo>)other.dragonPoolInfos_);
			roleShowList_.Add((IEnumerable<RoleShowEntry>)other.roleShowList_);
			if (other.CurCardId != 0)
			{
				CurCardId = other.CurCardId;
			}
			if (other.Birthday != 0)
			{
				Birthday = other.Birthday;
			}
			cardUnlockList_.Add((IEnumerable<CardShowEntry>)other.cardUnlockList_);
			if (other.RandomSeed != 0)
			{
				RandomSeed = other.RandomSeed;
			}
			if (other.DisplayBirthDay)
			{
				DisplayBirthDay = other.DisplayBirthDay;
			}
			if (other.LastModifyNameTime != 0L)
			{
				LastModifyNameTime = other.LastModifyNameTime;
			}
			if (other.ModifyName.Length != 0)
			{
				ModifyName = other.ModifyName;
			}
			if (other.BusinessCompliance)
			{
				BusinessCompliance = other.BusinessCompliance;
			}
			if (other.NewbieGuideV2)
			{
				NewbieGuideV2 = other.NewbieGuideV2;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
				DisplayBirthDay = input.ReadBool();
				break;
			case 16u:
				CurCardId = input.ReadInt32();
				break;
			case 32u:
				Id = input.ReadInt32();
				break;
			case 40u:
				BusinessCompliance = input.ReadBool();
				break;
			case 50u:
				dragonPoolInfos_.AddEntriesFrom(ref input, _repeated_dragonPoolInfos_codec);
				break;
			case 56u:
				Birthday = input.ReadInt32();
				break;
			case 66u:
				cardUnlockList_.AddEntriesFrom(ref input, _repeated_cardUnlockList_codec);
				break;
			case 74u:
				attributes_.AddEntriesFrom(ref input, _repeated_attributes_codec);
				break;
			case 80u:
				LastModifyNameTime = input.ReadInt64();
				break;
			case 90u:
				roleShowList_.AddEntriesFrom(ref input, _repeated_roleShowList_codec);
				break;
			case 96u:
				RandomSeed = input.ReadInt32();
				break;
			case 104u:
				NewbieGuideV2 = input.ReadBool();
				break;
			case 114u:
				ModifyName = input.ReadString();
				break;
			case 122u:
				mingSuGenInfos_.AddEntriesFrom(ref input, _repeated_mingSuGenInfos_codec);
				break;
			}
		}
	}
}
