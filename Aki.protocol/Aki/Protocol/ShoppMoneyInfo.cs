using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ShoppMoneyInfo : IMessage<ShoppMoneyInfo>, IMessage, IEquatable<ShoppMoneyInfo>, IDeepCloneable<ShoppMoneyInfo>, IBufferMessage
{
	private static readonly MessageParser<ShoppMoneyInfo> _parser = new MessageParser<ShoppMoneyInfo>((Func<ShoppMoneyInfo>)(() => new ShoppMoneyInfo()));

	private UnknownFieldSet _unknownFields;

	public const int MoneyIdFieldNumber = 1;

	private int moneyId_;

	public const int MoneyNumFieldNumber = 2;

	private int moneyNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ShoppMoneyInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoneyId
	{
		get
		{
			return moneyId_;
		}
		set
		{
			moneyId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoneyNum
	{
		get
		{
			return moneyNum_;
		}
		set
		{
			moneyNum_ = value;
		}
	}

	public static ShoppMoneyInfo Create()
	{
		return new ShoppMoneyInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShoppMoneyInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShoppMoneyInfo(ShoppMoneyInfo other)
		: this()
	{
		moneyId_ = other.moneyId_;
		moneyNum_ = other.moneyNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShoppMoneyInfo Clone()
	{
		return new ShoppMoneyInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShoppMoneyInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShoppMoneyInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MoneyId != other.MoneyId)
		{
			return false;
		}
		if (MoneyNum != other.MoneyNum)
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
		if (MoneyId != 0)
		{
			num ^= MoneyId.GetHashCode();
		}
		if (MoneyNum != 0)
		{
			num ^= MoneyNum.GetHashCode();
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
		if (MoneyId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MoneyId);
		}
		if (MoneyNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MoneyNum);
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
		if (MoneyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoneyId);
		}
		if (MoneyNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoneyNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShoppMoneyInfo other)
	{
		if (other != null)
		{
			if (other.MoneyId != 0)
			{
				MoneyId = other.MoneyId;
			}
			if (other.MoneyNum != 0)
			{
				MoneyNum = other.MoneyNum;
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
				MoneyId = input.ReadInt32();
				break;
			case 16u:
				MoneyNum = input.ReadInt32();
				break;
			}
		}
	}
}
