using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BattlePassTaskResponse)]
public sealed class BattlePassTaskResponse : IMessage<BattlePassTaskResponse>, IMessage, IEquatable<BattlePassTaskResponse>, IDeepCloneable<BattlePassTaskResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DayEndFieldNumber = 11;

	private long dayEnd_;

	public const int WeekEndFieldNumber = 1;

	private long weekEnd_;

	public const int TasksFieldNumber = 10;

	private static readonly FieldCodec<PbBattlePassTask> _repeated_tasks_codec = FieldCodec.ForMessage<PbBattlePassTask>(82u, PbBattlePassTask.Parser);

	private readonly RepeatedField<PbBattlePassTask> tasks_ = new RepeatedField<PbBattlePassTask>();

	public const int ErrorCodeFieldNumber = 14;

	private ErrorCode errorCode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DayEnd
	{
		get
		{
			return dayEnd_;
		}
		set
		{
			dayEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long WeekEnd
	{
		get
		{
			return weekEnd_;
		}
		set
		{
			weekEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PbBattlePassTask> Tasks => tasks_;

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

	public static BattlePassTaskResponse Create()
	{
		return new BattlePassTaskResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattlePassTaskResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattlePassTaskResponse(BattlePassTaskResponse other)
		: this()
	{
		dayEnd_ = other.dayEnd_;
		weekEnd_ = other.weekEnd_;
		tasks_ = other.tasks_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattlePassTaskResponse Clone()
	{
		return new BattlePassTaskResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattlePassTaskResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattlePassTaskResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DayEnd != other.DayEnd)
		{
			return false;
		}
		if (WeekEnd != other.WeekEnd)
		{
			return false;
		}
		if (!tasks_.Equals(other.tasks_))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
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
		if (DayEnd != 0L)
		{
			num ^= DayEnd.GetHashCode();
		}
		if (WeekEnd != 0L)
		{
			num ^= WeekEnd.GetHashCode();
		}
		num ^= ((object)tasks_).GetHashCode();
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (WeekEnd != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(WeekEnd);
		}
		tasks_.WriteTo(ref output, _repeated_tasks_codec);
		if (DayEnd != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(DayEnd);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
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
		if (DayEnd != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DayEnd);
		}
		if (WeekEnd != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(WeekEnd);
		}
		num += tasks_.CalculateSize(_repeated_tasks_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattlePassTaskResponse other)
	{
		if (other != null)
		{
			if (other.DayEnd != 0L)
			{
				DayEnd = other.DayEnd;
			}
			if (other.WeekEnd != 0L)
			{
				WeekEnd = other.WeekEnd;
			}
			tasks_.Add((IEnumerable<PbBattlePassTask>)other.tasks_);
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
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
			case 8u:
				WeekEnd = input.ReadInt64();
				break;
			case 82u:
				tasks_.AddEntriesFrom(ref input, _repeated_tasks_codec);
				break;
			case 88u:
				DayEnd = input.ReadInt64();
				break;
			case 112u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
