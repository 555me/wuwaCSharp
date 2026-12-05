using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SolarSchoolOneQuestRewardPb : IMessage<SolarSchoolOneQuestRewardPb>, IMessage, IEquatable<SolarSchoolOneQuestRewardPb>, IDeepCloneable<SolarSchoolOneQuestRewardPb>, IBufferMessage
{
	private static readonly MessageParser<SolarSchoolOneQuestRewardPb> _parser = new MessageParser<SolarSchoolOneQuestRewardPb>((Func<SolarSchoolOneQuestRewardPb>)(() => new SolarSchoolOneQuestRewardPb()));

	private UnknownFieldSet _unknownFields;

	public const int QuestRewardIdFieldNumber = 1;

	private int questRewardId_;

	public const int ProgressFieldNumber = 2;

	private int progress_;

	public const int RewardedFieldNumber = 3;

	private bool rewarded_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SolarSchoolOneQuestRewardPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QuestRewardId
	{
		get
		{
			return questRewardId_;
		}
		set
		{
			questRewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Progress
	{
		get
		{
			return progress_;
		}
		set
		{
			progress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Rewarded
	{
		get
		{
			return rewarded_;
		}
		set
		{
			rewarded_ = value;
		}
	}

	public static SolarSchoolOneQuestRewardPb Create()
	{
		return new SolarSchoolOneQuestRewardPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolOneQuestRewardPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolOneQuestRewardPb(SolarSchoolOneQuestRewardPb other)
		: this()
	{
		questRewardId_ = other.questRewardId_;
		progress_ = other.progress_;
		rewarded_ = other.rewarded_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolOneQuestRewardPb Clone()
	{
		return new SolarSchoolOneQuestRewardPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolOneQuestRewardPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolOneQuestRewardPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (QuestRewardId != other.QuestRewardId)
		{
			return false;
		}
		if (Progress != other.Progress)
		{
			return false;
		}
		if (Rewarded != other.Rewarded)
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
		if (QuestRewardId != 0)
		{
			num ^= QuestRewardId.GetHashCode();
		}
		if (Progress != 0)
		{
			num ^= Progress.GetHashCode();
		}
		if (Rewarded)
		{
			num ^= Rewarded.GetHashCode();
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
		if (QuestRewardId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(QuestRewardId);
		}
		if (Progress != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Progress);
		}
		if (Rewarded)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Rewarded);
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
		if (QuestRewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(QuestRewardId);
		}
		if (Progress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Progress);
		}
		if (Rewarded)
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
	public void MergeFrom(SolarSchoolOneQuestRewardPb other)
	{
		if (other != null)
		{
			if (other.QuestRewardId != 0)
			{
				QuestRewardId = other.QuestRewardId;
			}
			if (other.Progress != 0)
			{
				Progress = other.Progress;
			}
			if (other.Rewarded)
			{
				Rewarded = other.Rewarded;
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
				QuestRewardId = input.ReadInt32();
				break;
			case 16u:
				Progress = input.ReadInt32();
				break;
			case 24u:
				Rewarded = input.ReadBool();
				break;
			}
		}
	}
}
