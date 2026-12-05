using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MixDrinkTopicSelectRequest)]
public sealed class MixDrinkTopicSelectRequest : IMessage<MixDrinkTopicSelectRequest>, IMessage, IEquatable<MixDrinkTopicSelectRequest>, IDeepCloneable<MixDrinkTopicSelectRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TopicIdFieldNumber = 13;

	private int topicId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TopicId
	{
		get
		{
			return topicId_;
		}
		set
		{
			topicId_ = value;
		}
	}

	public static MixDrinkTopicSelectRequest Create()
	{
		return new MixDrinkTopicSelectRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MixDrinkTopicSelectRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MixDrinkTopicSelectRequest(MixDrinkTopicSelectRequest other)
		: this()
	{
		topicId_ = other.topicId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MixDrinkTopicSelectRequest Clone()
	{
		return new MixDrinkTopicSelectRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MixDrinkTopicSelectRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MixDrinkTopicSelectRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TopicId != other.TopicId)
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
		if (TopicId != 0)
		{
			num ^= TopicId.GetHashCode();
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
		if (TopicId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TopicId);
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
		if (TopicId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TopicId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MixDrinkTopicSelectRequest other)
	{
		if (other != null)
		{
			if (other.TopicId != 0)
			{
				TopicId = other.TopicId;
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
			if (num != 104)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				TopicId = input.ReadInt32();
			}
		}
	}
}
