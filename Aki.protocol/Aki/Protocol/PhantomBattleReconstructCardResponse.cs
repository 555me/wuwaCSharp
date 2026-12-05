using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleReconstructCardResponse)]
public sealed class PhantomBattleReconstructCardResponse : IMessage<PhantomBattleReconstructCardResponse>, IMessage, IEquatable<PhantomBattleReconstructCardResponse>, IDeepCloneable<PhantomBattleReconstructCardResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 2;

	private ErrorCode errorCode_;

	public const int EffectUidFieldNumber = 13;

	private int effectUid_;

	public const int SelectedCardUidFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_selectedCardUid_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> selectedCardUid_ = new RepeatedField<int>();

	public const int HeapNumFieldNumber = 12;

	private int heapNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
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
	public RepeatedField<int> SelectedCardUid => selectedCardUid_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HeapNum
	{
		get
		{
			return heapNum_;
		}
		set
		{
			heapNum_ = value;
		}
	}

	public static PhantomBattleReconstructCardResponse Create()
	{
		return new PhantomBattleReconstructCardResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstructCardResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstructCardResponse(PhantomBattleReconstructCardResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		effectUid_ = other.effectUid_;
		selectedCardUid_ = other.selectedCardUid_.Clone();
		heapNum_ = other.heapNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleReconstructCardResponse Clone()
	{
		return new PhantomBattleReconstructCardResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleReconstructCardResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleReconstructCardResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (EffectUid != other.EffectUid)
		{
			return false;
		}
		if (!selectedCardUid_.Equals(other.selectedCardUid_))
		{
			return false;
		}
		if (HeapNum != other.HeapNum)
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (EffectUid != 0)
		{
			num ^= EffectUid.GetHashCode();
		}
		num ^= ((object)selectedCardUid_).GetHashCode();
		if (HeapNum != 0)
		{
			num ^= HeapNum.GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ErrorCode);
		}
		if (HeapNum != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(HeapNum);
		}
		if (EffectUid != 0)
		{
			output.WriteRawTag((byte)104);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (EffectUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectUid);
		}
		num += selectedCardUid_.CalculateSize(_repeated_selectedCardUid_codec);
		if (HeapNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeapNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleReconstructCardResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.EffectUid != 0)
			{
				EffectUid = other.EffectUid;
			}
			selectedCardUid_.Add((IEnumerable<int>)other.selectedCardUid_);
			if (other.HeapNum != 0)
			{
				HeapNum = other.HeapNum;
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
			case 16u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 96u:
				HeapNum = input.ReadInt32();
				break;
			case 104u:
				EffectUid = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				selectedCardUid_.AddEntriesFrom(ref input, _repeated_selectedCardUid_codec);
				break;
			}
		}
	}
}
