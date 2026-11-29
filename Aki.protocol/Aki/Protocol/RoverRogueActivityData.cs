using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueActivityData : IMessage<RoverRogueActivityData>, IMessage, IEquatable<RoverRogueActivityData>, IDeepCloneable<RoverRogueActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int HistoryInsInfoFieldNumber = 2;

	private RoverRogueHistoryInsInfo historyInsInfo_;

	public const int UnlockRoleIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockRoleIdList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockRoleIdList_ = new RepeatedField<int>();

	public const int UnlockBlessRoleIdListFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unlockBlessRoleIdList_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unlockBlessRoleIdList_ = new RepeatedField<int>();

	public const int UnlockBlessIdListFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_unlockBlessIdList_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> unlockBlessIdList_ = new RepeatedField<int>();

	public const int UnlockTalentIdListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_unlockTalentIdList_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> unlockTalentIdList_ = new RepeatedField<int>();

	public const int UnlockItemIdListFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_unlockItemIdList_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> unlockItemIdList_ = new RepeatedField<int>();

	public const int UnlockLootIdListFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_unlockLootIdList_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> unlockLootIdList_ = new RepeatedField<int>();

	public const int ConditionTasksFieldNumber = 9;

	private static readonly FieldCodec<ConditionTask> _repeated_conditionTasks_codec = FieldCodec.ForMessage<ConditionTask>(74u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> conditionTasks_ = new RepeatedField<ConditionTask>();

	public const int ActiveTalentIdListFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_activeTalentIdList_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> activeTalentIdList_ = new RepeatedField<int>();

	public const int TokenItemFieldNumber = 11;

	private int tokenItem_;

	public const int TalentItemFieldNumber = 12;

	private int talentItem_;

	public const int UnlockRoleTypeFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_unlockRoleType_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> unlockRoleType_ = new RepeatedField<int>();

	public const int EquippedLootFieldNumber = 14;

	private int equippedLoot_;

	public const int InsInfoListFieldNumber = 15;

	private static readonly FieldCodec<RoverRogueInsEntry> _repeated_insInfoList_codec = FieldCodec.ForMessage<RoverRogueInsEntry>(122u, RoverRogueInsEntry.Parser);

	private readonly RepeatedField<RoverRogueInsEntry> insInfoList_ = new RepeatedField<RoverRogueInsEntry>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueHistoryInsInfo HistoryInsInfo
	{
		get
		{
			return historyInsInfo_;
		}
		set
		{
			historyInsInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockRoleIdList => unlockRoleIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockBlessRoleIdList => unlockBlessRoleIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockBlessIdList => unlockBlessIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockTalentIdList => unlockTalentIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockItemIdList => unlockItemIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockLootIdList => unlockLootIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ConditionTasks => conditionTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ActiveTalentIdList => activeTalentIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TokenItem
	{
		get
		{
			return tokenItem_;
		}
		set
		{
			tokenItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TalentItem
	{
		get
		{
			return talentItem_;
		}
		set
		{
			talentItem_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockRoleType => unlockRoleType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EquippedLoot
	{
		get
		{
			return equippedLoot_;
		}
		set
		{
			equippedLoot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueInsEntry> InsInfoList => insInfoList_;

	public static RoverRogueActivityData Create()
	{
		return new RoverRogueActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueActivityData(RoverRogueActivityData other)
		: this()
	{
		activityId_ = other.activityId_;
		historyInsInfo_ = ((other.historyInsInfo_ != null) ? other.historyInsInfo_.Clone() : null);
		unlockRoleIdList_ = other.unlockRoleIdList_.Clone();
		unlockBlessRoleIdList_ = other.unlockBlessRoleIdList_.Clone();
		unlockBlessIdList_ = other.unlockBlessIdList_.Clone();
		unlockTalentIdList_ = other.unlockTalentIdList_.Clone();
		unlockItemIdList_ = other.unlockItemIdList_.Clone();
		unlockLootIdList_ = other.unlockLootIdList_.Clone();
		conditionTasks_ = other.conditionTasks_.Clone();
		activeTalentIdList_ = other.activeTalentIdList_.Clone();
		tokenItem_ = other.tokenItem_;
		talentItem_ = other.talentItem_;
		unlockRoleType_ = other.unlockRoleType_.Clone();
		equippedLoot_ = other.equippedLoot_;
		insInfoList_ = other.insInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueActivityData Clone()
	{
		return new RoverRogueActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!object.Equals(HistoryInsInfo, other.HistoryInsInfo))
		{
			return false;
		}
		if (!unlockRoleIdList_.Equals(other.unlockRoleIdList_))
		{
			return false;
		}
		if (!unlockBlessRoleIdList_.Equals(other.unlockBlessRoleIdList_))
		{
			return false;
		}
		if (!unlockBlessIdList_.Equals(other.unlockBlessIdList_))
		{
			return false;
		}
		if (!unlockTalentIdList_.Equals(other.unlockTalentIdList_))
		{
			return false;
		}
		if (!unlockItemIdList_.Equals(other.unlockItemIdList_))
		{
			return false;
		}
		if (!unlockLootIdList_.Equals(other.unlockLootIdList_))
		{
			return false;
		}
		if (!conditionTasks_.Equals(other.conditionTasks_))
		{
			return false;
		}
		if (!activeTalentIdList_.Equals(other.activeTalentIdList_))
		{
			return false;
		}
		if (TokenItem != other.TokenItem)
		{
			return false;
		}
		if (TalentItem != other.TalentItem)
		{
			return false;
		}
		if (!unlockRoleType_.Equals(other.unlockRoleType_))
		{
			return false;
		}
		if (EquippedLoot != other.EquippedLoot)
		{
			return false;
		}
		if (!insInfoList_.Equals(other.insInfoList_))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (historyInsInfo_ != null)
		{
			num ^= HistoryInsInfo.GetHashCode();
		}
		num ^= ((object)unlockRoleIdList_).GetHashCode();
		num ^= ((object)unlockBlessRoleIdList_).GetHashCode();
		num ^= ((object)unlockBlessIdList_).GetHashCode();
		num ^= ((object)unlockTalentIdList_).GetHashCode();
		num ^= ((object)unlockItemIdList_).GetHashCode();
		num ^= ((object)unlockLootIdList_).GetHashCode();
		num ^= ((object)conditionTasks_).GetHashCode();
		num ^= ((object)activeTalentIdList_).GetHashCode();
		if (TokenItem != 0)
		{
			num ^= TokenItem.GetHashCode();
		}
		if (TalentItem != 0)
		{
			num ^= TalentItem.GetHashCode();
		}
		num ^= ((object)unlockRoleType_).GetHashCode();
		if (EquippedLoot != 0)
		{
			num ^= EquippedLoot.GetHashCode();
		}
		num ^= ((object)insInfoList_).GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ActivityId);
		}
		if (historyInsInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)HistoryInsInfo);
		}
		unlockRoleIdList_.WriteTo(ref output, _repeated_unlockRoleIdList_codec);
		unlockBlessRoleIdList_.WriteTo(ref output, _repeated_unlockBlessRoleIdList_codec);
		unlockBlessIdList_.WriteTo(ref output, _repeated_unlockBlessIdList_codec);
		unlockTalentIdList_.WriteTo(ref output, _repeated_unlockTalentIdList_codec);
		unlockItemIdList_.WriteTo(ref output, _repeated_unlockItemIdList_codec);
		unlockLootIdList_.WriteTo(ref output, _repeated_unlockLootIdList_codec);
		conditionTasks_.WriteTo(ref output, _repeated_conditionTasks_codec);
		activeTalentIdList_.WriteTo(ref output, _repeated_activeTalentIdList_codec);
		if (TokenItem != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(TokenItem);
		}
		if (TalentItem != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(TalentItem);
		}
		unlockRoleType_.WriteTo(ref output, _repeated_unlockRoleType_codec);
		if (EquippedLoot != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(EquippedLoot);
		}
		insInfoList_.WriteTo(ref output, _repeated_insInfoList_codec);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (historyInsInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HistoryInsInfo);
		}
		num += unlockRoleIdList_.CalculateSize(_repeated_unlockRoleIdList_codec);
		num += unlockBlessRoleIdList_.CalculateSize(_repeated_unlockBlessRoleIdList_codec);
		num += unlockBlessIdList_.CalculateSize(_repeated_unlockBlessIdList_codec);
		num += unlockTalentIdList_.CalculateSize(_repeated_unlockTalentIdList_codec);
		num += unlockItemIdList_.CalculateSize(_repeated_unlockItemIdList_codec);
		num += unlockLootIdList_.CalculateSize(_repeated_unlockLootIdList_codec);
		num += conditionTasks_.CalculateSize(_repeated_conditionTasks_codec);
		num += activeTalentIdList_.CalculateSize(_repeated_activeTalentIdList_codec);
		if (TokenItem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TokenItem);
		}
		if (TalentItem != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalentItem);
		}
		num += unlockRoleType_.CalculateSize(_repeated_unlockRoleType_codec);
		if (EquippedLoot != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EquippedLoot);
		}
		num += insInfoList_.CalculateSize(_repeated_insInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueActivityData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		if (other.historyInsInfo_ != null)
		{
			if (historyInsInfo_ == null)
			{
				HistoryInsInfo = new RoverRogueHistoryInsInfo();
			}
			HistoryInsInfo.MergeFrom(other.HistoryInsInfo);
		}
		unlockRoleIdList_.Add((IEnumerable<int>)other.unlockRoleIdList_);
		unlockBlessRoleIdList_.Add((IEnumerable<int>)other.unlockBlessRoleIdList_);
		unlockBlessIdList_.Add((IEnumerable<int>)other.unlockBlessIdList_);
		unlockTalentIdList_.Add((IEnumerable<int>)other.unlockTalentIdList_);
		unlockItemIdList_.Add((IEnumerable<int>)other.unlockItemIdList_);
		unlockLootIdList_.Add((IEnumerable<int>)other.unlockLootIdList_);
		conditionTasks_.Add((IEnumerable<ConditionTask>)other.conditionTasks_);
		activeTalentIdList_.Add((IEnumerable<int>)other.activeTalentIdList_);
		if (other.TokenItem != 0)
		{
			TokenItem = other.TokenItem;
		}
		if (other.TalentItem != 0)
		{
			TalentItem = other.TalentItem;
		}
		unlockRoleType_.Add((IEnumerable<int>)other.unlockRoleType_);
		if (other.EquippedLoot != 0)
		{
			EquippedLoot = other.EquippedLoot;
		}
		insInfoList_.Add((IEnumerable<RoverRogueInsEntry>)other.insInfoList_);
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
				ActivityId = input.ReadInt32();
				break;
			case 18u:
				if (historyInsInfo_ == null)
				{
					HistoryInsInfo = new RoverRogueHistoryInsInfo();
				}
				input.ReadMessage((IMessage)(object)HistoryInsInfo);
				break;
			case 24u:
			case 26u:
				unlockRoleIdList_.AddEntriesFrom(ref input, _repeated_unlockRoleIdList_codec);
				break;
			case 32u:
			case 34u:
				unlockBlessRoleIdList_.AddEntriesFrom(ref input, _repeated_unlockBlessRoleIdList_codec);
				break;
			case 40u:
			case 42u:
				unlockBlessIdList_.AddEntriesFrom(ref input, _repeated_unlockBlessIdList_codec);
				break;
			case 48u:
			case 50u:
				unlockTalentIdList_.AddEntriesFrom(ref input, _repeated_unlockTalentIdList_codec);
				break;
			case 56u:
			case 58u:
				unlockItemIdList_.AddEntriesFrom(ref input, _repeated_unlockItemIdList_codec);
				break;
			case 64u:
			case 66u:
				unlockLootIdList_.AddEntriesFrom(ref input, _repeated_unlockLootIdList_codec);
				break;
			case 74u:
				conditionTasks_.AddEntriesFrom(ref input, _repeated_conditionTasks_codec);
				break;
			case 80u:
			case 82u:
				activeTalentIdList_.AddEntriesFrom(ref input, _repeated_activeTalentIdList_codec);
				break;
			case 88u:
				TokenItem = input.ReadInt32();
				break;
			case 96u:
				TalentItem = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				unlockRoleType_.AddEntriesFrom(ref input, _repeated_unlockRoleType_codec);
				break;
			case 112u:
				EquippedLoot = input.ReadInt32();
				break;
			case 122u:
				insInfoList_.AddEntriesFrom(ref input, _repeated_insInfoList_codec);
				break;
			}
		}
	}
}
