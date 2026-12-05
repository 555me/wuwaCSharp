using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FlySkinInfo : IMessage<FlySkinInfo>, IMessage, IEquatable<FlySkinInfo>, IDeepCloneable<FlySkinInfo>, IBufferMessage
{
	private static readonly MessageParser<FlySkinInfo> _parser = new MessageParser<FlySkinInfo>((Func<FlySkinInfo>)(() => new FlySkinInfo()));

	private UnknownFieldSet _unknownFields;

	public const int SkinIdFieldNumber = 1;

	private int skinId_;

	public const int SkinTypeFieldNumber = 2;

	private int skinType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FlySkinInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkinId
	{
		get
		{
			return skinId_;
		}
		set
		{
			skinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkinType
	{
		get
		{
			return skinType_;
		}
		set
		{
			skinType_ = value;
		}
	}

	public static FlySkinInfo Create()
	{
		return new FlySkinInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlySkinInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlySkinInfo(FlySkinInfo other)
		: this()
	{
		skinId_ = other.skinId_;
		skinType_ = other.skinType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlySkinInfo Clone()
	{
		return new FlySkinInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlySkinInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlySkinInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SkinId != other.SkinId)
		{
			return false;
		}
		if (SkinType != other.SkinType)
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
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (SkinType != 0)
		{
			num ^= SkinType.GetHashCode();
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
		if (SkinId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SkinId);
		}
		if (SkinType != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SkinType);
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
		if (SkinId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (SkinType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlySkinInfo other)
	{
		if (other != null)
		{
			if (other.SkinId != 0)
			{
				SkinId = other.SkinId;
			}
			if (other.SkinType != 0)
			{
				SkinType = other.SkinType;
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
				SkinId = input.ReadInt32();
				break;
			case 16u:
				SkinType = input.ReadInt32();
				break;
			}
		}
	}
}
