using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.GameplayTagPush)]
public sealed class GameplayTagPush : IMessage<GameplayTagPush>, IMessage, IEquatable<GameplayTagPush>, IDeepCloneable<GameplayTagPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TagIdFieldNumber = 11;

	private int tagId_;

	public const int TagCountFieldNumber = 3;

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

	public static GameplayTagPush Create()
	{
		return new GameplayTagPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayTagPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayTagPush(GameplayTagPush other)
		: this()
	{
		tagId_ = other.tagId_;
		tagCount_ = other.tagCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GameplayTagPush Clone()
	{
		return new GameplayTagPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GameplayTagPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GameplayTagPush other)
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
			output.WriteRawTag((byte)24);
			output.WriteInt32(TagCount);
		}
		if (TagId != 0)
		{
			output.WriteRawTag((byte)88);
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
	public void MergeFrom(GameplayTagPush other)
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
			case 24u:
				TagCount = input.ReadInt32();
				break;
			case 88u:
				TagId = input.ReadInt32();
				break;
			}
		}
	}
}
