using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ShieldInfoPb : IMessage<ShieldInfoPb>, IMessage, IEquatable<ShieldInfoPb>, IDeepCloneable<ShieldInfoPb>, IBufferMessage
{
	private static readonly MessageParser<ShieldInfoPb> _parser = new MessageParser<ShieldInfoPb>((Func<ShieldInfoPb>)(() => new ShieldInfoPb()));

	private UnknownFieldSet _unknownFields;

	public const int HandleFieldNumber = 1;

	private int handle_;

	public const int ConfigIdFieldNumber = 2;

	private int configId_;

	public const int ShieldValueFieldNumber = 3;

	private int shieldValue_;

	public const int PriorityFieldNumber = 4;

	private int priority_;

	public const int BuffHandleFieldNumber = 5;

	private int buffHandle_;

	public const int IsValidFieldNumber = 6;

	private bool isValid_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ShieldInfoPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Handle
	{
		get
		{
			return handle_;
		}
		set
		{
			handle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShieldValue
	{
		get
		{
			return shieldValue_;
		}
		set
		{
			shieldValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Priority
	{
		get
		{
			return priority_;
		}
		set
		{
			priority_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffHandle
	{
		get
		{
			return buffHandle_;
		}
		set
		{
			buffHandle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsValid
	{
		get
		{
			return isValid_;
		}
		set
		{
			isValid_ = value;
		}
	}

	public static ShieldInfoPb Create()
	{
		return new ShieldInfoPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShieldInfoPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShieldInfoPb(ShieldInfoPb other)
		: this()
	{
		handle_ = other.handle_;
		configId_ = other.configId_;
		shieldValue_ = other.shieldValue_;
		priority_ = other.priority_;
		buffHandle_ = other.buffHandle_;
		isValid_ = other.isValid_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShieldInfoPb Clone()
	{
		return new ShieldInfoPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShieldInfoPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShieldInfoPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Handle != other.Handle)
		{
			return false;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (ShieldValue != other.ShieldValue)
		{
			return false;
		}
		if (Priority != other.Priority)
		{
			return false;
		}
		if (BuffHandle != other.BuffHandle)
		{
			return false;
		}
		if (IsValid != other.IsValid)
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
		if (Handle != 0)
		{
			num ^= Handle.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (ShieldValue != 0)
		{
			num ^= ShieldValue.GetHashCode();
		}
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
		}
		if (BuffHandle != 0)
		{
			num ^= BuffHandle.GetHashCode();
		}
		if (IsValid)
		{
			num ^= IsValid.GetHashCode();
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
		if (Handle != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Handle);
		}
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ConfigId);
		}
		if (ShieldValue != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ShieldValue);
		}
		if (Priority != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Priority);
		}
		if (BuffHandle != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(BuffHandle);
		}
		if (IsValid)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsValid);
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
		if (Handle != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Handle);
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (ShieldValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShieldValue);
		}
		if (Priority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		if (BuffHandle != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffHandle);
		}
		if (IsValid)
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
	public void MergeFrom(ShieldInfoPb other)
	{
		if (other != null)
		{
			if (other.Handle != 0)
			{
				Handle = other.Handle;
			}
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.ShieldValue != 0)
			{
				ShieldValue = other.ShieldValue;
			}
			if (other.Priority != 0)
			{
				Priority = other.Priority;
			}
			if (other.BuffHandle != 0)
			{
				BuffHandle = other.BuffHandle;
			}
			if (other.IsValid)
			{
				IsValid = other.IsValid;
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
				Handle = input.ReadInt32();
				break;
			case 16u:
				ConfigId = input.ReadInt32();
				break;
			case 24u:
				ShieldValue = input.ReadInt32();
				break;
			case 32u:
				Priority = input.ReadInt32();
				break;
			case 40u:
				BuffHandle = input.ReadInt32();
				break;
			case 48u:
				IsValid = input.ReadBool();
				break;
			}
		}
	}
}
