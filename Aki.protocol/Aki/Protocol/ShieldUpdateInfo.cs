using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ShieldUpdateInfo : IMessage<ShieldUpdateInfo>, IMessage, IEquatable<ShieldUpdateInfo>, IDeepCloneable<ShieldUpdateInfo>, IBufferMessage
{
	private static readonly MessageParser<ShieldUpdateInfo> _parser = new MessageParser<ShieldUpdateInfo>((Func<ShieldUpdateInfo>)(() => new ShieldUpdateInfo()));

	private UnknownFieldSet _unknownFields;

	public const int HandleFieldNumber = 1;

	private int handle_;

	public const int ConfigIdFieldNumber = 2;

	private int configId_;

	public const int ShieldValueFieldNumber = 3;

	private int shieldValue_;

	public const int UpdateTypeFieldNumber = 4;

	private EShieldUpdateType updateType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ShieldUpdateInfo> Parser => _parser;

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
	public EShieldUpdateType UpdateType
	{
		get
		{
			return updateType_;
		}
		set
		{
			updateType_ = value;
		}
	}

	public static ShieldUpdateInfo Create()
	{
		return new ShieldUpdateInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShieldUpdateInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShieldUpdateInfo(ShieldUpdateInfo other)
		: this()
	{
		handle_ = other.handle_;
		configId_ = other.configId_;
		shieldValue_ = other.shieldValue_;
		updateType_ = other.updateType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShieldUpdateInfo Clone()
	{
		return new ShieldUpdateInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShieldUpdateInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShieldUpdateInfo other)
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
		if (UpdateType != other.UpdateType)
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
		if (UpdateType != EShieldUpdateType.Add)
		{
			num ^= UpdateType.GetHashCode();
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
		if (UpdateType != EShieldUpdateType.Add)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)UpdateType);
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
		if (UpdateType != EShieldUpdateType.Add)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UpdateType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShieldUpdateInfo other)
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
			if (other.UpdateType != EShieldUpdateType.Add)
			{
				UpdateType = other.UpdateType;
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
				UpdateType = (EShieldUpdateType)input.ReadEnum();
				break;
			}
		}
	}
}
