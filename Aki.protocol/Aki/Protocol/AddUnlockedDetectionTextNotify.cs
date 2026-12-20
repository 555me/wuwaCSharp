using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AddUnlockedDetectionTextNotify)]
public sealed class AddUnlockedDetectionTextNotify : IMessage<AddUnlockedDetectionTextNotify>, IMessage, IEquatable<AddUnlockedDetectionTextNotify>, IDeepCloneable<AddUnlockedDetectionTextNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockedDetectionTextIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_unlockedDetectionTextIds_codec = FieldCodec.ForSInt32(106u);

	private readonly RepeatedField<int> unlockedDetectionTextIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedDetectionTextIds => unlockedDetectionTextIds_;

	public static AddUnlockedDetectionTextNotify Create()
	{
		return new AddUnlockedDetectionTextNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddUnlockedDetectionTextNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddUnlockedDetectionTextNotify(AddUnlockedDetectionTextNotify other)
		: this()
	{
		unlockedDetectionTextIds_ = other.unlockedDetectionTextIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AddUnlockedDetectionTextNotify Clone()
	{
		return new AddUnlockedDetectionTextNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AddUnlockedDetectionTextNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AddUnlockedDetectionTextNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockedDetectionTextIds_.Equals(other.unlockedDetectionTextIds_))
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
		num ^= ((object)unlockedDetectionTextIds_).GetHashCode();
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
		unlockedDetectionTextIds_.WriteTo(ref output, _repeated_unlockedDetectionTextIds_codec);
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
		num += unlockedDetectionTextIds_.CalculateSize(_repeated_unlockedDetectionTextIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AddUnlockedDetectionTextNotify other)
	{
		if (other != null)
		{
			unlockedDetectionTextIds_.Add((IEnumerable<int>)other.unlockedDetectionTextIds_);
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
			if (num != 104 && num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				unlockedDetectionTextIds_.AddEntriesFrom(ref input, _repeated_unlockedDetectionTextIds_codec);
			}
		}
	}
}
