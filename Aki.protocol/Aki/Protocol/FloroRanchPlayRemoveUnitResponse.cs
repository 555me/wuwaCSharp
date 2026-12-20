using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FloroRanchPlayRemoveUnitResponse)]
public sealed class FloroRanchPlayRemoveUnitResponse : IMessage<FloroRanchPlayRemoveUnitResponse>, IMessage, IEquatable<FloroRanchPlayRemoveUnitResponse>, IDeepCloneable<FloroRanchPlayRemoveUnitResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 14;

	private ErrorCode errorCode_;

	public const int TaskFieldNumber = 15;

	private static readonly FieldCodec<FloroRanchPlayTask> _repeated_task_codec = FieldCodec.ForMessage<FloroRanchPlayTask>(122u, FloroRanchPlayTask.Parser);

	private readonly RepeatedField<FloroRanchPlayTask> task_ = new RepeatedField<FloroRanchPlayTask>();

	public const int CurCoinFieldNumber = 6;

	private long curCoin_;

	public const int CurDiamondFieldNumber = 5;

	private long curDiamond_;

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
	public RepeatedField<FloroRanchPlayTask> Task => task_;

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

	public static FloroRanchPlayRemoveUnitResponse Create()
	{
		return new FloroRanchPlayRemoveUnitResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayRemoveUnitResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayRemoveUnitResponse(FloroRanchPlayRemoveUnitResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		task_ = other.task_.Clone();
		curCoin_ = other.curCoin_;
		curDiamond_ = other.curDiamond_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayRemoveUnitResponse Clone()
	{
		return new FloroRanchPlayRemoveUnitResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlayRemoveUnitResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayRemoveUnitResponse other)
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
		if (!task_.Equals(other.task_))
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
		num ^= ((object)task_).GetHashCode();
		if (CurCoin != 0L)
		{
			num ^= CurCoin.GetHashCode();
		}
		if (CurDiamond != 0L)
		{
			num ^= CurDiamond.GetHashCode();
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
		if (CurDiamond != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(CurDiamond);
		}
		if (CurCoin != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(CurCoin);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)ErrorCode);
		}
		task_.WriteTo(ref output, _repeated_task_codec);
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
		num += task_.CalculateSize(_repeated_task_codec);
		if (CurCoin != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurCoin);
		}
		if (CurDiamond != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CurDiamond);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlayRemoveUnitResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			task_.Add((IEnumerable<FloroRanchPlayTask>)other.task_);
			if (other.CurCoin != 0L)
			{
				CurCoin = other.CurCoin;
			}
			if (other.CurDiamond != 0L)
			{
				CurDiamond = other.CurDiamond;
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
			case 40u:
				CurDiamond = input.ReadInt64();
				break;
			case 48u:
				CurCoin = input.ReadInt64();
				break;
			case 112u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 122u:
				task_.AddEntriesFrom(ref input, _repeated_task_codec);
				break;
			}
		}
	}
}
