using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueResSeasonData : IMessage<RogueResSeasonData>, IMessage, IEquatable<RogueResSeasonData>, IDeepCloneable<RogueResSeasonData>, IBufferMessage
{
	private static readonly MessageParser<RogueResSeasonData> _parser = new MessageParser<RogueResSeasonData>((Func<RogueResSeasonData>)(() => new RogueResSeasonData()));

	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int seasonId_;

	public const int TalentSkillDictFieldNumber = 2;

	private static readonly Codec<int, int> _map_talentSkillDict_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<int, int> talentSkillDict_ = new MapField<int, int>();

	public const int EndingsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_endings_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> endings_ = new RepeatedField<int>();

	public const int EndingRewardIdsFieldNumber = 4;

	private static readonly FieldCodec<ActivityTask> _repeated_endingRewardIds_codec = FieldCodec.ForMessage<ActivityTask>(34u, ActivityTask.Parser);

	private readonly RepeatedField<ActivityTask> endingRewardIds_ = new RepeatedField<ActivityTask>();

	public const int StaticTrialRolesFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_staticTrialRoles_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> staticTrialRoles_ = new RepeatedField<int>();

	public const int DynamicTrialRolesFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_dynamicTrialRoles_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> dynamicTrialRoles_ = new RepeatedField<int>();

	public const int EndTimeFieldNumber = 7;

	private long endTime_;

	public const int TotalShopItemFieldNumber = 8;

	private int totalShopItem_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueResSeasonData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SeasonId
	{
		get
		{
			return seasonId_;
		}
		set
		{
			seasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> TalentSkillDict => talentSkillDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Endings => endings_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityTask> EndingRewardIds => endingRewardIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> StaticTrialRoles => staticTrialRoles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DynamicTrialRoles => dynamicTrialRoles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalShopItem
	{
		get
		{
			return totalShopItem_;
		}
		set
		{
			totalShopItem_ = value;
		}
	}

	public static RogueResSeasonData Create()
	{
		return new RogueResSeasonData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResSeasonData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResSeasonData(RogueResSeasonData other)
		: this()
	{
		seasonId_ = other.seasonId_;
		talentSkillDict_ = other.talentSkillDict_.Clone();
		endings_ = other.endings_.Clone();
		endingRewardIds_ = other.endingRewardIds_.Clone();
		staticTrialRoles_ = other.staticTrialRoles_.Clone();
		dynamicTrialRoles_ = other.dynamicTrialRoles_.Clone();
		endTime_ = other.endTime_;
		totalShopItem_ = other.totalShopItem_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResSeasonData Clone()
	{
		return new RogueResSeasonData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResSeasonData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResSeasonData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		if (!TalentSkillDict.Equals(other.TalentSkillDict))
		{
			return false;
		}
		if (!endings_.Equals(other.endings_))
		{
			return false;
		}
		if (!endingRewardIds_.Equals(other.endingRewardIds_))
		{
			return false;
		}
		if (!staticTrialRoles_.Equals(other.staticTrialRoles_))
		{
			return false;
		}
		if (!dynamicTrialRoles_.Equals(other.dynamicTrialRoles_))
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (TotalShopItem != other.TotalShopItem)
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
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		num ^= ((object)TalentSkillDict).GetHashCode();
		num ^= ((object)endings_).GetHashCode();
		num ^= ((object)endingRewardIds_).GetHashCode();
		num ^= ((object)staticTrialRoles_).GetHashCode();
		num ^= ((object)dynamicTrialRoles_).GetHashCode();
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (TotalShopItem != 0)
		{
			num ^= TotalShopItem.GetHashCode();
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
		if (SeasonId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SeasonId);
		}
		talentSkillDict_.WriteTo(ref output, _map_talentSkillDict_codec);
		endings_.WriteTo(ref output, _repeated_endings_codec);
		endingRewardIds_.WriteTo(ref output, _repeated_endingRewardIds_codec);
		staticTrialRoles_.WriteTo(ref output, _repeated_staticTrialRoles_codec);
		dynamicTrialRoles_.WriteTo(ref output, _repeated_dynamicTrialRoles_codec);
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(EndTime);
		}
		if (TotalShopItem != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(TotalShopItem);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		num += talentSkillDict_.CalculateSize(_map_talentSkillDict_codec);
		num += endings_.CalculateSize(_repeated_endings_codec);
		num += endingRewardIds_.CalculateSize(_repeated_endingRewardIds_codec);
		num += staticTrialRoles_.CalculateSize(_repeated_staticTrialRoles_codec);
		num += dynamicTrialRoles_.CalculateSize(_repeated_dynamicTrialRoles_codec);
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (TotalShopItem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalShopItem);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResSeasonData other)
	{
		if (other != null)
		{
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
			}
			talentSkillDict_.MergeFrom((IDictionary<int, int>)other.talentSkillDict_);
			endings_.Add((IEnumerable<int>)other.endings_);
			endingRewardIds_.Add((IEnumerable<ActivityTask>)other.endingRewardIds_);
			staticTrialRoles_.Add((IEnumerable<int>)other.staticTrialRoles_);
			dynamicTrialRoles_.Add((IEnumerable<int>)other.dynamicTrialRoles_);
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.TotalShopItem != 0)
			{
				TotalShopItem = other.TotalShopItem;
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
				SeasonId = input.ReadInt32();
				break;
			case 18u:
				talentSkillDict_.AddEntriesFrom(ref input, _map_talentSkillDict_codec);
				break;
			case 24u:
			case 26u:
				endings_.AddEntriesFrom(ref input, _repeated_endings_codec);
				break;
			case 34u:
				endingRewardIds_.AddEntriesFrom(ref input, _repeated_endingRewardIds_codec);
				break;
			case 40u:
			case 42u:
				staticTrialRoles_.AddEntriesFrom(ref input, _repeated_staticTrialRoles_codec);
				break;
			case 48u:
			case 50u:
				dynamicTrialRoles_.AddEntriesFrom(ref input, _repeated_dynamicTrialRoles_codec);
				break;
			case 56u:
				EndTime = input.ReadInt64();
				break;
			case 64u:
				TotalShopItem = input.ReadInt32();
				break;
			}
		}
	}
}
