using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InstResultView : IMessage<InstResultView>, IMessage, IEquatable<InstResultView>, IDeepCloneable<InstResultView>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 1;

	private int instId_;

	public const int IsSuccFieldNumber = 2;

	private bool isSucc_;

	public const int ScoreFieldNumber = 4;

	private int score_;

	public const int EventCountFieldNumber = 5;

	private int eventCount_;

	public const int SumMoodConsumeFieldNumber = 6;

	private int sumMoodConsume_;

	public const int SumGoldAddFieldNumber = 7;

	private int sumGoldAdd_;

	public const int EventInfosFieldNumber = 8;

	private static readonly FieldCodec<EventInfo> _repeated_eventInfos_codec = FieldCodec.ForMessage<EventInfo>(66u, EventInfo.Parser);

	private readonly RepeatedField<EventInfo> eventInfos_ = new RepeatedField<EventInfo>();

	public const int TeamLevelFieldNumber = 9;

	private int teamLevel_;

	public const int RolesFieldNumber = 10;

	private static readonly FieldCodec<RogueResGainData> _repeated_roles_codec = FieldCodec.ForMessage<RogueResGainData>(82u, RogueResGainData.Parser);

	private readonly RepeatedField<RogueResGainData> roles_ = new RepeatedField<RogueResGainData>();

	public const int RoleBondInfosFieldNumber = 11;

	private static readonly FieldCodec<RoleBondInfo> _repeated_roleBondInfos_codec = FieldCodec.ForMessage<RoleBondInfo>(90u, RoleBondInfo.Parser);

	private readonly RepeatedField<RoleBondInfo> roleBondInfos_ = new RepeatedField<RoleBondInfo>();

	public const int ShopItemCountFieldNumber = 12;

	private int shopItemCount_;

	public const int ShopItemMaxFieldNumber = 13;

	private bool shopItemMax_;

	public const int SkillPointFieldNumber = 14;

	private int skillPoint_;

	public const int SkillPointMaxFieldNumber = 15;

	private bool skillPointMax_;

	public const int NewIllustrationCountFieldNumber = 16;

	private int newIllustrationCount_;

	public const int IllustrationMaxFieldNumber = 17;

	private bool illustrationMax_;

	public const int EndingIdFieldNumber = 18;

	private int endingId_;

	public const int UseTimeFieldNumber = 19;

	private int useTime_;

	public const int IsNewRecordFieldNumber = 20;

	private bool isNewRecord_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSucc
	{
		get
		{
			return isSucc_;
		}
		set
		{
			isSucc_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EventCount
	{
		get
		{
			return eventCount_;
		}
		set
		{
			eventCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SumMoodConsume
	{
		get
		{
			return sumMoodConsume_;
		}
		set
		{
			sumMoodConsume_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SumGoldAdd
	{
		get
		{
			return sumGoldAdd_;
		}
		set
		{
			sumGoldAdd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EventInfo> EventInfos => eventInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TeamLevel
	{
		get
		{
			return teamLevel_;
		}
		set
		{
			teamLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueResGainData> Roles => roles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleBondInfo> RoleBondInfos => roleBondInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShopItemCount
	{
		get
		{
			return shopItemCount_;
		}
		set
		{
			shopItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ShopItemMax
	{
		get
		{
			return shopItemMax_;
		}
		set
		{
			shopItemMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillPoint
	{
		get
		{
			return skillPoint_;
		}
		set
		{
			skillPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SkillPointMax
	{
		get
		{
			return skillPointMax_;
		}
		set
		{
			skillPointMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NewIllustrationCount
	{
		get
		{
			return newIllustrationCount_;
		}
		set
		{
			newIllustrationCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IllustrationMax
	{
		get
		{
			return illustrationMax_;
		}
		set
		{
			illustrationMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EndingId
	{
		get
		{
			return endingId_;
		}
		set
		{
			endingId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseTime
	{
		get
		{
			return useTime_;
		}
		set
		{
			useTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNewRecord
	{
		get
		{
			return isNewRecord_;
		}
		set
		{
			isNewRecord_ = value;
		}
	}

	public static InstResultView Create()
	{
		return new InstResultView();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstResultView()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstResultView(InstResultView other)
		: this()
	{
		instId_ = other.instId_;
		isSucc_ = other.isSucc_;
		score_ = other.score_;
		eventCount_ = other.eventCount_;
		sumMoodConsume_ = other.sumMoodConsume_;
		sumGoldAdd_ = other.sumGoldAdd_;
		eventInfos_ = other.eventInfos_.Clone();
		teamLevel_ = other.teamLevel_;
		roles_ = other.roles_.Clone();
		roleBondInfos_ = other.roleBondInfos_.Clone();
		shopItemCount_ = other.shopItemCount_;
		shopItemMax_ = other.shopItemMax_;
		skillPoint_ = other.skillPoint_;
		skillPointMax_ = other.skillPointMax_;
		newIllustrationCount_ = other.newIllustrationCount_;
		illustrationMax_ = other.illustrationMax_;
		endingId_ = other.endingId_;
		useTime_ = other.useTime_;
		isNewRecord_ = other.isNewRecord_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InstResultView Clone()
	{
		return new InstResultView(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InstResultView);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InstResultView other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (IsSucc != other.IsSucc)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (EventCount != other.EventCount)
		{
			return false;
		}
		if (SumMoodConsume != other.SumMoodConsume)
		{
			return false;
		}
		if (SumGoldAdd != other.SumGoldAdd)
		{
			return false;
		}
		if (!eventInfos_.Equals(other.eventInfos_))
		{
			return false;
		}
		if (TeamLevel != other.TeamLevel)
		{
			return false;
		}
		if (!roles_.Equals(other.roles_))
		{
			return false;
		}
		if (!roleBondInfos_.Equals(other.roleBondInfos_))
		{
			return false;
		}
		if (ShopItemCount != other.ShopItemCount)
		{
			return false;
		}
		if (ShopItemMax != other.ShopItemMax)
		{
			return false;
		}
		if (SkillPoint != other.SkillPoint)
		{
			return false;
		}
		if (SkillPointMax != other.SkillPointMax)
		{
			return false;
		}
		if (NewIllustrationCount != other.NewIllustrationCount)
		{
			return false;
		}
		if (IllustrationMax != other.IllustrationMax)
		{
			return false;
		}
		if (EndingId != other.EndingId)
		{
			return false;
		}
		if (UseTime != other.UseTime)
		{
			return false;
		}
		if (IsNewRecord != other.IsNewRecord)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (IsSucc)
		{
			num ^= IsSucc.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (EventCount != 0)
		{
			num ^= EventCount.GetHashCode();
		}
		if (SumMoodConsume != 0)
		{
			num ^= SumMoodConsume.GetHashCode();
		}
		if (SumGoldAdd != 0)
		{
			num ^= SumGoldAdd.GetHashCode();
		}
		num ^= ((object)eventInfos_).GetHashCode();
		if (TeamLevel != 0)
		{
			num ^= TeamLevel.GetHashCode();
		}
		num ^= ((object)roles_).GetHashCode();
		num ^= ((object)roleBondInfos_).GetHashCode();
		if (ShopItemCount != 0)
		{
			num ^= ShopItemCount.GetHashCode();
		}
		if (ShopItemMax)
		{
			num ^= ShopItemMax.GetHashCode();
		}
		if (SkillPoint != 0)
		{
			num ^= SkillPoint.GetHashCode();
		}
		if (SkillPointMax)
		{
			num ^= SkillPointMax.GetHashCode();
		}
		if (NewIllustrationCount != 0)
		{
			num ^= NewIllustrationCount.GetHashCode();
		}
		if (IllustrationMax)
		{
			num ^= IllustrationMax.GetHashCode();
		}
		if (EndingId != 0)
		{
			num ^= EndingId.GetHashCode();
		}
		if (UseTime != 0)
		{
			num ^= UseTime.GetHashCode();
		}
		if (IsNewRecord)
		{
			num ^= IsNewRecord.GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InstId);
		}
		if (IsSucc)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsSucc);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Score);
		}
		if (EventCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(EventCount);
		}
		if (SumMoodConsume != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(SumMoodConsume);
		}
		if (SumGoldAdd != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(SumGoldAdd);
		}
		eventInfos_.WriteTo(ref output, _repeated_eventInfos_codec);
		if (TeamLevel != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(TeamLevel);
		}
		roles_.WriteTo(ref output, _repeated_roles_codec);
		roleBondInfos_.WriteTo(ref output, _repeated_roleBondInfos_codec);
		if (ShopItemCount != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ShopItemCount);
		}
		if (ShopItemMax)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(ShopItemMax);
		}
		if (SkillPoint != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(SkillPoint);
		}
		if (SkillPointMax)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(SkillPointMax);
		}
		if (NewIllustrationCount != 0)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteInt32(NewIllustrationCount);
		}
		if (IllustrationMax)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteBool(IllustrationMax);
		}
		if (EndingId != 0)
		{
			output.WriteRawTag((byte)144, (byte)1);
			output.WriteInt32(EndingId);
		}
		if (UseTime != 0)
		{
			output.WriteRawTag((byte)152, (byte)1);
			output.WriteInt32(UseTime);
		}
		if (IsNewRecord)
		{
			output.WriteRawTag((byte)160, (byte)1);
			output.WriteBool(IsNewRecord);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (IsSucc)
		{
			num += 2;
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (EventCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventCount);
		}
		if (SumMoodConsume != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SumMoodConsume);
		}
		if (SumGoldAdd != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SumGoldAdd);
		}
		num += eventInfos_.CalculateSize(_repeated_eventInfos_codec);
		if (TeamLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TeamLevel);
		}
		num += roles_.CalculateSize(_repeated_roles_codec);
		num += roleBondInfos_.CalculateSize(_repeated_roleBondInfos_codec);
		if (ShopItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShopItemCount);
		}
		if (ShopItemMax)
		{
			num += 2;
		}
		if (SkillPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillPoint);
		}
		if (SkillPointMax)
		{
			num += 2;
		}
		if (NewIllustrationCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(NewIllustrationCount);
		}
		if (IllustrationMax)
		{
			num += 3;
		}
		if (EndingId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(EndingId);
		}
		if (UseTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(UseTime);
		}
		if (IsNewRecord)
		{
			num += 3;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InstResultView other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.IsSucc)
			{
				IsSucc = other.IsSucc;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.EventCount != 0)
			{
				EventCount = other.EventCount;
			}
			if (other.SumMoodConsume != 0)
			{
				SumMoodConsume = other.SumMoodConsume;
			}
			if (other.SumGoldAdd != 0)
			{
				SumGoldAdd = other.SumGoldAdd;
			}
			eventInfos_.Add((IEnumerable<EventInfo>)other.eventInfos_);
			if (other.TeamLevel != 0)
			{
				TeamLevel = other.TeamLevel;
			}
			roles_.Add((IEnumerable<RogueResGainData>)other.roles_);
			roleBondInfos_.Add((IEnumerable<RoleBondInfo>)other.roleBondInfos_);
			if (other.ShopItemCount != 0)
			{
				ShopItemCount = other.ShopItemCount;
			}
			if (other.ShopItemMax)
			{
				ShopItemMax = other.ShopItemMax;
			}
			if (other.SkillPoint != 0)
			{
				SkillPoint = other.SkillPoint;
			}
			if (other.SkillPointMax)
			{
				SkillPointMax = other.SkillPointMax;
			}
			if (other.NewIllustrationCount != 0)
			{
				NewIllustrationCount = other.NewIllustrationCount;
			}
			if (other.IllustrationMax)
			{
				IllustrationMax = other.IllustrationMax;
			}
			if (other.EndingId != 0)
			{
				EndingId = other.EndingId;
			}
			if (other.UseTime != 0)
			{
				UseTime = other.UseTime;
			}
			if (other.IsNewRecord)
			{
				IsNewRecord = other.IsNewRecord;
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
				InstId = input.ReadInt32();
				break;
			case 16u:
				IsSucc = input.ReadBool();
				break;
			case 32u:
				Score = input.ReadInt32();
				break;
			case 40u:
				EventCount = input.ReadInt32();
				break;
			case 48u:
				SumMoodConsume = input.ReadInt32();
				break;
			case 56u:
				SumGoldAdd = input.ReadInt32();
				break;
			case 66u:
				eventInfos_.AddEntriesFrom(ref input, _repeated_eventInfos_codec);
				break;
			case 72u:
				TeamLevel = input.ReadInt32();
				break;
			case 82u:
				roles_.AddEntriesFrom(ref input, _repeated_roles_codec);
				break;
			case 90u:
				roleBondInfos_.AddEntriesFrom(ref input, _repeated_roleBondInfos_codec);
				break;
			case 96u:
				ShopItemCount = input.ReadInt32();
				break;
			case 104u:
				ShopItemMax = input.ReadBool();
				break;
			case 112u:
				SkillPoint = input.ReadInt32();
				break;
			case 120u:
				SkillPointMax = input.ReadBool();
				break;
			case 128u:
				NewIllustrationCount = input.ReadInt32();
				break;
			case 136u:
				IllustrationMax = input.ReadBool();
				break;
			case 144u:
				EndingId = input.ReadInt32();
				break;
			case 152u:
				UseTime = input.ReadInt32();
				break;
			case 160u:
				IsNewRecord = input.ReadBool();
				break;
			}
		}
	}
}
