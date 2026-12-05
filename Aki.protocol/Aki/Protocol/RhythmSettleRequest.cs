using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RhythmSettleRequest)]
public sealed class RhythmSettleRequest : IMessage<RhythmSettleRequest>, IMessage, IEquatable<RhythmSettleRequest>, IDeepCloneable<RhythmSettleRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SubLevelIdFieldNumber = 6;

	private int subLevelId_;

	public const int SettleReasonFieldNumber = 3;

	private RhythmSettleReasonPb settleReason_;

	public const int PayloadFieldNumber = 15;

	private RhythmResultPayload payload_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SubLevelId
	{
		get
		{
			return subLevelId_;
		}
		set
		{
			subLevelId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSettleReasonPb SettleReason
	{
		get
		{
			return settleReason_;
		}
		set
		{
			settleReason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmResultPayload Payload
	{
		get
		{
			return payload_;
		}
		set
		{
			payload_ = value;
		}
	}

	public static RhythmSettleRequest Create()
	{
		return new RhythmSettleRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSettleRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSettleRequest(RhythmSettleRequest other)
		: this()
	{
		subLevelId_ = other.subLevelId_;
		settleReason_ = other.settleReason_;
		payload_ = ((other.payload_ != null) ? other.payload_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSettleRequest Clone()
	{
		return new RhythmSettleRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmSettleRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmSettleRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SubLevelId != other.SubLevelId)
		{
			return false;
		}
		if (SettleReason != other.SettleReason)
		{
			return false;
		}
		if (!object.Equals(Payload, other.Payload))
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
		if (SubLevelId != 0)
		{
			num ^= SubLevelId.GetHashCode();
		}
		if (SettleReason != RhythmSettleReasonPb.Complete)
		{
			num ^= SettleReason.GetHashCode();
		}
		if (payload_ != null)
		{
			num ^= Payload.GetHashCode();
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
		if (SettleReason != RhythmSettleReasonPb.Complete)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)SettleReason);
		}
		if (SubLevelId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(SubLevelId);
		}
		if (payload_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)Payload);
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
		if (SubLevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubLevelId);
		}
		if (SettleReason != RhythmSettleReasonPb.Complete)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SettleReason);
		}
		if (payload_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Payload);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RhythmSettleRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SubLevelId != 0)
		{
			SubLevelId = other.SubLevelId;
		}
		if (other.SettleReason != RhythmSettleReasonPb.Complete)
		{
			SettleReason = other.SettleReason;
		}
		if (other.payload_ != null)
		{
			if (payload_ == null)
			{
				Payload = new RhythmResultPayload();
			}
			Payload.MergeFrom(other.Payload);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 24u:
				SettleReason = (RhythmSettleReasonPb)input.ReadEnum();
				break;
			case 48u:
				SubLevelId = input.ReadInt32();
				break;
			case 122u:
				if (payload_ == null)
				{
					Payload = new RhythmResultPayload();
				}
				input.ReadMessage((IMessage)(object)Payload);
				break;
			}
		}
	}
}
