using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.WeaponResonUpResponse)]
public sealed class WeaponResonUpResponse : IMessage<WeaponResonUpResponse>, IMessage, IEquatable<WeaponResonUpResponse>, IDeepCloneable<WeaponResonUpResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 15;

	private ErrorCode errorCode_;

	public const int IncIdFieldNumber = 9;

	private int incId_;

	public const int ReaonLevelFieldNumber = 11;

	private int reaonLevel_;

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
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReaonLevel
	{
		get
		{
			return reaonLevel_;
		}
		set
		{
			reaonLevel_ = value;
		}
	}

	public static WeaponResonUpResponse Create()
	{
		return new WeaponResonUpResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponResonUpResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponResonUpResponse(WeaponResonUpResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		incId_ = other.incId_;
		reaonLevel_ = other.reaonLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WeaponResonUpResponse Clone()
	{
		return new WeaponResonUpResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as WeaponResonUpResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(WeaponResonUpResponse other)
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
		if (IncId != other.IncId)
		{
			return false;
		}
		if (ReaonLevel != other.ReaonLevel)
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (ReaonLevel != 0)
		{
			num ^= ReaonLevel.GetHashCode();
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
		if (IncId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(IncId);
		}
		if (ReaonLevel != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(ReaonLevel);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (ReaonLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReaonLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(WeaponResonUpResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			if (other.ReaonLevel != 0)
			{
				ReaonLevel = other.ReaonLevel;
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
			case 72u:
				IncId = input.ReadInt32();
				break;
			case 88u:
				ReaonLevel = input.ReadInt32();
				break;
			case 120u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
