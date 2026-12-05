using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DevLoginCheckData : IMessage<DevLoginCheckData>, IMessage, IEquatable<DevLoginCheckData>, IDeepCloneable<DevLoginCheckData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ProtoVersionFieldNumber = 1;

	private int protoVersion_;

	public const int ProtoMd5FieldNumber = 2;

	private string protoMd5_ = "";

	public const int ConfigVersionFieldNumber = 3;

	private int configVersion_;

	public const int ConfigMd5FieldNumber = 4;

	private string configMd5_ = "";

	public const int BranchNameFieldNumber = 5;

	private string branchName_ = "";

	public const int ProtoSeedMd5FieldNumber = 6;

	private string protoSeedMd5_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ProtoVersion
	{
		get
		{
			return protoVersion_;
		}
		set
		{
			protoVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ProtoMd5
	{
		get
		{
			return protoMd5_;
		}
		set
		{
			protoMd5_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigVersion
	{
		get
		{
			return configVersion_;
		}
		set
		{
			configVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ConfigMd5
	{
		get
		{
			return configMd5_;
		}
		set
		{
			configMd5_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string BranchName
	{
		get
		{
			return branchName_;
		}
		set
		{
			branchName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ProtoSeedMd5
	{
		get
		{
			return protoSeedMd5_;
		}
		set
		{
			protoSeedMd5_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static DevLoginCheckData Create()
	{
		return new DevLoginCheckData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DevLoginCheckData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DevLoginCheckData(DevLoginCheckData other)
		: this()
	{
		protoVersion_ = other.protoVersion_;
		protoMd5_ = other.protoMd5_;
		configVersion_ = other.configVersion_;
		configMd5_ = other.configMd5_;
		branchName_ = other.branchName_;
		protoSeedMd5_ = other.protoSeedMd5_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DevLoginCheckData Clone()
	{
		return new DevLoginCheckData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DevLoginCheckData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DevLoginCheckData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ProtoVersion != other.ProtoVersion)
		{
			return false;
		}
		if (ProtoMd5 != other.ProtoMd5)
		{
			return false;
		}
		if (ConfigVersion != other.ConfigVersion)
		{
			return false;
		}
		if (ConfigMd5 != other.ConfigMd5)
		{
			return false;
		}
		if (BranchName != other.BranchName)
		{
			return false;
		}
		if (ProtoSeedMd5 != other.ProtoSeedMd5)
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
		if (ProtoVersion != 0)
		{
			num ^= ProtoVersion.GetHashCode();
		}
		if (ProtoMd5.Length != 0)
		{
			num ^= ProtoMd5.GetHashCode();
		}
		if (ConfigVersion != 0)
		{
			num ^= ConfigVersion.GetHashCode();
		}
		if (ConfigMd5.Length != 0)
		{
			num ^= ConfigMd5.GetHashCode();
		}
		if (BranchName.Length != 0)
		{
			num ^= BranchName.GetHashCode();
		}
		if (ProtoSeedMd5.Length != 0)
		{
			num ^= ProtoSeedMd5.GetHashCode();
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
		if (ProtoVersion != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ProtoVersion);
		}
		if (ProtoMd5.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(ProtoMd5);
		}
		if (ConfigVersion != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ConfigVersion);
		}
		if (ConfigMd5.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(ConfigMd5);
		}
		if (BranchName.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(BranchName);
		}
		if (ProtoSeedMd5.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(ProtoSeedMd5);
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
		if (ProtoVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ProtoVersion);
		}
		if (ProtoMd5.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ProtoMd5);
		}
		if (ConfigVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigVersion);
		}
		if (ConfigMd5.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ConfigMd5);
		}
		if (BranchName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BranchName);
		}
		if (ProtoSeedMd5.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ProtoSeedMd5);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DevLoginCheckData other)
	{
		if (other != null)
		{
			if (other.ProtoVersion != 0)
			{
				ProtoVersion = other.ProtoVersion;
			}
			if (other.ProtoMd5.Length != 0)
			{
				ProtoMd5 = other.ProtoMd5;
			}
			if (other.ConfigVersion != 0)
			{
				ConfigVersion = other.ConfigVersion;
			}
			if (other.ConfigMd5.Length != 0)
			{
				ConfigMd5 = other.ConfigMd5;
			}
			if (other.BranchName.Length != 0)
			{
				BranchName = other.BranchName;
			}
			if (other.ProtoSeedMd5.Length != 0)
			{
				ProtoSeedMd5 = other.ProtoSeedMd5;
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
				ProtoVersion = input.ReadInt32();
				break;
			case 18u:
				ProtoMd5 = input.ReadString();
				break;
			case 24u:
				ConfigVersion = input.ReadInt32();
				break;
			case 34u:
				ConfigMd5 = input.ReadString();
				break;
			case 42u:
				BranchName = input.ReadString();
				break;
			case 50u:
				ProtoSeedMd5 = input.ReadString();
				break;
			}
		}
	}
}
