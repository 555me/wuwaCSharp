using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.Compiler;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Version : IMessage<Version>, IMessage, IEquatable<Version>, IDeepCloneable<Version>, IBufferMessage
{
	private static readonly MessageParser<Version> _parser = new MessageParser<Version>(() => new Version());

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int MajorFieldNumber = 1;

	private static readonly int MajorDefaultValue = 0;

	private int major_;

	public const int MinorFieldNumber = 2;

	private static readonly int MinorDefaultValue = 0;

	private int minor_;

	public const int PatchFieldNumber = 3;

	private static readonly int PatchDefaultValue = 0;

	private int patch_;

	public const int SuffixFieldNumber = 4;

	private static readonly string SuffixDefaultValue = "";

	private string suffix_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Version> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => PluginReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Major
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return major_;
			}
			return MajorDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			major_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMajor => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Minor
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return minor_;
			}
			return MinorDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			minor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMinor => (_hasBits0 & 2) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Patch
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return patch_;
			}
			return PatchDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			patch_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPatch => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Suffix
	{
		get
		{
			return suffix_ ?? SuffixDefaultValue;
		}
		set
		{
			suffix_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSuffix => suffix_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Version()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Version(Version other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		major_ = other.major_;
		minor_ = other.minor_;
		patch_ = other.patch_;
		suffix_ = other.suffix_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Version Clone()
	{
		return new Version(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMajor()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMinor()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPatch()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSuffix()
	{
		suffix_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as Version);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(Version other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Major != other.Major)
		{
			return false;
		}
		if (Minor != other.Minor)
		{
			return false;
		}
		if (Patch != other.Patch)
		{
			return false;
		}
		if (Suffix != other.Suffix)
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
		if (HasMajor)
		{
			num ^= Major.GetHashCode();
		}
		if (HasMinor)
		{
			num ^= Minor.GetHashCode();
		}
		if (HasPatch)
		{
			num ^= Patch.GetHashCode();
		}
		if (HasSuffix)
		{
			num ^= Suffix.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (HasMajor)
		{
			output.WriteRawTag(8);
			output.WriteInt32(Major);
		}
		if (HasMinor)
		{
			output.WriteRawTag(16);
			output.WriteInt32(Minor);
		}
		if (HasPatch)
		{
			output.WriteRawTag(24);
			output.WriteInt32(Patch);
		}
		if (HasSuffix)
		{
			output.WriteRawTag(34);
			output.WriteString(Suffix);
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
		if (HasMajor)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Major);
		}
		if (HasMinor)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Minor);
		}
		if (HasPatch)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Patch);
		}
		if (HasSuffix)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Suffix);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(Version other)
	{
		if (other != null)
		{
			if (other.HasMajor)
			{
				Major = other.Major;
			}
			if (other.HasMinor)
			{
				Minor = other.Minor;
			}
			if (other.HasPatch)
			{
				Patch = other.Patch;
			}
			if (other.HasSuffix)
			{
				Suffix = other.Suffix;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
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
				Major = input.ReadInt32();
				break;
			case 16u:
				Minor = input.ReadInt32();
				break;
			case 24u:
				Patch = input.ReadInt32();
				break;
			case 34u:
				Suffix = input.ReadString();
				break;
			}
		}
	}
}
