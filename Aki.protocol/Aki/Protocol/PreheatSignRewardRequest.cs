using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PreheatSignRewardRequest)]
public sealed class PreheatSignRewardRequest : IMessage<PreheatSignRewardRequest>, IMessage, IEquatable<PreheatSignRewardRequest>, IDeepCloneable<PreheatSignRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PreheatNodeIdFieldNumber = 13;

	private int preheatNodeId_;

	public const int AnswerStatusFieldNumber = 4;

	private bool answerStatus_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PreheatNodeId
	{
		get
		{
			return preheatNodeId_;
		}
		set
		{
			preheatNodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AnswerStatus
	{
		get
		{
			return answerStatus_;
		}
		set
		{
			answerStatus_ = value;
		}
	}

	public static PreheatSignRewardRequest Create()
	{
		return new PreheatSignRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignRewardRequest(PreheatSignRewardRequest other)
		: this()
	{
		preheatNodeId_ = other.preheatNodeId_;
		answerStatus_ = other.answerStatus_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PreheatSignRewardRequest Clone()
	{
		return new PreheatSignRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PreheatSignRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PreheatSignRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PreheatNodeId != other.PreheatNodeId)
		{
			return false;
		}
		if (AnswerStatus != other.AnswerStatus)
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
		if (PreheatNodeId != 0)
		{
			num ^= PreheatNodeId.GetHashCode();
		}
		if (AnswerStatus)
		{
			num ^= AnswerStatus.GetHashCode();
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
		if (AnswerStatus)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(AnswerStatus);
		}
		if (PreheatNodeId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(PreheatNodeId);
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
		if (PreheatNodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreheatNodeId);
		}
		if (AnswerStatus)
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
	public void MergeFrom(PreheatSignRewardRequest other)
	{
		if (other != null)
		{
			if (other.PreheatNodeId != 0)
			{
				PreheatNodeId = other.PreheatNodeId;
			}
			if (other.AnswerStatus)
			{
				AnswerStatus = other.AnswerStatus;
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
			case 32u:
				AnswerStatus = input.ReadBool();
				break;
			case 104u:
				PreheatNodeId = input.ReadInt32();
				break;
			}
		}
	}
}
