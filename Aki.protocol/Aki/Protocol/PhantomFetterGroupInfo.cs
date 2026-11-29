using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomFetterGroupInfo : IMessage<PhantomFetterGroupInfo>, IMessage, IEquatable<PhantomFetterGroupInfo>, IDeepCloneable<PhantomFetterGroupInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomFetterGroupInfo> _parser = new MessageParser<PhantomFetterGroupInfo>((Func<PhantomFetterGroupInfo>)(() => new PhantomFetterGroupInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PhantomFetterGroupIdFieldNumber = 1;

	private int phantomFetterGroupId_;

	public const int CountNeedFieldNumber = 2;

	private int countNeed_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomFetterGroupInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomFetterGroupId
	{
		get
		{
			return phantomFetterGroupId_;
		}
		set
		{
			phantomFetterGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CountNeed
	{
		get
		{
			return countNeed_;
		}
		set
		{
			countNeed_ = value;
		}
	}

	public static PhantomFetterGroupInfo Create()
	{
		return new PhantomFetterGroupInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomFetterGroupInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomFetterGroupInfo(PhantomFetterGroupInfo other)
		: this()
	{
		phantomFetterGroupId_ = other.phantomFetterGroupId_;
		countNeed_ = other.countNeed_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomFetterGroupInfo Clone()
	{
		return new PhantomFetterGroupInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomFetterGroupInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomFetterGroupInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PhantomFetterGroupId != other.PhantomFetterGroupId)
		{
			return false;
		}
		if (CountNeed != other.CountNeed)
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
		if (PhantomFetterGroupId != 0)
		{
			num ^= PhantomFetterGroupId.GetHashCode();
		}
		if (CountNeed != 0)
		{
			num ^= CountNeed.GetHashCode();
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
		if (PhantomFetterGroupId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PhantomFetterGroupId);
		}
		if (CountNeed != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CountNeed);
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
		if (PhantomFetterGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomFetterGroupId);
		}
		if (CountNeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CountNeed);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomFetterGroupInfo other)
	{
		if (other != null)
		{
			if (other.PhantomFetterGroupId != 0)
			{
				PhantomFetterGroupId = other.PhantomFetterGroupId;
			}
			if (other.CountNeed != 0)
			{
				CountNeed = other.CountNeed;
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
				PhantomFetterGroupId = input.ReadInt32();
				break;
			case 16u:
				CountNeed = input.ReadInt32();
				break;
			}
		}
	}
}
