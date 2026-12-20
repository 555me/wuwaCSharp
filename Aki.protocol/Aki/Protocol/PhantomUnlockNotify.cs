using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomUnlockNotify)]
public sealed class PhantomUnlockNotify : IMessage<PhantomUnlockNotify>, IMessage, IEquatable<PhantomUnlockNotify>, IDeepCloneable<PhantomUnlockNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockQualityItemListFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_unlockQualityItemList_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> unlockQualityItemList_ = new RepeatedField<int>();

	public const int UnlockMonsterItemListFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_unlockMonsterItemList_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> unlockMonsterItemList_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockQualityItemList => unlockQualityItemList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockMonsterItemList => unlockMonsterItemList_;

	public static PhantomUnlockNotify Create()
	{
		return new PhantomUnlockNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomUnlockNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomUnlockNotify(PhantomUnlockNotify other)
		: this()
	{
		unlockQualityItemList_ = other.unlockQualityItemList_.Clone();
		unlockMonsterItemList_ = other.unlockMonsterItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomUnlockNotify Clone()
	{
		return new PhantomUnlockNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomUnlockNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomUnlockNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockQualityItemList_.Equals(other.unlockQualityItemList_))
		{
			return false;
		}
		if (!unlockMonsterItemList_.Equals(other.unlockMonsterItemList_))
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
		num ^= ((object)unlockQualityItemList_).GetHashCode();
		num ^= ((object)unlockMonsterItemList_).GetHashCode();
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
		unlockQualityItemList_.WriteTo(ref output, _repeated_unlockQualityItemList_codec);
		unlockMonsterItemList_.WriteTo(ref output, _repeated_unlockMonsterItemList_codec);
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
		num += unlockQualityItemList_.CalculateSize(_repeated_unlockQualityItemList_codec);
		num += unlockMonsterItemList_.CalculateSize(_repeated_unlockMonsterItemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomUnlockNotify other)
	{
		if (other != null)
		{
			unlockQualityItemList_.Add((IEnumerable<int>)other.unlockQualityItemList_);
			unlockMonsterItemList_.Add((IEnumerable<int>)other.unlockMonsterItemList_);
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
			case 48u:
			case 50u:
				unlockQualityItemList_.AddEntriesFrom(ref input, _repeated_unlockQualityItemList_codec);
				break;
			case 88u:
			case 90u:
				unlockMonsterItemList_.AddEntriesFrom(ref input, _repeated_unlockMonsterItemList_codec);
				break;
			}
		}
	}
}
