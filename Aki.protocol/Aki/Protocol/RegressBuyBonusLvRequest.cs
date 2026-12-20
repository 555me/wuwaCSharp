using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RegressBuyBonusLvRequest)]
public sealed class RegressBuyBonusLvRequest : IMessage<RegressBuyBonusLvRequest>, IMessage, IEquatable<RegressBuyBonusLvRequest>, IDeepCloneable<RegressBuyBonusLvRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BuyLvFieldNumber = 11;

	private int buyLv_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuyLv
	{
		get
		{
			return buyLv_;
		}
		set
		{
			buyLv_ = value;
		}
	}

	public static RegressBuyBonusLvRequest Create()
	{
		return new RegressBuyBonusLvRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegressBuyBonusLvRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegressBuyBonusLvRequest(RegressBuyBonusLvRequest other)
		: this()
	{
		buyLv_ = other.buyLv_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegressBuyBonusLvRequest Clone()
	{
		return new RegressBuyBonusLvRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RegressBuyBonusLvRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RegressBuyBonusLvRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuyLv != other.BuyLv)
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
		if (BuyLv != 0)
		{
			num ^= BuyLv.GetHashCode();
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
		if (BuyLv != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(BuyLv);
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
		if (BuyLv != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuyLv);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RegressBuyBonusLvRequest other)
	{
		if (other != null)
		{
			if (other.BuyLv != 0)
			{
				BuyLv = other.BuyLv;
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
			if (num != 88)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				BuyLv = input.ReadInt32();
			}
		}
	}
}
