using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AbyssReviveNotify)]
public sealed class AbyssReviveNotify : IMessage<AbyssReviveNotify>, IMessage, IEquatable<AbyssReviveNotify>, IDeepCloneable<AbyssReviveNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MaxReviveTimesFieldNumber = 4;

	private int maxReviveTimes_;

	public const int CurReviveTimesFieldNumber = 15;

	private int curReviveTimes_;

	public const int CurRevieTimesFieldNumber = 9;

	private int curRevieTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxReviveTimes
	{
		get
		{
			return maxReviveTimes_;
		}
		set
		{
			maxReviveTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurReviveTimes
	{
		get
		{
			return curReviveTimes_;
		}
		set
		{
			curReviveTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurRevieTimes
	{
		get
		{
			return curRevieTimes_;
		}
		set
		{
			curRevieTimes_ = value;
		}
	}

	public static AbyssReviveNotify Create()
	{
		return new AbyssReviveNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssReviveNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssReviveNotify(AbyssReviveNotify other)
		: this()
	{
		maxReviveTimes_ = other.maxReviveTimes_;
		curReviveTimes_ = other.curReviveTimes_;
		curRevieTimes_ = other.curRevieTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssReviveNotify Clone()
	{
		return new AbyssReviveNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssReviveNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssReviveNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MaxReviveTimes != other.MaxReviveTimes)
		{
			return false;
		}
		if (CurReviveTimes != other.CurReviveTimes)
		{
			return false;
		}
		if (CurRevieTimes != other.CurRevieTimes)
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
		if (MaxReviveTimes != 0)
		{
			num ^= MaxReviveTimes.GetHashCode();
		}
		if (CurReviveTimes != 0)
		{
			num ^= CurReviveTimes.GetHashCode();
		}
		if (CurRevieTimes != 0)
		{
			num ^= CurRevieTimes.GetHashCode();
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
		if (MaxReviveTimes != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MaxReviveTimes);
		}
		if (CurRevieTimes != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(CurRevieTimes);
		}
		if (CurReviveTimes != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(CurReviveTimes);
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
		if (MaxReviveTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxReviveTimes);
		}
		if (CurReviveTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurReviveTimes);
		}
		if (CurRevieTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRevieTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssReviveNotify other)
	{
		if (other != null)
		{
			if (other.MaxReviveTimes != 0)
			{
				MaxReviveTimes = other.MaxReviveTimes;
			}
			if (other.CurReviveTimes != 0)
			{
				CurReviveTimes = other.CurReviveTimes;
			}
			if (other.CurRevieTimes != 0)
			{
				CurRevieTimes = other.CurRevieTimes;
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
				MaxReviveTimes = input.ReadInt32();
				break;
			case 72u:
				CurRevieTimes = input.ReadInt32();
				break;
			case 120u:
				CurReviveTimes = input.ReadInt32();
				break;
			}
		}
	}
}
