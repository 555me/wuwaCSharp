using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleReconstructCardRequest)]
public sealed class PhantomBattleReconstructCardRequest : IMessage<PhantomBattleReconstructCardRequest>, IMessage, IEquatable<PhantomBattleReconstructCardRequest>, IDeepCloneable<PhantomBattleReconstructCardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EffectUidFieldNumber = 7;

	private int effectUid_;

	public const int SelectedCardUidFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_selectedCardUid_codec = FieldCodec.ForInt32(82u);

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

	public static PhantomBattleReconstructCardRequest Create()
	{
		return new PhantomBattleReconstructCardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstructCardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstructCardRequest(PhantomBattleReconstructCardRequest other)
		: this()
	{
		effectUid_ = other.effectUid_;
		selectedCardUid_ = other.selectedCardUid_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstructCardRequest Clone()
	{
		return new PhantomBattleReconstructCardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleReconstructCardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleReconstructCardRequest other)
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
			output.WriteRawTag((byte)56);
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
	public void MergeFrom(PhantomBattleReconstructCardRequest other)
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
			case 56u:
				EffectUid = input.ReadInt32();
				break;
			case 80u:
			case 82u:
				selectedCardUid_.AddEntriesFrom(ref input, _repeated_selectedCardUid_codec);
				break;
			}
		}
	}
}
