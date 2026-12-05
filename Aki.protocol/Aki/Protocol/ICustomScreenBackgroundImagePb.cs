using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ICustomScreenBackgroundImagePb : IMessage<ICustomScreenBackgroundImagePb>, IMessage, IEquatable<ICustomScreenBackgroundImagePb>, IDeepCloneable<ICustomScreenBackgroundImagePb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BackgroundImagePathFieldNumber = 1;

	private string backgroundImagePath_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string BackgroundImagePath
	{
		get
		{
			return backgroundImagePath_;
		}
		set
		{
			backgroundImagePath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static ICustomScreenBackgroundImagePb Create()
	{
		return new ICustomScreenBackgroundImagePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenBackgroundImagePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenBackgroundImagePb(ICustomScreenBackgroundImagePb other)
		: this()
	{
		backgroundImagePath_ = other.backgroundImagePath_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenBackgroundImagePb Clone()
	{
		return new ICustomScreenBackgroundImagePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ICustomScreenBackgroundImagePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ICustomScreenBackgroundImagePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BackgroundImagePath != other.BackgroundImagePath)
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
		if (BackgroundImagePath.Length != 0)
		{
			num ^= BackgroundImagePath.GetHashCode();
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
		if (BackgroundImagePath.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(BackgroundImagePath);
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
		if (BackgroundImagePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BackgroundImagePath);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ICustomScreenBackgroundImagePb other)
	{
		if (other != null)
		{
			if (other.BackgroundImagePath.Length != 0)
			{
				BackgroundImagePath = other.BackgroundImagePath;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				BackgroundImagePath = input.ReadString();
			}
		}
	}
}
