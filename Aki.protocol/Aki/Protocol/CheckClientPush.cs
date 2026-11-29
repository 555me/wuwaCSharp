using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CheckClientPush)]
public sealed class CheckClientPush : IMessage<CheckClientPush>, IMessage, IEquatable<CheckClientPush>, IDeepCloneable<CheckClientPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int AppVersionFieldNumber = 1;

	private string appVersion_ = "";

	public const int LauncherVersionFieldNumber = 2;

	private string launcherVersion_ = "";

	public const int ResourceVersionFieldNumber = 3;

	private string resourceVersion_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AppVersion
	{
		get
		{
			return appVersion_;
		}
		set
		{
			appVersion_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LauncherVersion
	{
		get
		{
			return launcherVersion_;
		}
		set
		{
			launcherVersion_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ResourceVersion
	{
		get
		{
			return resourceVersion_;
		}
		set
		{
			resourceVersion_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static CheckClientPush Create()
	{
		return new CheckClientPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CheckClientPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CheckClientPush(CheckClientPush other)
		: this()
	{
		appVersion_ = other.appVersion_;
		launcherVersion_ = other.launcherVersion_;
		resourceVersion_ = other.resourceVersion_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CheckClientPush Clone()
	{
		return new CheckClientPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CheckClientPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CheckClientPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AppVersion != other.AppVersion)
		{
			return false;
		}
		if (LauncherVersion != other.LauncherVersion)
		{
			return false;
		}
		if (ResourceVersion != other.ResourceVersion)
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
		if (AppVersion.Length != 0)
		{
			num ^= AppVersion.GetHashCode();
		}
		if (LauncherVersion.Length != 0)
		{
			num ^= LauncherVersion.GetHashCode();
		}
		if (ResourceVersion.Length != 0)
		{
			num ^= ResourceVersion.GetHashCode();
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
		if (AppVersion.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(AppVersion);
		}
		if (LauncherVersion.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(LauncherVersion);
		}
		if (ResourceVersion.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(ResourceVersion);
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
		if (AppVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AppVersion);
		}
		if (LauncherVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LauncherVersion);
		}
		if (ResourceVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResourceVersion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CheckClientPush other)
	{
		if (other != null)
		{
			if (other.AppVersion.Length != 0)
			{
				AppVersion = other.AppVersion;
			}
			if (other.LauncherVersion.Length != 0)
			{
				LauncherVersion = other.LauncherVersion;
			}
			if (other.ResourceVersion.Length != 0)
			{
				ResourceVersion = other.ResourceVersion;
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
			case 10u:
				AppVersion = input.ReadString();
				break;
			case 18u:
				LauncherVersion = input.ReadString();
				break;
			case 26u:
				ResourceVersion = input.ReadString();
				break;
			}
		}
	}
}
