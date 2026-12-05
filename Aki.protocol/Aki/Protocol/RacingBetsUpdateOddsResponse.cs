using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RacingBetsUpdateOddsResponse)]
public sealed class RacingBetsUpdateOddsResponse : IMessage<RacingBetsUpdateOddsResponse>, IMessage, IEquatable<RacingBetsUpdateOddsResponse>, IDeepCloneable<RacingBetsUpdateOddsResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 15;

	private ErrorCode errorCode_;

	public const int ActivityIdFieldNumber = 8;

	private int activityId_;

	public const int LegMatchIdFieldNumber = 10;

	private int legMatchId_;

	public const int OddsVersionFieldNumber = 7;

	private string oddsVersion_ = "";

	public const int DangoInfoFieldNumber = 4;

	private static readonly FieldCodec<RacingBetsDangoInfo> _repeated_dangoInfo_codec = FieldCodec.ForMessage<RacingBetsDangoInfo>(34u, RacingBetsDangoInfo.Parser);

	private readonly RepeatedField<RacingBetsDangoInfo> dangoInfo_ = new RepeatedField<RacingBetsDangoInfo>();

	public const int NextOddsTimeFieldNumber = 11;

	private long nextOddsTime_;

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
	public string OddsVersion
	{
		get
		{
			return oddsVersion_;
		}
		set
		{
			oddsVersion_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RacingBetsDangoInfo> DangoInfo => dangoInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NextOddsTime
	{
		get
		{
			return nextOddsTime_;
		}
		set
		{
			nextOddsTime_ = value;
		}
	}

	public static RacingBetsUpdateOddsResponse Create()
	{
		return new RacingBetsUpdateOddsResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsUpdateOddsResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsUpdateOddsResponse(RacingBetsUpdateOddsResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		activityId_ = other.activityId_;
		legMatchId_ = other.legMatchId_;
		oddsVersion_ = other.oddsVersion_;
		dangoInfo_ = other.dangoInfo_.Clone();
		nextOddsTime_ = other.nextOddsTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsUpdateOddsResponse Clone()
	{
		return new RacingBetsUpdateOddsResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsUpdateOddsResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsUpdateOddsResponse other)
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
		if (OddsVersion != other.OddsVersion)
		{
			return false;
		}
		if (!dangoInfo_.Equals(other.dangoInfo_))
		{
			return false;
		}
		if (NextOddsTime != other.NextOddsTime)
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
		if (OddsVersion.Length != 0)
		{
			num ^= OddsVersion.GetHashCode();
		}
		num ^= ((object)dangoInfo_).GetHashCode();
		if (NextOddsTime != 0L)
		{
			num ^= NextOddsTime.GetHashCode();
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
		dangoInfo_.WriteTo(ref output, _repeated_dangoInfo_codec);
		if (OddsVersion.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteString(OddsVersion);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ActivityId);
		}
		if (LegMatchId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(LegMatchId);
		}
		if (NextOddsTime != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(NextOddsTime);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)120);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (LegMatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LegMatchId);
		}
		if (OddsVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OddsVersion);
		}
		num += dangoInfo_.CalculateSize(_repeated_dangoInfo_codec);
		if (NextOddsTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextOddsTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsUpdateOddsResponse other)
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
			if (other.OddsVersion.Length != 0)
			{
				OddsVersion = other.OddsVersion;
			}
			dangoInfo_.Add((IEnumerable<RacingBetsDangoInfo>)other.dangoInfo_);
			if (other.NextOddsTime != 0L)
			{
				NextOddsTime = other.NextOddsTime;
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
			case 34u:
				dangoInfo_.AddEntriesFrom(ref input, _repeated_dangoInfo_codec);
				break;
			case 58u:
				OddsVersion = input.ReadString();
				break;
			case 64u:
				ActivityId = input.ReadInt32();
				break;
			case 80u:
				LegMatchId = input.ReadInt32();
				break;
			case 88u:
				NextOddsTime = input.ReadInt64();
				break;
			case 120u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
