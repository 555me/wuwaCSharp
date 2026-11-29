using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class H5ViewActivityData : IMessage<H5ViewActivityData>, IMessage, IEquatable<H5ViewActivityData>, IDeepCloneable<H5ViewActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RedDotFieldNumber = 1;

	private bool redDot_;

	public const int AllRewardClaimedFieldNumber = 2;

	private bool allRewardClaimed_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool RedDot
	{
		get
		{
			return redDot_;
		}
		set
		{
			redDot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AllRewardClaimed
	{
		get
		{
			return allRewardClaimed_;
		}
		set
		{
			allRewardClaimed_ = value;
		}
	}

	public static H5ViewActivityData Create()
	{
		return new H5ViewActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public H5ViewActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public H5ViewActivityData(H5ViewActivityData other)
		: this()
	{
		redDot_ = other.redDot_;
		allRewardClaimed_ = other.allRewardClaimed_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public H5ViewActivityData Clone()
	{
		return new H5ViewActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as H5ViewActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(H5ViewActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RedDot != other.RedDot)
		{
			return false;
		}
		if (AllRewardClaimed != other.AllRewardClaimed)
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
		if (RedDot)
		{
			num ^= RedDot.GetHashCode();
		}
		if (AllRewardClaimed)
		{
			num ^= AllRewardClaimed.GetHashCode();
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
		if (RedDot)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(RedDot);
		}
		if (AllRewardClaimed)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(AllRewardClaimed);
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
		if (RedDot)
		{
			num += 2;
		}
		if (AllRewardClaimed)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(H5ViewActivityData other)
	{
		if (other != null)
		{
			if (other.RedDot)
			{
				RedDot = other.RedDot;
			}
			if (other.AllRewardClaimed)
			{
				AllRewardClaimed = other.AllRewardClaimed;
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
				RedDot = input.ReadBool();
				break;
			case 16u:
				AllRewardClaimed = input.ReadBool();
				break;
			}
		}
	}
}
