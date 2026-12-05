using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RacingBetMatchActionResponse)]
public sealed class RacingBetMatchActionResponse : IMessage<RacingBetMatchActionResponse>, IMessage, IEquatable<RacingBetMatchActionResponse>, IDeepCloneable<RacingBetMatchActionResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 12;

	private ErrorCode errorCode_;

	public const int ActivityIdFieldNumber = 3;

	private int activityId_;

	public const int LegMatchIdFieldNumber = 2;

	private int legMatchId_;

	public const int DangoInfoFieldNumber = 15;

	private static readonly FieldCodec<RacingBetsInstanceDangoInfo> _repeated_dangoInfo_codec = FieldCodec.ForMessage<RacingBetsInstanceDangoInfo>(122u, RacingBetsInstanceDangoInfo.Parser);

	private readonly RepeatedField<RacingBetsInstanceDangoInfo> dangoInfo_ = new RepeatedField<RacingBetsInstanceDangoInfo>();

	public const int RoundsFieldNumber = 4;

	private static readonly FieldCodec<RacingBetsMatchRoundInfo> _repeated_rounds_codec = FieldCodec.ForMessage<RacingBetsMatchRoundInfo>(34u, RacingBetsMatchRoundInfo.Parser);

	private readonly RepeatedField<RacingBetsMatchRoundInfo> rounds_ = new RepeatedField<RacingBetsMatchRoundInfo>();

	public const int ReplayFieldNumber = 11;

	private bool replay_;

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
	public RepeatedField<RacingBetsMatchRoundInfo> Rounds => rounds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Replay
	{
		get
		{
			return replay_;
		}
		set
		{
			replay_ = value;
		}
	}

	public static RacingBetMatchActionResponse Create()
	{
		return new RacingBetMatchActionResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetMatchActionResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetMatchActionResponse(RacingBetMatchActionResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		activityId_ = other.activityId_;
		legMatchId_ = other.legMatchId_;
		dangoInfo_ = other.dangoInfo_.Clone();
		rounds_ = other.rounds_.Clone();
		replay_ = other.replay_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetMatchActionResponse Clone()
	{
		return new RacingBetMatchActionResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetMatchActionResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetMatchActionResponse other)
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
		if (Replay != other.Replay)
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
		if (Replay)
		{
			num ^= Replay.GetHashCode();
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
		if (LegMatchId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LegMatchId);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ActivityId);
		}
		rounds_.WriteTo(ref output, _repeated_rounds_codec);
		if (Replay)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(Replay);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)ErrorCode);
		}
		dangoInfo_.WriteTo(ref output, _repeated_dangoInfo_codec);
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
		if (Replay)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetMatchActionResponse other)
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
			rounds_.Add((IEnumerable<RacingBetsMatchRoundInfo>)other.rounds_);
			if (other.Replay)
			{
				Replay = other.Replay;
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
				LegMatchId = input.ReadInt32();
				break;
			case 24u:
				ActivityId = input.ReadInt32();
				break;
			case 34u:
				rounds_.AddEntriesFrom(ref input, _repeated_rounds_codec);
				break;
			case 88u:
				Replay = input.ReadBool();
				break;
			case 96u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 122u:
				dangoInfo_.AddEntriesFrom(ref input, _repeated_dangoInfo_codec);
				break;
			}
		}
	}
}
