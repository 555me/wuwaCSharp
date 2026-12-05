using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FireShopCoinNotify)]
public sealed class FireShopCoinNotify : IMessage<FireShopCoinNotify>, IMessage, IEquatable<FireShopCoinNotify>, IDeepCloneable<FireShopCoinNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MoneyCountFieldNumber = 8;

	private long moneyCount_;

	public const int MoneyHistorySpentFieldNumber = 10;

	private long moneyHistorySpent_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MoneyCount
	{
		get
		{
			return moneyCount_;
		}
		set
		{
			moneyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MoneyHistorySpent
	{
		get
		{
			return moneyHistorySpent_;
		}
		set
		{
			moneyHistorySpent_ = value;
		}
	}

	public static FireShopCoinNotify Create()
	{
		return new FireShopCoinNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FireShopCoinNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FireShopCoinNotify(FireShopCoinNotify other)
		: this()
	{
		moneyCount_ = other.moneyCount_;
		moneyHistorySpent_ = other.moneyHistorySpent_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FireShopCoinNotify Clone()
	{
		return new FireShopCoinNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FireShopCoinNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FireShopCoinNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MoneyCount != other.MoneyCount)
		{
			return false;
		}
		if (MoneyHistorySpent != other.MoneyHistorySpent)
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
		if (MoneyCount != 0L)
		{
			num ^= MoneyCount.GetHashCode();
		}
		if (MoneyHistorySpent != 0L)
		{
			num ^= MoneyHistorySpent.GetHashCode();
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
		if (MoneyCount != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(MoneyCount);
		}
		if (MoneyHistorySpent != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(MoneyHistorySpent);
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
		if (MoneyCount != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MoneyCount);
		}
		if (MoneyHistorySpent != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MoneyHistorySpent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FireShopCoinNotify other)
	{
		if (other != null)
		{
			if (other.MoneyCount != 0L)
			{
				MoneyCount = other.MoneyCount;
			}
			if (other.MoneyHistorySpent != 0L)
			{
				MoneyHistorySpent = other.MoneyHistorySpent;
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
			case 64u:
				MoneyCount = input.ReadInt64();
				break;
			case 80u:
				MoneyHistorySpent = input.ReadInt64();
				break;
			}
		}
	}
}
