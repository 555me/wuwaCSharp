using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MultiMapInfoNotify)]
public sealed class MultiMapInfoNotify : IMessage<MultiMapInfoNotify>, IMessage, IEquatable<MultiMapInfoNotify>, IDeepCloneable<MultiMapInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockMultiMapIdFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_unlockMultiMapId_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> unlockMultiMapId_ = new RepeatedField<int>();

	public const int UnlockBlockIdFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_unlockBlockId_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> unlockBlockId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockMultiMapId => unlockMultiMapId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockBlockId => unlockBlockId_;

	public static MultiMapInfoNotify Create()
	{
		return new MultiMapInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MultiMapInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MultiMapInfoNotify(MultiMapInfoNotify other)
		: this()
	{
		unlockMultiMapId_ = other.unlockMultiMapId_.Clone();
		unlockBlockId_ = other.unlockBlockId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MultiMapInfoNotify Clone()
	{
		return new MultiMapInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MultiMapInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MultiMapInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockMultiMapId_.Equals(other.unlockMultiMapId_))
		{
			return false;
		}
		if (!unlockBlockId_.Equals(other.unlockBlockId_))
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
		num ^= ((object)unlockMultiMapId_).GetHashCode();
		num ^= ((object)unlockBlockId_).GetHashCode();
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
		unlockBlockId_.WriteTo(ref output, _repeated_unlockBlockId_codec);
		unlockMultiMapId_.WriteTo(ref output, _repeated_unlockMultiMapId_codec);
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
		num += unlockMultiMapId_.CalculateSize(_repeated_unlockMultiMapId_codec);
		num += unlockBlockId_.CalculateSize(_repeated_unlockBlockId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MultiMapInfoNotify other)
	{
		if (other != null)
		{
			unlockMultiMapId_.Add((IEnumerable<int>)other.unlockMultiMapId_);
			unlockBlockId_.Add((IEnumerable<int>)other.unlockBlockId_);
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
			case 72u:
			case 74u:
				unlockBlockId_.AddEntriesFrom(ref input, _repeated_unlockBlockId_codec);
				break;
			case 112u:
			case 114u:
				unlockMultiMapId_.AddEntriesFrom(ref input, _repeated_unlockMultiMapId_codec);
				break;
			}
		}
	}
}
