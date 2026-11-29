using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FsmBlackboardNotify)]
public sealed class FsmBlackboardNotify : IMessage<FsmBlackboardNotify>, IMessage, IEquatable<FsmBlackboardNotify>, IDeepCloneable<FsmBlackboardNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FsmBlackBoardsFieldNumber = 4;

	private static readonly FieldCodec<DFsmBlackBoard> _repeated_fsmBlackBoards_codec = FieldCodec.ForMessage<DFsmBlackBoard>(34u, DFsmBlackBoard.Parser);

	private readonly RepeatedField<DFsmBlackBoard> fsmBlackBoards_ = new RepeatedField<DFsmBlackBoard>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DFsmBlackBoard> FsmBlackBoards => fsmBlackBoards_;

	public static FsmBlackboardNotify Create()
	{
		return new FsmBlackboardNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmBlackboardNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmBlackboardNotify(FsmBlackboardNotify other)
		: this()
	{
		fsmBlackBoards_ = other.fsmBlackBoards_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmBlackboardNotify Clone()
	{
		return new FsmBlackboardNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FsmBlackboardNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FsmBlackboardNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!fsmBlackBoards_.Equals(other.fsmBlackBoards_))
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
		num ^= ((object)fsmBlackBoards_).GetHashCode();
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
		fsmBlackBoards_.WriteTo(ref output, _repeated_fsmBlackBoards_codec);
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
		num += fsmBlackBoards_.CalculateSize(_repeated_fsmBlackBoards_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FsmBlackboardNotify other)
	{
		if (other != null)
		{
			fsmBlackBoards_.Add((IEnumerable<DFsmBlackBoard>)other.fsmBlackBoards_);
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
			if (num != 34)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				fsmBlackBoards_.AddEntriesFrom(ref input, _repeated_fsmBlackBoards_codec);
			}
		}
	}
}
