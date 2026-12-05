using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleCallCardResponse)]
public sealed class PhantomBattleCallCardResponse : IMessage<PhantomBattleCallCardResponse>, IMessage, IEquatable<PhantomBattleCallCardResponse>, IDeepCloneable<PhantomBattleCallCardResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int EffectUidFieldNumber = 9;

	private int effectUid_;

	public const int PhantomBattleFighterInfoFieldNumber = 2;

	private static readonly FieldCodec<PhantomBattleFighterInfo> _repeated_phantomBattleFighterInfo_codec = FieldCodec.ForMessage<PhantomBattleFighterInfo>(18u, Aki.Protocol.PhantomBattleFighterInfo.Parser);

	private readonly RepeatedField<PhantomBattleFighterInfo> phantomBattleFighterInfo_ = new RepeatedField<PhantomBattleFighterInfo>();

	public const int HeapNumFieldNumber = 11;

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
	public RepeatedField<PhantomBattleFighterInfo> PhantomBattleFighterInfo => phantomBattleFighterInfo_;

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

	public static PhantomBattleCallCardResponse Create()
	{
		return new PhantomBattleCallCardResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCallCardResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCallCardResponse(PhantomBattleCallCardResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		effectUid_ = other.effectUid_;
		phantomBattleFighterInfo_ = other.phantomBattleFighterInfo_.Clone();
		heapNum_ = other.heapNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCallCardResponse Clone()
	{
		return new PhantomBattleCallCardResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCallCardResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCallCardResponse other)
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
		if (!phantomBattleFighterInfo_.Equals(other.phantomBattleFighterInfo_))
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
		num ^= ((object)phantomBattleFighterInfo_).GetHashCode();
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
		phantomBattleFighterInfo_.WriteTo(ref output, _repeated_phantomBattleFighterInfo_codec);
		if (EffectUid != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(EffectUid);
		}
		if (HeapNum != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(HeapNum);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (EffectUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectUid);
		}
		num += phantomBattleFighterInfo_.CalculateSize(_repeated_phantomBattleFighterInfo_codec);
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
	public void MergeFrom(PhantomBattleCallCardResponse other)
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
			phantomBattleFighterInfo_.Add((IEnumerable<PhantomBattleFighterInfo>)other.phantomBattleFighterInfo_);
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
			case 18u:
				phantomBattleFighterInfo_.AddEntriesFrom(ref input, _repeated_phantomBattleFighterInfo_codec);
				break;
			case 72u:
				EffectUid = input.ReadInt32();
				break;
			case 88u:
				HeapNum = input.ReadInt32();
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
