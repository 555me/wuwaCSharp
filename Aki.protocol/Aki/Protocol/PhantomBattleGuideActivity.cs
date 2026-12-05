using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleGuideActivity : IMessage<PhantomBattleGuideActivity>, IMessage, IEquatable<PhantomBattleGuideActivity>, IDeepCloneable<PhantomBattleGuideActivity>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int QuestIdFieldNumber = 1;

	private int questId_;

	public const int DropIdFieldNumber = 2;

	private int dropId_;

	public const int RewardTotalNumFieldNumber = 3;

	private int rewardTotalNum_;

	public const int SendRewardFieldNumber = 4;

	private bool sendReward_;

	public const int RecordActIdFieldNumber = 5;

	private int recordActId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuestId
	{
		get
		{
			return questId_;
		}
		set
		{
			questId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DropId
	{
		get
		{
			return dropId_;
		}
		set
		{
			dropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardTotalNum
	{
		get
		{
			return rewardTotalNum_;
		}
		set
		{
			rewardTotalNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SendReward
	{
		get
		{
			return sendReward_;
		}
		set
		{
			sendReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecordActId
	{
		get
		{
			return recordActId_;
		}
		set
		{
			recordActId_ = value;
		}
	}

	public static PhantomBattleGuideActivity Create()
	{
		return new PhantomBattleGuideActivity();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleGuideActivity()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleGuideActivity(PhantomBattleGuideActivity other)
		: this()
	{
		questId_ = other.questId_;
		dropId_ = other.dropId_;
		rewardTotalNum_ = other.rewardTotalNum_;
		sendReward_ = other.sendReward_;
		recordActId_ = other.recordActId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleGuideActivity Clone()
	{
		return new PhantomBattleGuideActivity(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleGuideActivity);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleGuideActivity other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (QuestId != other.QuestId)
		{
			return false;
		}
		if (DropId != other.DropId)
		{
			return false;
		}
		if (RewardTotalNum != other.RewardTotalNum)
		{
			return false;
		}
		if (SendReward != other.SendReward)
		{
			return false;
		}
		if (RecordActId != other.RecordActId)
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
		if (QuestId != 0)
		{
			num ^= QuestId.GetHashCode();
		}
		if (DropId != 0)
		{
			num ^= DropId.GetHashCode();
		}
		if (RewardTotalNum != 0)
		{
			num ^= RewardTotalNum.GetHashCode();
		}
		if (SendReward)
		{
			num ^= SendReward.GetHashCode();
		}
		if (RecordActId != 0)
		{
			num ^= RecordActId.GetHashCode();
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
		if (QuestId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(QuestId);
		}
		if (DropId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DropId);
		}
		if (RewardTotalNum != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RewardTotalNum);
		}
		if (SendReward)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(SendReward);
		}
		if (RecordActId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(RecordActId);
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
		if (QuestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuestId);
		}
		if (DropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DropId);
		}
		if (RewardTotalNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardTotalNum);
		}
		if (SendReward)
		{
			num += 2;
		}
		if (RecordActId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecordActId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleGuideActivity other)
	{
		if (other != null)
		{
			if (other.QuestId != 0)
			{
				QuestId = other.QuestId;
			}
			if (other.DropId != 0)
			{
				DropId = other.DropId;
			}
			if (other.RewardTotalNum != 0)
			{
				RewardTotalNum = other.RewardTotalNum;
			}
			if (other.SendReward)
			{
				SendReward = other.SendReward;
			}
			if (other.RecordActId != 0)
			{
				RecordActId = other.RecordActId;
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
				QuestId = input.ReadInt32();
				break;
			case 16u:
				DropId = input.ReadInt32();
				break;
			case 24u:
				RewardTotalNum = input.ReadInt32();
				break;
			case 32u:
				SendReward = input.ReadBool();
				break;
			case 40u:
				RecordActId = input.ReadInt32();
				break;
			}
		}
	}
}
