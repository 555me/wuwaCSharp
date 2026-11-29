using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RhythmSettleResponse)]
public sealed class RhythmSettleResponse : IMessage<RhythmSettleResponse>, IMessage, IEquatable<RhythmSettleResponse>, IDeepCloneable<RhythmSettleResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 6;

	private ErrorCode errCode_;

	public const int PayloadFieldNumber = 11;

	private RhythmResultPayload payload_;

	public const int BestScoreFlagFieldNumber = 13;

	private bool bestScoreFlag_;

	public const int BestScoreFieldNumber = 8;

	private int bestScore_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool BestScoreFlag
	{
		get
		{
			return bestScoreFlag_;
		}
		set
		{
			bestScoreFlag_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BestScore
	{
		get
		{
			return bestScore_;
		}
		set
		{
			bestScore_ = value;
		}
	}

	public static RhythmSettleResponse Create()
	{
		return new RhythmSettleResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSettleResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSettleResponse(RhythmSettleResponse other)
		: this()
	{
		errCode_ = other.errCode_;
		payload_ = ((other.payload_ != null) ? other.payload_.Clone() : null);
		bestScoreFlag_ = other.bestScoreFlag_;
		bestScore_ = other.bestScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmSettleResponse Clone()
	{
		return new RhythmSettleResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmSettleResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmSettleResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
		}
		if (!object.Equals(Payload, other.Payload))
		{
			return false;
		}
		if (BestScoreFlag != other.BestScoreFlag)
		{
			return false;
		}
		if (BestScore != other.BestScore)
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
		if (ErrCode != ErrorCode.Success)
		{
			num ^= ErrCode.GetHashCode();
		}
		if (payload_ != null)
		{
			num ^= Payload.GetHashCode();
		}
		if (BestScoreFlag)
		{
			num ^= BestScoreFlag.GetHashCode();
		}
		if (BestScore != 0)
		{
			num ^= BestScore.GetHashCode();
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
		if (ErrCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)ErrCode);
		}
		if (BestScore != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(BestScore);
		}
		if (payload_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)Payload);
		}
		if (BestScoreFlag)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(BestScoreFlag);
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
		if (ErrCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrCode);
		}
		if (payload_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Payload);
		}
		if (BestScoreFlag)
		{
			num += 2;
		}
		if (BestScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BestScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RhythmSettleResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrCode != ErrorCode.Success)
		{
			ErrCode = other.ErrCode;
		}
		if (other.payload_ != null)
		{
			if (payload_ == null)
			{
				Payload = new RhythmResultPayload();
			}
			Payload.MergeFrom(other.Payload);
		}
		if (other.BestScoreFlag)
		{
			BestScoreFlag = other.BestScoreFlag;
		}
		if (other.BestScore != 0)
		{
			BestScore = other.BestScore;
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
			case 48u:
				ErrCode = (ErrorCode)input.ReadEnum();
				break;
			case 64u:
				BestScore = input.ReadInt32();
				break;
			case 90u:
				if (payload_ == null)
				{
					Payload = new RhythmResultPayload();
				}
				input.ReadMessage((IMessage)(object)Payload);
				break;
			case 104u:
				BestScoreFlag = input.ReadBool();
				break;
			}
		}
	}
}
