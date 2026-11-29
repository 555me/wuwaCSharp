using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PrivateChatHistoryRequest)]
public sealed class PrivateChatHistoryRequest : IMessage<PrivateChatHistoryRequest>, IMessage, IEquatable<PrivateChatHistoryRequest>, IDeepCloneable<PrivateChatHistoryRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetUIDFieldNumber = 4;

	private int targetUID_;

	public const int StartIndexFieldNumber = 13;

	private int startIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetUID
	{
		get
		{
			return targetUID_;
		}
		set
		{
			targetUID_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StartIndex
	{
		get
		{
			return startIndex_;
		}
		set
		{
			startIndex_ = value;
		}
	}

	public static PrivateChatHistoryRequest Create()
	{
		return new PrivateChatHistoryRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatHistoryRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatHistoryRequest(PrivateChatHistoryRequest other)
		: this()
	{
		targetUID_ = other.targetUID_;
		startIndex_ = other.startIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PrivateChatHistoryRequest Clone()
	{
		return new PrivateChatHistoryRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PrivateChatHistoryRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PrivateChatHistoryRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetUID != other.TargetUID)
		{
			return false;
		}
		if (StartIndex != other.StartIndex)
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
		if (TargetUID != 0)
		{
			num ^= TargetUID.GetHashCode();
		}
		if (StartIndex != 0)
		{
			num ^= StartIndex.GetHashCode();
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
		if (TargetUID != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TargetUID);
		}
		if (StartIndex != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(StartIndex);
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
		if (TargetUID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetUID);
		}
		if (StartIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StartIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PrivateChatHistoryRequest other)
	{
		if (other != null)
		{
			if (other.TargetUID != 0)
			{
				TargetUID = other.TargetUID;
			}
			if (other.StartIndex != 0)
			{
				StartIndex = other.StartIndex;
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
				TargetUID = input.ReadInt32();
				break;
			case 104u:
				StartIndex = input.ReadInt32();
				break;
			}
		}
	}
}
