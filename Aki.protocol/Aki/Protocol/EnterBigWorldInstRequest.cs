using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EnterBigWorldInstRequest)]
public sealed class EnterBigWorldInstRequest : IMessage<EnterBigWorldInstRequest>, IMessage, IEquatable<EnterBigWorldInstRequest>, IDeepCloneable<EnterBigWorldInstRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EnterBigWorldInstContextFieldNumber = 10;

	private EnterBigWorldInstContext enterBigWorldInstContext_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterBigWorldInstContext EnterBigWorldInstContext
	{
		get
		{
			return enterBigWorldInstContext_;
		}
		set
		{
			enterBigWorldInstContext_ = value;
		}
	}

	public static EnterBigWorldInstRequest Create()
	{
		return new EnterBigWorldInstRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterBigWorldInstRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterBigWorldInstRequest(EnterBigWorldInstRequest other)
		: this()
	{
		enterBigWorldInstContext_ = ((other.enterBigWorldInstContext_ != null) ? other.enterBigWorldInstContext_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterBigWorldInstRequest Clone()
	{
		return new EnterBigWorldInstRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EnterBigWorldInstRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnterBigWorldInstRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(EnterBigWorldInstContext, other.EnterBigWorldInstContext))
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
		if (enterBigWorldInstContext_ != null)
		{
			num ^= EnterBigWorldInstContext.GetHashCode();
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
		if (enterBigWorldInstContext_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)EnterBigWorldInstContext);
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
		if (enterBigWorldInstContext_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EnterBigWorldInstContext);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EnterBigWorldInstRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.enterBigWorldInstContext_ != null)
		{
			if (enterBigWorldInstContext_ == null)
			{
				EnterBigWorldInstContext = new EnterBigWorldInstContext();
			}
			EnterBigWorldInstContext.MergeFrom(other.EnterBigWorldInstContext);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (enterBigWorldInstContext_ == null)
			{
				EnterBigWorldInstContext = new EnterBigWorldInstContext();
			}
			input.ReadMessage((IMessage)(object)EnterBigWorldInstContext);
		}
	}
}
