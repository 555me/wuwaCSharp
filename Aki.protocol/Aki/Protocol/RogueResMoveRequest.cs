using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResMoveRequest)]
public sealed class RogueResMoveRequest : IMessage<RogueResMoveRequest>, IMessage, IEquatable<RogueResMoveRequest>, IDeepCloneable<RogueResMoveRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MoveOpFieldNumber = 5;

	private MoveOp moveOp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MoveOp MoveOp
	{
		get
		{
			return moveOp_;
		}
		set
		{
			moveOp_ = value;
		}
	}

	public static RogueResMoveRequest Create()
	{
		return new RogueResMoveRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResMoveRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResMoveRequest(RogueResMoveRequest other)
		: this()
	{
		moveOp_ = ((other.moveOp_ != null) ? other.moveOp_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResMoveRequest Clone()
	{
		return new RogueResMoveRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResMoveRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResMoveRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MoveOp, other.MoveOp))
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
		if (moveOp_ != null)
		{
			num ^= MoveOp.GetHashCode();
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
		if (moveOp_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)MoveOp);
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
		if (moveOp_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MoveOp);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResMoveRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.moveOp_ != null)
		{
			if (moveOp_ == null)
			{
				MoveOp = new MoveOp();
			}
			MoveOp.MergeFrom(other.MoveOp);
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
			if (num != 42)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (moveOp_ == null)
			{
				MoveOp = new MoveOp();
			}
			input.ReadMessage((IMessage)(object)MoveOp);
		}
	}
}
