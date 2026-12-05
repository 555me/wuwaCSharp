using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SelectViewOp : IMessage<SelectViewOp>, IMessage, IEquatable<SelectViewOp>, IDeepCloneable<SelectViewOp>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RogueResOptionFieldNumber = 1;

	private RogueResOption rogueResOption_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResOption RogueResOption
	{
		get
		{
			return rogueResOption_;
		}
		set
		{
			rogueResOption_ = value;
		}
	}

	public static SelectViewOp Create()
	{
		return new SelectViewOp();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelectViewOp()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelectViewOp(SelectViewOp other)
		: this()
	{
		rogueResOption_ = ((other.rogueResOption_ != null) ? other.rogueResOption_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelectViewOp Clone()
	{
		return new SelectViewOp(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SelectViewOp);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SelectViewOp other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(RogueResOption, other.RogueResOption))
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
		if (rogueResOption_ != null)
		{
			num ^= RogueResOption.GetHashCode();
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
		if (rogueResOption_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RogueResOption);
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
		if (rogueResOption_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueResOption);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SelectViewOp other)
	{
		if (other == null)
		{
			return;
		}
		if (other.rogueResOption_ != null)
		{
			if (rogueResOption_ == null)
			{
				RogueResOption = new RogueResOption();
			}
			RogueResOption.MergeFrom(other.RogueResOption);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (rogueResOption_ == null)
			{
				RogueResOption = new RogueResOption();
			}
			input.ReadMessage((IMessage)(object)RogueResOption);
		}
	}
}
