using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBatchOperRequest)]
public sealed class PhantomBatchOperRequest : IMessage<PhantomBatchOperRequest>, IMessage, IEquatable<PhantomBatchOperRequest>, IDeepCloneable<PhantomBatchOperRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OperFieldNumber = 9;

	private PhantomBatchOper oper_;

	public const int IncrIdFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_incrId_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> incrId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchOper Oper
	{
		get
		{
			return oper_;
		}
		set
		{
			oper_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> IncrId => incrId_;

	public static PhantomBatchOperRequest Create()
	{
		return new PhantomBatchOperRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchOperRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchOperRequest(PhantomBatchOperRequest other)
		: this()
	{
		oper_ = other.oper_;
		incrId_ = other.incrId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBatchOperRequest Clone()
	{
		return new PhantomBatchOperRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBatchOperRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBatchOperRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Oper != other.Oper)
		{
			return false;
		}
		if (!incrId_.Equals(other.incrId_))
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
		if (Oper != PhantomBatchOper.Lock)
		{
			num ^= Oper.GetHashCode();
		}
		num ^= ((object)incrId_).GetHashCode();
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
		incrId_.WriteTo(ref output, _repeated_incrId_codec);
		if (Oper != PhantomBatchOper.Lock)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)Oper);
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
		if (Oper != PhantomBatchOper.Lock)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Oper);
		}
		num += incrId_.CalculateSize(_repeated_incrId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBatchOperRequest other)
	{
		if (other != null)
		{
			if (other.Oper != PhantomBatchOper.Lock)
			{
				Oper = other.Oper;
			}
			incrId_.Add((IEnumerable<int>)other.incrId_);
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
			case 34u:
				incrId_.AddEntriesFrom(ref input, _repeated_incrId_codec);
				break;
			case 72u:
				Oper = (PhantomBatchOper)input.ReadEnum();
				break;
			}
		}
	}
}
