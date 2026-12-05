using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleReconstructCardNotify)]
public sealed class PhantomBattleReconstructCardNotify : IMessage<PhantomBattleReconstructCardNotify>, IMessage, IEquatable<PhantomBattleReconstructCardNotify>, IDeepCloneable<PhantomBattleReconstructCardNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OwnerCardUidFieldNumber = 15;

	private int ownerCardUid_;

	public const int EffectUidFieldNumber = 4;

	private int effectUid_;

	public const int SelectedCardListFieldNumber = 3;

	private static readonly FieldCodec<PhantomBattleHandCardInfo> _repeated_selectedCardList_codec = FieldCodec.ForMessage<PhantomBattleHandCardInfo>(26u, PhantomBattleHandCardInfo.Parser);

	private readonly RepeatedField<PhantomBattleHandCardInfo> selectedCardList_ = new RepeatedField<PhantomBattleHandCardInfo>();

	public const int CanSelectNumFieldNumber = 12;

	private int canSelectNum_;

	public const int CardFromFieldNumber = 9;

	private PhantomBattleSelectedCardFromType cardFrom_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OwnerCardUid
	{
		get
		{
			return ownerCardUid_;
		}
		set
		{
			ownerCardUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EffectUid
	{
		get
		{
			return effectUid_;
		}
		set
		{
			effectUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PhantomBattleHandCardInfo> SelectedCardList => selectedCardList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CanSelectNum
	{
		get
		{
			return canSelectNum_;
		}
		set
		{
			canSelectNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSelectedCardFromType CardFrom
	{
		get
		{
			return cardFrom_;
		}
		set
		{
			cardFrom_ = value;
		}
	}

	public static PhantomBattleReconstructCardNotify Create()
	{
		return new PhantomBattleReconstructCardNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstructCardNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstructCardNotify(PhantomBattleReconstructCardNotify other)
		: this()
	{
		ownerCardUid_ = other.ownerCardUid_;
		effectUid_ = other.effectUid_;
		selectedCardList_ = other.selectedCardList_.Clone();
		canSelectNum_ = other.canSelectNum_;
		cardFrom_ = other.cardFrom_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstructCardNotify Clone()
	{
		return new PhantomBattleReconstructCardNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleReconstructCardNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleReconstructCardNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OwnerCardUid != other.OwnerCardUid)
		{
			return false;
		}
		if (EffectUid != other.EffectUid)
		{
			return false;
		}
		if (!selectedCardList_.Equals(other.selectedCardList_))
		{
			return false;
		}
		if (CanSelectNum != other.CanSelectNum)
		{
			return false;
		}
		if (CardFrom != other.CardFrom)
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
		if (OwnerCardUid != 0)
		{
			num ^= OwnerCardUid.GetHashCode();
		}
		if (EffectUid != 0)
		{
			num ^= EffectUid.GetHashCode();
		}
		num ^= ((object)selectedCardList_).GetHashCode();
		if (CanSelectNum != 0)
		{
			num ^= CanSelectNum.GetHashCode();
		}
		if (CardFrom != PhantomBattleSelectedCardFromType.HandCard)
		{
			num ^= CardFrom.GetHashCode();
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
		selectedCardList_.WriteTo(ref output, _repeated_selectedCardList_codec);
		if (EffectUid != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(EffectUid);
		}
		if (CardFrom != PhantomBattleSelectedCardFromType.HandCard)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)CardFrom);
		}
		if (CanSelectNum != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(CanSelectNum);
		}
		if (OwnerCardUid != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(OwnerCardUid);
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
		if (OwnerCardUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OwnerCardUid);
		}
		if (EffectUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectUid);
		}
		num += selectedCardList_.CalculateSize(_repeated_selectedCardList_codec);
		if (CanSelectNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CanSelectNum);
		}
		if (CardFrom != PhantomBattleSelectedCardFromType.HandCard)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)CardFrom);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleReconstructCardNotify other)
	{
		if (other != null)
		{
			if (other.OwnerCardUid != 0)
			{
				OwnerCardUid = other.OwnerCardUid;
			}
			if (other.EffectUid != 0)
			{
				EffectUid = other.EffectUid;
			}
			selectedCardList_.Add((IEnumerable<PhantomBattleHandCardInfo>)other.selectedCardList_);
			if (other.CanSelectNum != 0)
			{
				CanSelectNum = other.CanSelectNum;
			}
			if (other.CardFrom != PhantomBattleSelectedCardFromType.HandCard)
			{
				CardFrom = other.CardFrom;
			}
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
			case 26u:
				selectedCardList_.AddEntriesFrom(ref input, _repeated_selectedCardList_codec);
				break;
			case 32u:
				EffectUid = input.ReadInt32();
				break;
			case 72u:
				CardFrom = (PhantomBattleSelectedCardFromType)input.ReadEnum();
				break;
			case 96u:
				CanSelectNum = input.ReadInt32();
				break;
			case 120u:
				OwnerCardUid = input.ReadInt32();
				break;
			}
		}
	}
}
