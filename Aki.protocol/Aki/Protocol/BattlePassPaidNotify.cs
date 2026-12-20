using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BattlePassPaidNotify)]
public sealed class BattlePassPaidNotify : IMessage<BattlePassPaidNotify>, IMessage, IEquatable<BattlePassPaidNotify>, IDeepCloneable<BattlePassPaidNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PayStatusFieldNumber = 8;

	private BattlePassPayStatus payStatus_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattlePassPayStatus PayStatus
	{
		get
		{
			return payStatus_;
		}
		set
		{
			payStatus_ = value;
		}
	}

	public static BattlePassPaidNotify Create()
	{
		return new BattlePassPaidNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattlePassPaidNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattlePassPaidNotify(BattlePassPaidNotify other)
		: this()
	{
		payStatus_ = other.payStatus_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattlePassPaidNotify Clone()
	{
		return new BattlePassPaidNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattlePassPaidNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattlePassPaidNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PayStatus != other.PayStatus)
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
		if (PayStatus != BattlePassPayStatus.NoPaid)
		{
			num ^= PayStatus.GetHashCode();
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
		if (PayStatus != BattlePassPayStatus.NoPaid)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)PayStatus);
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
		if (PayStatus != BattlePassPayStatus.NoPaid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PayStatus);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattlePassPaidNotify other)
	{
		if (other != null)
		{
			if (other.PayStatus != BattlePassPayStatus.NoPaid)
			{
				PayStatus = other.PayStatus;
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
			if (num != 64)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				PayStatus = (BattlePassPayStatus)input.ReadEnum();
			}
		}
	}
}
