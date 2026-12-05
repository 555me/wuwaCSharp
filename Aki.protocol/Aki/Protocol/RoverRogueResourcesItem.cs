using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueResourcesItem : IMessage<RoverRogueResourcesItem>, IMessage, IEquatable<RoverRogueResourcesItem>, IDeepCloneable<RoverRogueResourcesItem>, IBufferMessage
{
	private static readonly MessageParser<RoverRogueResourcesItem> _parser = new MessageParser<RoverRogueResourcesItem>((Func<RoverRogueResourcesItem>)(() => new RoverRogueResourcesItem()));

	private UnknownFieldSet _unknownFields;

	public const int ConfIdFieldNumber = 1;

	private int confId_;

	public const int RoundNumFieldNumber = 2;

	private int roundNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoverRogueResourcesItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfId
	{
		get
		{
			return confId_;
		}
		set
		{
			confId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundNum
	{
		get
		{
			return roundNum_;
		}
		set
		{
			roundNum_ = value;
		}
	}

	public static RoverRogueResourcesItem Create()
	{
		return new RoverRogueResourcesItem();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueResourcesItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueResourcesItem(RoverRogueResourcesItem other)
		: this()
	{
		confId_ = other.confId_;
		roundNum_ = other.roundNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueResourcesItem Clone()
	{
		return new RoverRogueResourcesItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueResourcesItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueResourcesItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConfId != other.ConfId)
		{
			return false;
		}
		if (RoundNum != other.RoundNum)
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
		if (ConfId != 0)
		{
			num ^= ConfId.GetHashCode();
		}
		if (RoundNum != 0)
		{
			num ^= RoundNum.GetHashCode();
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
		if (ConfId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConfId);
		}
		if (RoundNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoundNum);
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
		if (ConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfId);
		}
		if (RoundNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueResourcesItem other)
	{
		if (other != null)
		{
			if (other.ConfId != 0)
			{
				ConfId = other.ConfId;
			}
			if (other.RoundNum != 0)
			{
				RoundNum = other.RoundNum;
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
				ConfId = input.ReadInt32();
				break;
			case 16u:
				RoundNum = input.ReadInt32();
				break;
			}
		}
	}
}
