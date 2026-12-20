using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GameplayTagRequest)]
public sealed class GameplayTagRequest : IMessage<GameplayTagRequest>, IMessage, IEquatable<GameplayTagRequest>, IDeepCloneable<GameplayTagRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TagIdFieldNumber = 14;

	private int tagId_;

	public const int TagCountFieldNumber = 13;

	private int tagCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TagId
	{
		get
		{
			return tagId_;
		}
		set
		{
			tagId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TagCount
	{
		get
		{
			return tagCount_;
		}
		set
		{
			tagCount_ = value;
		}
	}

	public static GameplayTagRequest Create()
	{
		return new GameplayTagRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayTagRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayTagRequest(GameplayTagRequest other)
		: this()
	{
		tagId_ = other.tagId_;
		tagCount_ = other.tagCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayTagRequest Clone()
	{
		return new GameplayTagRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GameplayTagRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GameplayTagRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TagId != other.TagId)
		{
			return false;
		}
		if (TagCount != other.TagCount)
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
		if (TagId != 0)
		{
			num ^= TagId.GetHashCode();
		}
		if (TagCount != 0)
		{
			num ^= TagCount.GetHashCode();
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
		if (TagCount != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TagCount);
		}
		if (TagId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(TagId);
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
		if (TagId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TagId);
		}
		if (TagCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TagCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GameplayTagRequest other)
	{
		if (other != null)
		{
			if (other.TagId != 0)
			{
				TagId = other.TagId;
			}
			if (other.TagCount != 0)
			{
				TagCount = other.TagCount;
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
			case 104u:
				TagCount = input.ReadInt32();
				break;
			case 112u:
				TagId = input.ReadInt32();
				break;
			}
		}
	}
}
