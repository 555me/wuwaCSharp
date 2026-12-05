using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class UnlockDetectionLabelInfo : IMessage<UnlockDetectionLabelInfo>, IMessage, IEquatable<UnlockDetectionLabelInfo>, IDeepCloneable<UnlockDetectionLabelInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockedGuideIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_unlockedGuideIds_codec = FieldCodec.ForSInt32(10u);

	private readonly RepeatedField<int> unlockedGuideIds_ = new RepeatedField<int>();

	public const int UnlockedDetectionTextIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_unlockedDetectionTextIds_codec = FieldCodec.ForSInt32(18u);

	private readonly RepeatedField<int> unlockedDetectionTextIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedGuideIds => unlockedGuideIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedDetectionTextIds => unlockedDetectionTextIds_;

	public static UnlockDetectionLabelInfo Create()
	{
		return new UnlockDetectionLabelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockDetectionLabelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockDetectionLabelInfo(UnlockDetectionLabelInfo other)
		: this()
	{
		unlockedGuideIds_ = other.unlockedGuideIds_.Clone();
		unlockedDetectionTextIds_ = other.unlockedDetectionTextIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockDetectionLabelInfo Clone()
	{
		return new UnlockDetectionLabelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as UnlockDetectionLabelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(UnlockDetectionLabelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockedGuideIds_.Equals(other.unlockedGuideIds_))
		{
			return false;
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
		num ^= ((object)unlockedGuideIds_).GetHashCode();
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
		unlockedGuideIds_.WriteTo(ref output, _repeated_unlockedGuideIds_codec);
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
		num += unlockedGuideIds_.CalculateSize(_repeated_unlockedGuideIds_codec);
		num += unlockedDetectionTextIds_.CalculateSize(_repeated_unlockedDetectionTextIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(UnlockDetectionLabelInfo other)
	{
		if (other != null)
		{
			unlockedGuideIds_.Add((IEnumerable<int>)other.unlockedGuideIds_);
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
			case 10u:
				unlockedGuideIds_.AddEntriesFrom(ref input, _repeated_unlockedGuideIds_codec);
				break;
			case 16u:
			case 18u:
				unlockedDetectionTextIds_.AddEntriesFrom(ref input, _repeated_unlockedDetectionTextIds_codec);
				break;
			}
		}
	}
}
