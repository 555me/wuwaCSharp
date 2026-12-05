using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DollGrabStopResponse)]
public sealed class DollGrabStopResponse : IMessage<DollGrabStopResponse>, IMessage, IEquatable<DollGrabStopResponse>, IDeepCloneable<DollGrabStopResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 6;

	private ErrorCode errorCode_;

	public const int SessionScoreFieldNumber = 13;

	private int sessionScore_;

	public const int HighScoreFieldNumber = 2;

	private int highScore_;

	public const int AccumulatedScoreFieldNumber = 5;

	private int accumulatedScore_;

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
	public int SessionScore
	{
		get
		{
			return sessionScore_;
		}
		set
		{
			sessionScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HighScore
	{
		get
		{
			return highScore_;
		}
		set
		{
			highScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AccumulatedScore
	{
		get
		{
			return accumulatedScore_;
		}
		set
		{
			accumulatedScore_ = value;
		}
	}

	public static DollGrabStopResponse Create()
	{
		return new DollGrabStopResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollGrabStopResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollGrabStopResponse(DollGrabStopResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		sessionScore_ = other.sessionScore_;
		highScore_ = other.highScore_;
		accumulatedScore_ = other.accumulatedScore_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollGrabStopResponse Clone()
	{
		return new DollGrabStopResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DollGrabStopResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DollGrabStopResponse other)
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
		if (SessionScore != other.SessionScore)
		{
			return false;
		}
		if (HighScore != other.HighScore)
		{
			return false;
		}
		if (AccumulatedScore != other.AccumulatedScore)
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
		if (SessionScore != 0)
		{
			num ^= SessionScore.GetHashCode();
		}
		if (HighScore != 0)
		{
			num ^= HighScore.GetHashCode();
		}
		if (AccumulatedScore != 0)
		{
			num ^= AccumulatedScore.GetHashCode();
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
		if (HighScore != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HighScore);
		}
		if (AccumulatedScore != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(AccumulatedScore);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)ErrorCode);
		}
		if (SessionScore != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(SessionScore);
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
		if (SessionScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SessionScore);
		}
		if (HighScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HighScore);
		}
		if (AccumulatedScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AccumulatedScore);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DollGrabStopResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.SessionScore != 0)
			{
				SessionScore = other.SessionScore;
			}
			if (other.HighScore != 0)
			{
				HighScore = other.HighScore;
			}
			if (other.AccumulatedScore != 0)
			{
				AccumulatedScore = other.AccumulatedScore;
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
				HighScore = input.ReadInt32();
				break;
			case 40u:
				AccumulatedScore = input.ReadInt32();
				break;
			case 48u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 104u:
				SessionScore = input.ReadInt32();
				break;
			}
		}
	}
}
