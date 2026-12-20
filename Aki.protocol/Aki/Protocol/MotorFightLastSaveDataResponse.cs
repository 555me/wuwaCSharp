using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightLastSaveDataResponse)]
public sealed class MotorFightLastSaveDataResponse : IMessage<MotorFightLastSaveDataResponse>, IMessage, IEquatable<MotorFightLastSaveDataResponse>, IDeepCloneable<MotorFightLastSaveDataResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrCodeFieldNumber = 12;

	private ErrorCode errCode_;

	public const int ExistsFieldNumber = 11;

	private bool exists_;

	public const int LastSaveDataFieldNumber = 10;

	private MotorFightLastSaveData lastSaveData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrCode
	{
		get
		{
			return errCode_;
		}
		set
		{
			errCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Exists
	{
		get
		{
			return exists_;
		}
		set
		{
			exists_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightLastSaveData LastSaveData
	{
		get
		{
			return lastSaveData_;
		}
		set
		{
			lastSaveData_ = value;
		}
	}

	public static MotorFightLastSaveDataResponse Create()
	{
		return new MotorFightLastSaveDataResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightLastSaveDataResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightLastSaveDataResponse(MotorFightLastSaveDataResponse other)
		: this()
	{
		errCode_ = other.errCode_;
		exists_ = other.exists_;
		lastSaveData_ = ((other.lastSaveData_ != null) ? other.lastSaveData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightLastSaveDataResponse Clone()
	{
		return new MotorFightLastSaveDataResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightLastSaveDataResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightLastSaveDataResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrCode != other.ErrCode)
		{
			return false;
		}
		if (Exists != other.Exists)
		{
			return false;
		}
		if (!object.Equals(LastSaveData, other.LastSaveData))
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
		if (ErrCode != ErrorCode.Success)
		{
			num ^= ErrCode.GetHashCode();
		}
		if (Exists)
		{
			num ^= Exists.GetHashCode();
		}
		if (lastSaveData_ != null)
		{
			num ^= LastSaveData.GetHashCode();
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
		if (lastSaveData_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)LastSaveData);
		}
		if (Exists)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(Exists);
		}
		if (ErrCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)ErrCode);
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
		if (ErrCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrCode);
		}
		if (Exists)
		{
			num += 2;
		}
		if (lastSaveData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LastSaveData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightLastSaveDataResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrCode != ErrorCode.Success)
		{
			ErrCode = other.ErrCode;
		}
		if (other.Exists)
		{
			Exists = other.Exists;
		}
		if (other.lastSaveData_ != null)
		{
			if (lastSaveData_ == null)
			{
				LastSaveData = new MotorFightLastSaveData();
			}
			LastSaveData.MergeFrom(other.LastSaveData);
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
			case 82u:
				if (lastSaveData_ == null)
				{
					LastSaveData = new MotorFightLastSaveData();
				}
				input.ReadMessage((IMessage)(object)LastSaveData);
				break;
			case 88u:
				Exists = input.ReadBool();
				break;
			case 96u:
				ErrCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
