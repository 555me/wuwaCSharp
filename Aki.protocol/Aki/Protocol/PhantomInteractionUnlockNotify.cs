using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomInteractionUnlockNotify)]
public sealed class PhantomInteractionUnlockNotify : IMessage<PhantomInteractionUnlockNotify>, IMessage, IEquatable<PhantomInteractionUnlockNotify>, IDeepCloneable<PhantomInteractionUnlockNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockIllustratedPhantomsFieldNumber = 15;

	private static readonly FieldCodec<UnlockIllustratedPhantom> _repeated_unlockIllustratedPhantoms_codec = FieldCodec.ForMessage<UnlockIllustratedPhantom>(122u, UnlockIllustratedPhantom.Parser);

	private readonly RepeatedField<UnlockIllustratedPhantom> unlockIllustratedPhantoms_ = new RepeatedField<UnlockIllustratedPhantom>();

	public const int EquipedMonsterIdsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_equipedMonsterIds_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> equipedMonsterIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<UnlockIllustratedPhantom> UnlockIllustratedPhantoms => unlockIllustratedPhantoms_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> EquipedMonsterIds => equipedMonsterIds_;

	public static PhantomInteractionUnlockNotify Create()
	{
		return new PhantomInteractionUnlockNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomInteractionUnlockNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomInteractionUnlockNotify(PhantomInteractionUnlockNotify other)
		: this()
	{
		unlockIllustratedPhantoms_ = other.unlockIllustratedPhantoms_.Clone();
		equipedMonsterIds_ = other.equipedMonsterIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomInteractionUnlockNotify Clone()
	{
		return new PhantomInteractionUnlockNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomInteractionUnlockNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomInteractionUnlockNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockIllustratedPhantoms_.Equals(other.unlockIllustratedPhantoms_))
		{
			return false;
		}
		if (!equipedMonsterIds_.Equals(other.equipedMonsterIds_))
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
		num ^= ((object)unlockIllustratedPhantoms_).GetHashCode();
		num ^= ((object)equipedMonsterIds_).GetHashCode();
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
		equipedMonsterIds_.WriteTo(ref output, _repeated_equipedMonsterIds_codec);
		unlockIllustratedPhantoms_.WriteTo(ref output, _repeated_unlockIllustratedPhantoms_codec);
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
		num += unlockIllustratedPhantoms_.CalculateSize(_repeated_unlockIllustratedPhantoms_codec);
		num += equipedMonsterIds_.CalculateSize(_repeated_equipedMonsterIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomInteractionUnlockNotify other)
	{
		if (other != null)
		{
			unlockIllustratedPhantoms_.Add((IEnumerable<UnlockIllustratedPhantom>)other.unlockIllustratedPhantoms_);
			equipedMonsterIds_.Add((IEnumerable<int>)other.equipedMonsterIds_);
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
			case 112u:
			case 114u:
				equipedMonsterIds_.AddEntriesFrom(ref input, _repeated_equipedMonsterIds_codec);
				break;
			case 122u:
				unlockIllustratedPhantoms_.AddEntriesFrom(ref input, _repeated_unlockIllustratedPhantoms_codec);
				break;
			}
		}
	}
}
