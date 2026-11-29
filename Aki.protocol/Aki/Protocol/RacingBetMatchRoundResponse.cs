using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RacingBetMatchRoundResponse)]
public sealed class RacingBetMatchRoundResponse : IMessage<RacingBetMatchRoundResponse>, IMessage, IEquatable<RacingBetMatchRoundResponse>, IDeepCloneable<RacingBetMatchRoundResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 4;

	private ErrorCode errorCode_;

	public const int RoundFieldNumber = 10;

	private RacingBetsMatchRound round_;

	public const int DangoInfoFieldNumber = 6;

	private static readonly FieldCodec<RacingBetsInstanceDangoInfo> _repeated_dangoInfo_codec = FieldCodec.ForMessage<RacingBetsInstanceDangoInfo>(50u, RacingBetsInstanceDangoInfo.Parser);

	private readonly RepeatedField<RacingBetsInstanceDangoInfo> dangoInfo_ = new RepeatedField<RacingBetsInstanceDangoInfo>();

	public const int IsResultRoundFieldNumber = 5;

	private bool isResultRound_;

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
	public RacingBetsMatchRound Round
	{
		get
		{
			return round_;
		}
		set
		{
			round_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RacingBetsInstanceDangoInfo> DangoInfo => dangoInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsResultRound
	{
		get
		{
			return isResultRound_;
		}
		set
		{
			isResultRound_ = value;
		}
	}

	public static RacingBetMatchRoundResponse Create()
	{
		return new RacingBetMatchRoundResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetMatchRoundResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetMatchRoundResponse(RacingBetMatchRoundResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		round_ = ((other.round_ != null) ? other.round_.Clone() : null);
		dangoInfo_ = other.dangoInfo_.Clone();
		isResultRound_ = other.isResultRound_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetMatchRoundResponse Clone()
	{
		return new RacingBetMatchRoundResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetMatchRoundResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetMatchRoundResponse other)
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
		if (!object.Equals(Round, other.Round))
		{
			return false;
		}
		if (!dangoInfo_.Equals(other.dangoInfo_))
		{
			return false;
		}
		if (IsResultRound != other.IsResultRound)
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
		if (round_ != null)
		{
			num ^= Round.GetHashCode();
		}
		num ^= ((object)dangoInfo_).GetHashCode();
		if (IsResultRound)
		{
			num ^= IsResultRound.GetHashCode();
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
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ErrorCode);
		}
		if (IsResultRound)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsResultRound);
		}
		dangoInfo_.WriteTo(ref output, _repeated_dangoInfo_codec);
		if (round_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)Round);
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
		if (round_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Round);
		}
		num += dangoInfo_.CalculateSize(_repeated_dangoInfo_codec);
		if (IsResultRound)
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
	public void MergeFrom(RacingBetMatchRoundResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.round_ != null)
		{
			if (round_ == null)
			{
				Round = new RacingBetsMatchRound();
			}
			Round.MergeFrom(other.Round);
		}
		dangoInfo_.Add((IEnumerable<RacingBetsInstanceDangoInfo>)other.dangoInfo_);
		if (other.IsResultRound)
		{
			IsResultRound = other.IsResultRound;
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
			case 32u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 40u:
				IsResultRound = input.ReadBool();
				break;
			case 50u:
				dangoInfo_.AddEntriesFrom(ref input, _repeated_dangoInfo_codec);
				break;
			case 82u:
				if (round_ == null)
				{
					Round = new RacingBetsMatchRound();
				}
				input.ReadMessage((IMessage)(object)Round);
				break;
			}
		}
	}
}
