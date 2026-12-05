using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RacingBetMatchResponse)]
public sealed class RacingBetMatchResponse : IMessage<RacingBetMatchResponse>, IMessage, IEquatable<RacingBetMatchResponse>, IDeepCloneable<RacingBetMatchResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 4;

	private ErrorCode errorCode_;

	public const int ActivityIdFieldNumber = 3;

	private int activityId_;

	public const int LegMatchIdFieldNumber = 14;

	private int legMatchId_;

	public const int DangoInfoFieldNumber = 9;

	private static readonly FieldCodec<RacingBetsInstanceDangoInfo> _repeated_dangoInfo_codec = FieldCodec.ForMessage<RacingBetsInstanceDangoInfo>(74u, RacingBetsInstanceDangoInfo.Parser);

	private readonly RepeatedField<RacingBetsInstanceDangoInfo> dangoInfo_ = new RepeatedField<RacingBetsInstanceDangoInfo>();

	public const int RoundsFieldNumber = 13;

	private static readonly FieldCodec<RacingBetsMatchRound> _repeated_rounds_codec = FieldCodec.ForMessage<RacingBetsMatchRound>(106u, RacingBetsMatchRound.Parser);

	private readonly RepeatedField<RacingBetsMatchRound> rounds_ = new RepeatedField<RacingBetsMatchRound>();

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
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LegMatchId
	{
		get
		{
			return legMatchId_;
		}
		set
		{
			legMatchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RacingBetsInstanceDangoInfo> DangoInfo => dangoInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RacingBetsMatchRound> Rounds => rounds_;

	public static RacingBetMatchResponse Create()
	{
		return new RacingBetMatchResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetMatchResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetMatchResponse(RacingBetMatchResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		activityId_ = other.activityId_;
		legMatchId_ = other.legMatchId_;
		dangoInfo_ = other.dangoInfo_.Clone();
		rounds_ = other.rounds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetMatchResponse Clone()
	{
		return new RacingBetMatchResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetMatchResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetMatchResponse other)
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
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (LegMatchId != other.LegMatchId)
		{
			return false;
		}
		if (!dangoInfo_.Equals(other.dangoInfo_))
		{
			return false;
		}
		if (!rounds_.Equals(other.rounds_))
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (LegMatchId != 0)
		{
			num ^= LegMatchId.GetHashCode();
		}
		num ^= ((object)dangoInfo_).GetHashCode();
		num ^= ((object)rounds_).GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ActivityId);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ErrorCode);
		}
		dangoInfo_.WriteTo(ref output, _repeated_dangoInfo_codec);
		rounds_.WriteTo(ref output, _repeated_rounds_codec);
		if (LegMatchId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(LegMatchId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (LegMatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LegMatchId);
		}
		num += dangoInfo_.CalculateSize(_repeated_dangoInfo_codec);
		num += rounds_.CalculateSize(_repeated_rounds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetMatchResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.LegMatchId != 0)
			{
				LegMatchId = other.LegMatchId;
			}
			dangoInfo_.Add((IEnumerable<RacingBetsInstanceDangoInfo>)other.dangoInfo_);
			rounds_.Add((IEnumerable<RacingBetsMatchRound>)other.rounds_);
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
			case 24u:
				ActivityId = input.ReadInt32();
				break;
			case 32u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 74u:
				dangoInfo_.AddEntriesFrom(ref input, _repeated_dangoInfo_codec);
				break;
			case 106u:
				rounds_.AddEntriesFrom(ref input, _repeated_rounds_codec);
				break;
			case 112u:
				LegMatchId = input.ReadInt32();
				break;
			}
		}
	}
}
