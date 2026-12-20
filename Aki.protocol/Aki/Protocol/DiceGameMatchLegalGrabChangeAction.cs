using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchLegalGrabChangeAction : IMessage<DiceGameMatchLegalGrabChangeAction>, IMessage, IEquatable<DiceGameMatchLegalGrabChangeAction>, IDeepCloneable<DiceGameMatchLegalGrabChangeAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NewLegalGrabListFieldNumber = 1;

	private static readonly FieldCodec<DiceGameLegalGrab> _repeated_newLegalGrabList_codec = FieldCodec.ForMessage<DiceGameLegalGrab>(10u, DiceGameLegalGrab.Parser);

	private readonly RepeatedField<DiceGameLegalGrab> newLegalGrabList_ = new RepeatedField<DiceGameLegalGrab>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameLegalGrab> NewLegalGrabList => newLegalGrabList_;

	public static DiceGameMatchLegalGrabChangeAction Create()
	{
		return new DiceGameMatchLegalGrabChangeAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchLegalGrabChangeAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchLegalGrabChangeAction(DiceGameMatchLegalGrabChangeAction other)
		: this()
	{
		newLegalGrabList_ = other.newLegalGrabList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchLegalGrabChangeAction Clone()
	{
		return new DiceGameMatchLegalGrabChangeAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchLegalGrabChangeAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchLegalGrabChangeAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!newLegalGrabList_.Equals(other.newLegalGrabList_))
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
		num ^= ((object)newLegalGrabList_).GetHashCode();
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
		newLegalGrabList_.WriteTo(ref output, _repeated_newLegalGrabList_codec);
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
		num += newLegalGrabList_.CalculateSize(_repeated_newLegalGrabList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchLegalGrabChangeAction other)
	{
		if (other != null)
		{
			newLegalGrabList_.Add((IEnumerable<DiceGameLegalGrab>)other.newLegalGrabList_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				newLegalGrabList_.AddEntriesFrom(ref input, _repeated_newLegalGrabList_codec);
			}
		}
	}
}
