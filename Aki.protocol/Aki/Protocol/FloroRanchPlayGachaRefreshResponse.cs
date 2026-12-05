using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FloroRanchPlayGachaRefreshResponse)]
public sealed class FloroRanchPlayGachaRefreshResponse : IMessage<FloroRanchPlayGachaRefreshResponse>, IMessage, IEquatable<FloroRanchPlayGachaRefreshResponse>, IDeepCloneable<FloroRanchPlayGachaRefreshResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 11;

	private ErrorCode errorCode_;

	public const int TaskFieldNumber = 15;

	private FloroRanchGacha task_;

	public const int CurCoinFieldNumber = 9;

	private long curCoin_;

	public const int CurDiamondFieldNumber = 6;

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
	public FloroRanchGacha Task
	{
		get
		{
			return task_;
		}
		set
		{
			task_ = value;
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

	public static FloroRanchPlayGachaRefreshResponse Create()
	{
		return new FloroRanchPlayGachaRefreshResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayGachaRefreshResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayGachaRefreshResponse(FloroRanchPlayGachaRefreshResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		task_ = ((other.task_ != null) ? other.task_.Clone() : null);
		curCoin_ = other.curCoin_;
		curDiamond_ = other.curDiamond_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayGachaRefreshResponse Clone()
	{
		return new FloroRanchPlayGachaRefreshResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlayGachaRefreshResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayGachaRefreshResponse other)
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
		if (!object.Equals(Task, other.Task))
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
		if (task_ != null)
		{
			num ^= Task.GetHashCode();
		}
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
			output.WriteRawTag((byte)48);
			output.WriteInt64(CurDiamond);
		}
		if (CurCoin != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(CurCoin);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)ErrorCode);
		}
		if (task_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)Task);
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
		if (task_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Task);
		}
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
	public void MergeFrom(FloroRanchPlayGachaRefreshResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.task_ != null)
		{
			if (task_ == null)
			{
				Task = new FloroRanchGacha();
			}
			Task.MergeFrom(other.Task);
		}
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
			case 48u:
				CurDiamond = input.ReadInt64();
				break;
			case 72u:
				CurCoin = input.ReadInt64();
				break;
			case 88u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 122u:
				if (task_ == null)
				{
					Task = new FloroRanchGacha();
				}
				input.ReadMessage((IMessage)(object)Task);
				break;
			}
		}
	}
}
