using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoReChallengeCountNotify)]
public sealed class KurotatoReChallengeCountNotify : IMessage<KurotatoReChallengeCountNotify>, IMessage, IEquatable<KurotatoReChallengeCountNotify>, IDeepCloneable<KurotatoReChallengeCountNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MaxReChallengeCountFieldNumber = 11;

	private int maxReChallengeCount_;

	public const int UsedReChallengeCountFieldNumber = 3;

	private int usedReChallengeCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxReChallengeCount
	{
		get
		{
			return maxReChallengeCount_;
		}
		set
		{
			maxReChallengeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UsedReChallengeCount
	{
		get
		{
			return usedReChallengeCount_;
		}
		set
		{
			usedReChallengeCount_ = value;
		}
	}

	public static KurotatoReChallengeCountNotify Create()
	{
		return new KurotatoReChallengeCountNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoReChallengeCountNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoReChallengeCountNotify(KurotatoReChallengeCountNotify other)
		: this()
	{
		maxReChallengeCount_ = other.maxReChallengeCount_;
		usedReChallengeCount_ = other.usedReChallengeCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoReChallengeCountNotify Clone()
	{
		return new KurotatoReChallengeCountNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoReChallengeCountNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoReChallengeCountNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MaxReChallengeCount != other.MaxReChallengeCount)
		{
			return false;
		}
		if (UsedReChallengeCount != other.UsedReChallengeCount)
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
		if (MaxReChallengeCount != 0)
		{
			num ^= MaxReChallengeCount.GetHashCode();
		}
		if (UsedReChallengeCount != 0)
		{
			num ^= UsedReChallengeCount.GetHashCode();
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
		if (UsedReChallengeCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(UsedReChallengeCount);
		}
		if (MaxReChallengeCount != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(MaxReChallengeCount);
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
		if (MaxReChallengeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxReChallengeCount);
		}
		if (UsedReChallengeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UsedReChallengeCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoReChallengeCountNotify other)
	{
		if (other != null)
		{
			if (other.MaxReChallengeCount != 0)
			{
				MaxReChallengeCount = other.MaxReChallengeCount;
			}
			if (other.UsedReChallengeCount != 0)
			{
				UsedReChallengeCount = other.UsedReChallengeCount;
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
			case 24u:
				UsedReChallengeCount = input.ReadInt32();
				break;
			case 88u:
				MaxReChallengeCount = input.ReadInt32();
				break;
			}
		}
	}
}
