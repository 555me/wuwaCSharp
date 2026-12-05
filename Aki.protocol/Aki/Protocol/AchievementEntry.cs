using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AchievementEntry : IMessage<AchievementEntry>, IMessage, IEquatable<AchievementEntry>, IDeepCloneable<AchievementEntry>, IBufferMessage
{
	private static readonly MessageParser<AchievementEntry> _parser = new MessageParser<AchievementEntry>((Func<AchievementEntry>)(() => new AchievementEntry()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int FinishTimeFieldNumber = 2;

	private uint finishTime_;

	public const int IsReceiveFieldNumber = 3;

	private bool isReceive_;

	public const int ProgressFieldNumber = 4;

	private AchievementProgress progress_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AchievementEntry> Parser => _parser;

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
	public uint FinishTime
	{
		get
		{
			return finishTime_;
		}
		set
		{
			finishTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsReceive
	{
		get
		{
			return isReceive_;
		}
		set
		{
			isReceive_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementProgress Progress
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

	public static AchievementEntry Create()
	{
		return new AchievementEntry();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementEntry(AchievementEntry other)
		: this()
	{
		id_ = other.id_;
		finishTime_ = other.finishTime_;
		isReceive_ = other.isReceive_;
		progress_ = ((other.progress_ != null) ? other.progress_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AchievementEntry Clone()
	{
		return new AchievementEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AchievementEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AchievementEntry other)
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
		if (FinishTime != other.FinishTime)
		{
			return false;
		}
		if (IsReceive != other.IsReceive)
		{
			return false;
		}
		if (!object.Equals(Progress, other.Progress))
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
		if (FinishTime != 0)
		{
			num ^= FinishTime.GetHashCode();
		}
		if (IsReceive)
		{
			num ^= IsReceive.GetHashCode();
		}
		if (progress_ != null)
		{
			num ^= Progress.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (FinishTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteUInt32(FinishTime);
		}
		if (IsReceive)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsReceive);
		}
		if (progress_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Progress);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (FinishTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FinishTime);
		}
		if (IsReceive)
		{
			num += 2;
		}
		if (progress_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Progress);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AchievementEntry other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.FinishTime != 0)
		{
			FinishTime = other.FinishTime;
		}
		if (other.IsReceive)
		{
			IsReceive = other.IsReceive;
		}
		if (other.progress_ != null)
		{
			if (progress_ == null)
			{
				Progress = new AchievementProgress();
			}
			Progress.MergeFrom(other.Progress);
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
			case 8u:
				Id = input.ReadInt32();
				break;
			case 16u:
				FinishTime = input.ReadUInt32();
				break;
			case 24u:
				IsReceive = input.ReadBool();
				break;
			case 34u:
				if (progress_ == null)
				{
					Progress = new AchievementProgress();
				}
				input.ReadMessage((IMessage)(object)Progress);
				break;
			}
		}
	}
}
