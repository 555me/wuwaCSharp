using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BabelActivityUseReviveCountNotify)]
public sealed class BabelActivityUseReviveCountNotify : IMessage<BabelActivityUseReviveCountNotify>, IMessage, IEquatable<BabelActivityUseReviveCountNotify>, IDeepCloneable<BabelActivityUseReviveCountNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UseReviveCountFieldNumber = 7;

	private int useReviveCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseReviveCount
	{
		get
		{
			return useReviveCount_;
		}
		set
		{
			useReviveCount_ = value;
		}
	}

	public static BabelActivityUseReviveCountNotify Create()
	{
		return new BabelActivityUseReviveCountNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityUseReviveCountNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityUseReviveCountNotify(BabelActivityUseReviveCountNotify other)
		: this()
	{
		useReviveCount_ = other.useReviveCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityUseReviveCountNotify Clone()
	{
		return new BabelActivityUseReviveCountNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BabelActivityUseReviveCountNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BabelActivityUseReviveCountNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (UseReviveCount != other.UseReviveCount)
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
		if (UseReviveCount != 0)
		{
			num ^= UseReviveCount.GetHashCode();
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
		if (UseReviveCount != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(UseReviveCount);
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
		if (UseReviveCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseReviveCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BabelActivityUseReviveCountNotify other)
	{
		if (other != null)
		{
			if (other.UseReviveCount != 0)
			{
				UseReviveCount = other.UseReviveCount;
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
			if (num != 56)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				UseReviveCount = input.ReadInt32();
			}
		}
	}
}
