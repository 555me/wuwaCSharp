using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomPolishRequest)]
public sealed class PhantomPolishRequest : IMessage<PhantomPolishRequest>, IMessage, IEquatable<PhantomPolishRequest>, IDeepCloneable<PhantomPolishRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IncrIdFieldNumber = 14;

	private int incrId_;

	public const int PhantomMainPropItemIdFieldNumber = 10;

	private int phantomMainPropItemId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncrId
	{
		get
		{
			return incrId_;
		}
		set
		{
			incrId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomMainPropItemId
	{
		get
		{
			return phantomMainPropItemId_;
		}
		set
		{
			phantomMainPropItemId_ = value;
		}
	}

	public static PhantomPolishRequest Create()
	{
		return new PhantomPolishRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomPolishRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomPolishRequest(PhantomPolishRequest other)
		: this()
	{
		incrId_ = other.incrId_;
		phantomMainPropItemId_ = other.phantomMainPropItemId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomPolishRequest Clone()
	{
		return new PhantomPolishRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomPolishRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomPolishRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncrId != other.IncrId)
		{
			return false;
		}
		if (PhantomMainPropItemId != other.PhantomMainPropItemId)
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
		if (IncrId != 0)
		{
			num ^= IncrId.GetHashCode();
		}
		if (PhantomMainPropItemId != 0)
		{
			num ^= PhantomMainPropItemId.GetHashCode();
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
		if (PhantomMainPropItemId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(PhantomMainPropItemId);
		}
		if (IncrId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(IncrId);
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
		if (IncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncrId);
		}
		if (PhantomMainPropItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomMainPropItemId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomPolishRequest other)
	{
		if (other != null)
		{
			if (other.IncrId != 0)
			{
				IncrId = other.IncrId;
			}
			if (other.PhantomMainPropItemId != 0)
			{
				PhantomMainPropItemId = other.PhantomMainPropItemId;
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
				PhantomMainPropItemId = input.ReadInt32();
				break;
			case 112u:
				IncrId = input.ReadInt32();
				break;
			}
		}
	}
}
