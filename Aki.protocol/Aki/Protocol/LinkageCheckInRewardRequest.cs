using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LinkageCheckInRewardRequest)]
public sealed class LinkageCheckInRewardRequest : IMessage<LinkageCheckInRewardRequest>, IMessage, IEquatable<LinkageCheckInRewardRequest>, IDeepCloneable<LinkageCheckInRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TaskIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_taskIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> taskIds_ = new RepeatedField<int>();

	public const int TypeFieldNumber = 6;

	private LinkageCheckInType type_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> TaskIds => taskIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LinkageCheckInType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	public static LinkageCheckInRewardRequest Create()
	{
		return new LinkageCheckInRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LinkageCheckInRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LinkageCheckInRewardRequest(LinkageCheckInRewardRequest other)
		: this()
	{
		taskIds_ = other.taskIds_.Clone();
		type_ = other.type_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LinkageCheckInRewardRequest Clone()
	{
		return new LinkageCheckInRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LinkageCheckInRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LinkageCheckInRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!taskIds_.Equals(other.taskIds_))
		{
			return false;
		}
		if (Type != other.Type)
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
		num ^= ((object)taskIds_).GetHashCode();
		if (Type != LinkageCheckInType.NormalCheckIn)
		{
			num ^= Type.GetHashCode();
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
		if (Type != LinkageCheckInType.NormalCheckIn)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)Type);
		}
		taskIds_.WriteTo(ref output, _repeated_taskIds_codec);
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
		num += taskIds_.CalculateSize(_repeated_taskIds_codec);
		if (Type != LinkageCheckInType.NormalCheckIn)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LinkageCheckInRewardRequest other)
	{
		if (other != null)
		{
			taskIds_.Add((IEnumerable<int>)other.taskIds_);
			if (other.Type != LinkageCheckInType.NormalCheckIn)
			{
				Type = other.Type;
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
			case 48u:
				Type = (LinkageCheckInType)input.ReadEnum();
				break;
			case 104u:
			case 106u:
				taskIds_.AddEntriesFrom(ref input, _repeated_taskIds_codec);
				break;
			}
		}
	}
}
