using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingEntrustAcceptRequest)]
public sealed class FishingEntrustAcceptRequest : IMessage<FishingEntrustAcceptRequest>, IMessage, IEquatable<FishingEntrustAcceptRequest>, IDeepCloneable<FishingEntrustAcceptRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntrustIdFieldNumber = 12;

	private int entrustId_;

	public const int AcceptFieldNumber = 10;

	private bool accept_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntrustId
	{
		get
		{
			return entrustId_;
		}
		set
		{
			entrustId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Accept
	{
		get
		{
			return accept_;
		}
		set
		{
			accept_ = value;
		}
	}

	public static FishingEntrustAcceptRequest Create()
	{
		return new FishingEntrustAcceptRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingEntrustAcceptRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingEntrustAcceptRequest(FishingEntrustAcceptRequest other)
		: this()
	{
		entrustId_ = other.entrustId_;
		accept_ = other.accept_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingEntrustAcceptRequest Clone()
	{
		return new FishingEntrustAcceptRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingEntrustAcceptRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingEntrustAcceptRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntrustId != other.EntrustId)
		{
			return false;
		}
		if (Accept != other.Accept)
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
		if (EntrustId != 0)
		{
			num ^= EntrustId.GetHashCode();
		}
		if (Accept)
		{
			num ^= Accept.GetHashCode();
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
		if (Accept)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(Accept);
		}
		if (EntrustId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(EntrustId);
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
		if (EntrustId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntrustId);
		}
		if (Accept)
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
	public void MergeFrom(FishingEntrustAcceptRequest other)
	{
		if (other != null)
		{
			if (other.EntrustId != 0)
			{
				EntrustId = other.EntrustId;
			}
			if (other.Accept)
			{
				Accept = other.Accept;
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
			case 80u:
				Accept = input.ReadBool();
				break;
			case 96u:
				EntrustId = input.ReadInt32();
				break;
			}
		}
	}
}
