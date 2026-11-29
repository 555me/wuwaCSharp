using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomSettingInfo : IMessage<PhantomSettingInfo>, IMessage, IEquatable<PhantomSettingInfo>, IDeepCloneable<PhantomSettingInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomSettingInfo> _parser = new MessageParser<PhantomSettingInfo>((Func<PhantomSettingInfo>)(() => new PhantomSettingInfo()));

	private UnknownFieldSet _unknownFields;

	public const int SettingFieldNumber = 1;

	private OnePhantomSetting setting_;

	public const int SettingTypeFieldNumber = 2;

	private PhantomSettingType settingType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomSettingInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnePhantomSetting Setting
	{
		get
		{
			return setting_;
		}
		set
		{
			setting_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomSettingType SettingType
	{
		get
		{
			return settingType_;
		}
		set
		{
			settingType_ = value;
		}
	}

	public static PhantomSettingInfo Create()
	{
		return new PhantomSettingInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomSettingInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomSettingInfo(PhantomSettingInfo other)
		: this()
	{
		setting_ = ((other.setting_ != null) ? other.setting_.Clone() : null);
		settingType_ = other.settingType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomSettingInfo Clone()
	{
		return new PhantomSettingInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomSettingInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomSettingInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Setting, other.Setting))
		{
			return false;
		}
		if (SettingType != other.SettingType)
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
		if (setting_ != null)
		{
			num ^= Setting.GetHashCode();
		}
		if (SettingType != PhantomSettingType.AutoLock)
		{
			num ^= SettingType.GetHashCode();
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
		if (setting_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Setting);
		}
		if (SettingType != PhantomSettingType.AutoLock)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)SettingType);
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
		if (setting_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Setting);
		}
		if (SettingType != PhantomSettingType.AutoLock)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SettingType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomSettingInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.setting_ != null)
		{
			if (setting_ == null)
			{
				Setting = new OnePhantomSetting();
			}
			Setting.MergeFrom(other.Setting);
		}
		if (other.SettingType != PhantomSettingType.AutoLock)
		{
			SettingType = other.SettingType;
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
			case 10u:
				if (setting_ == null)
				{
					Setting = new OnePhantomSetting();
				}
				input.ReadMessage((IMessage)(object)Setting);
				break;
			case 16u:
				SettingType = (PhantomSettingType)input.ReadEnum();
				break;
			}
		}
	}
}
