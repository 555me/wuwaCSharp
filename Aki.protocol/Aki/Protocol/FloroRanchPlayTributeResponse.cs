using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FloroRanchPlayTributeResponse)]
public sealed class FloroRanchPlayTributeResponse : IMessage<FloroRanchPlayTributeResponse>, IMessage, IEquatable<FloroRanchPlayTributeResponse>, IDeepCloneable<FloroRanchPlayTributeResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 8;

	private ErrorCode errorCode_;

	public const int SettleFieldNumber = 1;

	private bool settle_;

	public const int CurCoinFieldNumber = 7;

	private long curCoin_;

	public const int CurDiamondFieldNumber = 15;

	private long curDiamond_;

	public const int RemainDayFieldNumber = 10;

	private int remainDay_;

	public const int CurStageFieldNumber = 14;

	private int curStage_;

	public const int TaskFieldNumber = 4;

	private static readonly FieldCodec<FloroRanchPlayTask> _repeated_task_codec = FieldCodec.ForMessage<FloroRanchPlayTask>(34u, FloroRanchPlayTask.Parser);

	private readonly RepeatedField<FloroRanchPlayTask> task_ = new RepeatedField<FloroRanchPlayTask>();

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
	public bool Settle
	{
		get
		{
			return settle_;
		}
		set
		{
			settle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurCoin
	{
		get
		{
			return curCoin_;
		}
		set
		{
			curCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CurDiamond
	{
		get
		{
			return curDiamond_;
		}
		set
		{
			curDiamond_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RemainDay
	{
		get
		{
			return remainDay_;
		}
		set
		{
			remainDay_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurStage
	{
		get
		{
			return curStage_;
		}
		set
		{
			curStage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchPlayTask> Task => task_;

	public static FloroRanchPlayTributeResponse Create()
	{
		return new FloroRanchPlayTributeResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayTributeResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayTributeResponse(FloroRanchPlayTributeResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		settle_ = other.settle_;
		curCoin_ = other.curCoin_;
		curDiamond_ = other.curDiamond_;
		remainDay_ = other.remainDay_;
		curStage_ = other.curStage_;
		task_ = other.task_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayTributeResponse Clone()
	{
		return new FloroRanchPlayTributeResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlayTributeResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayTributeResponse other)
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
		if (Settle != other.Settle)
		{
			return false;
		}
		if (CurCoin != other.CurCoin)
		{
			return false;
		}
		if (CurDiamond != other.CurDiamond)
		{
			return false;
		}
		if (RemainDay != other.RemainDay)
		{
			return false;
		}
		if (CurStage != other.CurStage)
		{
			return false;
		}
		if (!task_.Equals(other.task_))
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
		if (Settle)
		{
			num ^= Settle.GetHashCode();
		}
		if (CurCoin != 0L)
		{
			num ^= CurCoin.GetHashCode();
		}
		if (CurDiamond != 0L)
		{
			num ^= CurDiamond.GetHashCode();
		}
		if (RemainDay != 0)
		{
			num ^= RemainDay.GetHashCode();
		}
		if (CurStage != 0)
		{
			num ^= CurStage.GetHashCode();
		}
		num ^= ((object)task_).GetHashCode();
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
		if (Settle)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(Settle);
		}
		task_.WriteTo(ref output, _repeated_task_codec);
		if (CurCoin != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(CurCoin);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)ErrorCode);
		}
		if (RemainDay != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(RemainDay);
		}
		if (CurStage != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(CurStage);
		}
		if (CurDiamond != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(CurDiamond);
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
		if (Settle)
		{
			num += 2;
		}
		if (CurCoin != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurCoin);
		}
		if (CurDiamond != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurDiamond);
		}
		if (RemainDay != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemainDay);
		}
		if (CurStage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurStage);
		}
		num += task_.CalculateSize(_repeated_task_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlayTributeResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.Settle)
			{
				Settle = other.Settle;
			}
			if (other.CurCoin != 0L)
			{
				CurCoin = other.CurCoin;
			}
			if (other.CurDiamond != 0L)
			{
				CurDiamond = other.CurDiamond;
			}
			if (other.RemainDay != 0)
			{
				RemainDay = other.RemainDay;
			}
			if (other.CurStage != 0)
			{
				CurStage = other.CurStage;
			}
			task_.Add((IEnumerable<FloroRanchPlayTask>)other.task_);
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
				Settle = input.ReadBool();
				break;
			case 34u:
				task_.AddEntriesFrom(ref input, _repeated_task_codec);
				break;
			case 56u:
				CurCoin = input.ReadInt64();
				break;
			case 64u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 80u:
				RemainDay = input.ReadInt32();
				break;
			case 112u:
				CurStage = input.ReadInt32();
				break;
			case 120u:
				CurDiamond = input.ReadInt64();
				break;
			}
		}
	}
}
