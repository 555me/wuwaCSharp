using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ModifyNameResponse)]
public sealed class ModifyNameResponse : IMessage<ModifyNameResponse>, IMessage, IEquatable<ModifyNameResponse>, IDeepCloneable<ModifyNameResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NameFieldNumber = 2;

	private string name_ = "";

	public const int ErrorCodeFieldNumber = 15;

	private ErrorCode errorCode_;

	public const int LastModifyNameTimeFieldNumber = 11;

	private long lastModifyNameTime_;

	public const int ModifyNameFieldNumber = 12;

	private string modifyName_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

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
	public long LastModifyNameTime
	{
		get
		{
			return lastModifyNameTime_;
		}
		set
		{
			lastModifyNameTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ModifyName
	{
		get
		{
			return modifyName_;
		}
		set
		{
			modifyName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static ModifyNameResponse Create()
	{
		return new ModifyNameResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyNameResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyNameResponse(ModifyNameResponse other)
		: this()
	{
		name_ = other.name_;
		errorCode_ = other.errorCode_;
		lastModifyNameTime_ = other.lastModifyNameTime_;
		modifyName_ = other.modifyName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModifyNameResponse Clone()
	{
		return new ModifyNameResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ModifyNameResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ModifyNameResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (LastModifyNameTime != other.LastModifyNameTime)
		{
			return false;
		}
		if (ModifyName != other.ModifyName)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (LastModifyNameTime != 0L)
		{
			num ^= LastModifyNameTime.GetHashCode();
		}
		if (ModifyName.Length != 0)
		{
			num ^= ModifyName.GetHashCode();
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
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(Name);
		}
		if (LastModifyNameTime != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(LastModifyNameTime);
		}
		if (ModifyName.Length != 0)
		{
			output.WriteRawTag((byte)98);
			output.WriteString(ModifyName);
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
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (LastModifyNameTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastModifyNameTime);
		}
		if (ModifyName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ModifyName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ModifyNameResponse other)
	{
		if (other != null)
		{
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.LastModifyNameTime != 0L)
			{
				LastModifyNameTime = other.LastModifyNameTime;
			}
			if (other.ModifyName.Length != 0)
			{
				ModifyName = other.ModifyName;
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
			case 18u:
				Name = input.ReadString();
				break;
			case 88u:
				LastModifyNameTime = input.ReadInt64();
				break;
			case 98u:
				ModifyName = input.ReadString();
				break;
			case 120u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
