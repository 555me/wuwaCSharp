using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RacingBetMatchRoundActionResponse)]
public sealed class RacingBetMatchRoundActionResponse : IMessage<RacingBetMatchRoundActionResponse>, IMessage, IEquatable<RacingBetMatchRoundActionResponse>, IDeepCloneable<RacingBetMatchRoundActionResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 15;

	private ErrorCode errorCode_;

	public const int RoundsFieldNumber = 6;

	private RacingBetsMatchRoundInfo rounds_;

	public const int DangoInfoFieldNumber = 14;

	private static readonly FieldCodec<RacingBetsInstanceDangoInfo> _repeated_dangoInfo_codec = FieldCodec.ForMessage<RacingBetsInstanceDangoInfo>(114u, RacingBetsInstanceDangoInfo.Parser);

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
	public RacingBetsMatchRoundInfo Rounds
	{
		get
		{
			return rounds_;
		}
		set
		{
			rounds_ = value;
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

	public static RacingBetMatchRoundActionResponse Create()
	{
		return new RacingBetMatchRoundActionResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetMatchRoundActionResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetMatchRoundActionResponse(RacingBetMatchRoundActionResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		rounds_ = ((other.rounds_ != null) ? other.rounds_.Clone() : null);
		dangoInfo_ = other.dangoInfo_.Clone();
		isResultRound_ = other.isResultRound_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetMatchRoundActionResponse Clone()
	{
		return new RacingBetMatchRoundActionResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetMatchRoundActionResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetMatchRoundActionResponse other)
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
		if (!object.Equals(Rounds, other.Rounds))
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
		if (rounds_ != null)
		{
			num ^= Rounds.GetHashCode();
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
		if (IsResultRound)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsResultRound);
		}
		if (rounds_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Rounds);
		}
		dangoInfo_.WriteTo(ref output, _repeated_dangoInfo_codec);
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
		if (rounds_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rounds);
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
	public void MergeFrom(RacingBetMatchRoundActionResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.rounds_ != null)
		{
			if (rounds_ == null)
			{
				Rounds = new RacingBetsMatchRoundInfo();
			}
			Rounds.MergeFrom(other.Rounds);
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
			case 40u:
				IsResultRound = input.ReadBool();
				break;
			case 50u:
				if (rounds_ == null)
				{
					Rounds = new RacingBetsMatchRoundInfo();
				}
				input.ReadMessage((IMessage)(object)Rounds);
				break;
			case 114u:
				dangoInfo_.AddEntriesFrom(ref input, _repeated_dangoInfo_codec);
				break;
			case 120u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
