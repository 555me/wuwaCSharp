using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PublicResourceVersionInfo : IMessage<PublicResourceVersionInfo>, IMessage, IEquatable<PublicResourceVersionInfo>, IDeepCloneable<PublicResourceVersionInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PublicJsonVersionFieldNumber = 1;

	private int publicJsonVersion_;

	public const int PublicMiscVersionFieldNumber = 2;

	private int publicMiscVersion_;

	public const int PublicUniverseEditorVersionFieldNumber = 3;

	private int publicUniverseEditorVersion_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PublicJsonVersion
	{
		get
		{
			return publicJsonVersion_;
		}
		set
		{
			publicJsonVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PublicMiscVersion
	{
		get
		{
			return publicMiscVersion_;
		}
		set
		{
			publicMiscVersion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PublicUniverseEditorVersion
	{
		get
		{
			return publicUniverseEditorVersion_;
		}
		set
		{
			publicUniverseEditorVersion_ = value;
		}
	}

	public static PublicResourceVersionInfo Create()
	{
		return new PublicResourceVersionInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicResourceVersionInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicResourceVersionInfo(PublicResourceVersionInfo other)
		: this()
	{
		publicJsonVersion_ = other.publicJsonVersion_;
		publicMiscVersion_ = other.publicMiscVersion_;
		publicUniverseEditorVersion_ = other.publicUniverseEditorVersion_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicResourceVersionInfo Clone()
	{
		return new PublicResourceVersionInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PublicResourceVersionInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PublicResourceVersionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PublicJsonVersion != other.PublicJsonVersion)
		{
			return false;
		}
		if (PublicMiscVersion != other.PublicMiscVersion)
		{
			return false;
		}
		if (PublicUniverseEditorVersion != other.PublicUniverseEditorVersion)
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
		if (PublicJsonVersion != 0)
		{
			num ^= PublicJsonVersion.GetHashCode();
		}
		if (PublicMiscVersion != 0)
		{
			num ^= PublicMiscVersion.GetHashCode();
		}
		if (PublicUniverseEditorVersion != 0)
		{
			num ^= PublicUniverseEditorVersion.GetHashCode();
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
		if (PublicJsonVersion != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PublicJsonVersion);
		}
		if (PublicMiscVersion != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PublicMiscVersion);
		}
		if (PublicUniverseEditorVersion != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PublicUniverseEditorVersion);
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
		if (PublicJsonVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PublicJsonVersion);
		}
		if (PublicMiscVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PublicMiscVersion);
		}
		if (PublicUniverseEditorVersion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PublicUniverseEditorVersion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PublicResourceVersionInfo other)
	{
		if (other != null)
		{
			if (other.PublicJsonVersion != 0)
			{
				PublicJsonVersion = other.PublicJsonVersion;
			}
			if (other.PublicMiscVersion != 0)
			{
				PublicMiscVersion = other.PublicMiscVersion;
			}
			if (other.PublicUniverseEditorVersion != 0)
			{
				PublicUniverseEditorVersion = other.PublicUniverseEditorVersion;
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
				PublicJsonVersion = input.ReadInt32();
				break;
			case 16u:
				PublicMiscVersion = input.ReadInt32();
				break;
			case 24u:
				PublicUniverseEditorVersion = input.ReadInt32();
				break;
			}
		}
	}
}
