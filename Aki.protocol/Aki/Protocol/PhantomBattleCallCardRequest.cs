using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleCallCardRequest)]
public sealed class PhantomBattleCallCardRequest : IMessage<PhantomBattleCallCardRequest>, IMessage, IEquatable<PhantomBattleCallCardRequest>, IDeepCloneable<PhantomBattleCallCardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EffectUidFieldNumber = 4;

	private int effectUid_;

	public const int SelectedCardUidFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_selectedCardUid_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> selectedCardUid_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RepeatedField<int> SelectedCardUid => selectedCardUid_;

	public static PhantomBattleCallCardRequest Create()
	{
		return new PhantomBattleCallCardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCallCardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCallCardRequest(PhantomBattleCallCardRequest other)
		: this()
	{
		effectUid_ = other.effectUid_;
		selectedCardUid_ = other.selectedCardUid_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCallCardRequest Clone()
	{
		return new PhantomBattleCallCardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCallCardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCallCardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EffectUid != other.EffectUid)
		{
			return false;
		}
		if (!selectedCardUid_.Equals(other.selectedCardUid_))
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
		if (EffectUid != 0)
		{
			num ^= EffectUid.GetHashCode();
		}
		num ^= ((object)selectedCardUid_).GetHashCode();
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
		if (EffectUid != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(EffectUid);
		}
		selectedCardUid_.WriteTo(ref output, _repeated_selectedCardUid_codec);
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
		if (EffectUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectUid);
		}
		num += selectedCardUid_.CalculateSize(_repeated_selectedCardUid_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCallCardRequest other)
	{
		if (other != null)
		{
			if (other.EffectUid != 0)
			{
				EffectUid = other.EffectUid;
			}
			selectedCardUid_.Add((IEnumerable<int>)other.selectedCardUid_);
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
			case 32u:
				EffectUid = input.ReadInt32();
				break;
			case 96u:
			case 98u:
				selectedCardUid_.AddEntriesFrom(ref input, _repeated_selectedCardUid_codec);
				break;
			}
		}
	}
}
