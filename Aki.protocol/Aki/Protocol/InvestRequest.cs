using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InvestRequest)]
public sealed class InvestRequest : IMessage<InvestRequest>, IMessage, IEquatable<InvestRequest>, IDeepCloneable<InvestRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntrustIdFieldNumber = 12;

	private int entrustId_;

	public const int AmountFieldNumber = 13;

	private int amount_;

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
	public int Amount
	{
		get
		{
			return amount_;
		}
		set
		{
			amount_ = value;
		}
	}

	public static InvestRequest Create()
	{
		return new InvestRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InvestRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InvestRequest(InvestRequest other)
		: this()
	{
		entrustId_ = other.entrustId_;
		amount_ = other.amount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InvestRequest Clone()
	{
		return new InvestRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InvestRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InvestRequest other)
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
		if (Amount != other.Amount)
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
		if (Amount != 0)
		{
			num ^= Amount.GetHashCode();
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
		if (EntrustId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(EntrustId);
		}
		if (Amount != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Amount);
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
		if (Amount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Amount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InvestRequest other)
	{
		if (other != null)
		{
			if (other.EntrustId != 0)
			{
				EntrustId = other.EntrustId;
			}
			if (other.Amount != 0)
			{
				Amount = other.Amount;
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
			case 96u:
				EntrustId = input.ReadInt32();
				break;
			case 104u:
				Amount = input.ReadInt32();
				break;
			}
		}
	}
}
