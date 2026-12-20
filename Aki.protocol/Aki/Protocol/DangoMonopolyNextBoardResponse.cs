using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DangoMonopolyNextBoardResponse)]
public sealed class DangoMonopolyNextBoardResponse : IMessage<DangoMonopolyNextBoardResponse>, IMessage, IEquatable<DangoMonopolyNextBoardResponse>, IDeepCloneable<DangoMonopolyNextBoardResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 8;

	private ErrorCode errorCode_;

	public const int BoardIdFieldNumber = 9;

	private int boardId_;

	public const int PropertyIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_propertyIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> propertyIds_ = new RepeatedField<int>();

	public const int BoardUnlockTimeFieldNumber = 15;

	private long boardUnlockTime_;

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
	public int BoardId
	{
		get
		{
			return boardId_;
		}
		set
		{
			boardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PropertyIds => propertyIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BoardUnlockTime
	{
		get
		{
			return boardUnlockTime_;
		}
		set
		{
			boardUnlockTime_ = value;
		}
	}

	public static DangoMonopolyNextBoardResponse Create()
	{
		return new DangoMonopolyNextBoardResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyNextBoardResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyNextBoardResponse(DangoMonopolyNextBoardResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		boardId_ = other.boardId_;
		propertyIds_ = other.propertyIds_.Clone();
		boardUnlockTime_ = other.boardUnlockTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyNextBoardResponse Clone()
	{
		return new DangoMonopolyNextBoardResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoMonopolyNextBoardResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoMonopolyNextBoardResponse other)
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
		if (BoardId != other.BoardId)
		{
			return false;
		}
		if (!propertyIds_.Equals(other.propertyIds_))
		{
			return false;
		}
		if (BoardUnlockTime != other.BoardUnlockTime)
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
		if (BoardId != 0)
		{
			num ^= BoardId.GetHashCode();
		}
		num ^= ((object)propertyIds_).GetHashCode();
		if (BoardUnlockTime != 0L)
		{
			num ^= BoardUnlockTime.GetHashCode();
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
		propertyIds_.WriteTo(ref output, _repeated_propertyIds_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)ErrorCode);
		}
		if (BoardId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(BoardId);
		}
		if (BoardUnlockTime != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(BoardUnlockTime);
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
		if (BoardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoardId);
		}
		num += propertyIds_.CalculateSize(_repeated_propertyIds_codec);
		if (BoardUnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BoardUnlockTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoMonopolyNextBoardResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.BoardId != 0)
			{
				BoardId = other.BoardId;
			}
			propertyIds_.Add((IEnumerable<int>)other.propertyIds_);
			if (other.BoardUnlockTime != 0L)
			{
				BoardUnlockTime = other.BoardUnlockTime;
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
			case 56u:
			case 58u:
				propertyIds_.AddEntriesFrom(ref input, _repeated_propertyIds_codec);
				break;
			case 64u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 72u:
				BoardId = input.ReadInt32();
				break;
			case 120u:
				BoardUnlockTime = input.ReadInt64();
				break;
			}
		}
	}
}
