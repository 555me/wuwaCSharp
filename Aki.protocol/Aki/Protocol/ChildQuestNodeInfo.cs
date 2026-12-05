using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ChildQuestNodeInfo : IMessage<ChildQuestNodeInfo>, IMessage, IEquatable<ChildQuestNodeInfo>, IDeepCloneable<ChildQuestNodeInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StatusFieldNumber = 1;

	private ChildQuestNodeStatus status_;

	public const int ProgressFieldNumber = 2;

	private ChildQuestNodeProgress progress_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeStatus Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeProgress Progress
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

	public static ChildQuestNodeInfo Create()
	{
		return new ChildQuestNodeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeInfo(ChildQuestNodeInfo other)
		: this()
	{
		status_ = other.status_;
		progress_ = ((other.progress_ != null) ? other.progress_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChildQuestNodeInfo Clone()
	{
		return new ChildQuestNodeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChildQuestNodeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChildQuestNodeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Status != other.Status)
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
		if (Status != ChildQuestNodeStatus.CqnsNotActive)
		{
			num ^= Status.GetHashCode();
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
		if (Status != ChildQuestNodeStatus.CqnsNotActive)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Status);
		}
		if (progress_ != null)
		{
			output.WriteRawTag((byte)18);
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
		if (Status != ChildQuestNodeStatus.CqnsNotActive)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Status);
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
	public void MergeFrom(ChildQuestNodeInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Status != ChildQuestNodeStatus.CqnsNotActive)
		{
			Status = other.Status;
		}
		if (other.progress_ != null)
		{
			if (progress_ == null)
			{
				Progress = new ChildQuestNodeProgress();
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
				Status = (ChildQuestNodeStatus)input.ReadEnum();
				break;
			case 18u:
				if (progress_ == null)
				{
					Progress = new ChildQuestNodeProgress();
				}
				input.ReadMessage((IMessage)(object)Progress);
				break;
			}
		}
	}
}
