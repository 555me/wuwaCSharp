using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FlowOptionInfo : IMessage<FlowOptionInfo>, IMessage, IEquatable<FlowOptionInfo>, IDeepCloneable<FlowOptionInfo>, IBufferMessage
{
	private static readonly MessageParser<FlowOptionInfo> _parser = new MessageParser<FlowOptionInfo>((Func<FlowOptionInfo>)(() => new FlowOptionInfo()));

	private UnknownFieldSet _unknownFields;

	public const int TalkIdFieldNumber = 1;

	private int talkId_;

	public const int OptionIndexFieldNumber = 2;

	private int optionIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FlowOptionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TalkId
	{
		get
		{
			return talkId_;
		}
		set
		{
			talkId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OptionIndex
	{
		get
		{
			return optionIndex_;
		}
		set
		{
			optionIndex_ = value;
		}
	}

	public static FlowOptionInfo Create()
	{
		return new FlowOptionInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowOptionInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowOptionInfo(FlowOptionInfo other)
		: this()
	{
		talkId_ = other.talkId_;
		optionIndex_ = other.optionIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FlowOptionInfo Clone()
	{
		return new FlowOptionInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FlowOptionInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FlowOptionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TalkId != other.TalkId)
		{
			return false;
		}
		if (OptionIndex != other.OptionIndex)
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
		if (TalkId != 0)
		{
			num ^= TalkId.GetHashCode();
		}
		if (OptionIndex != 0)
		{
			num ^= OptionIndex.GetHashCode();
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
		if (TalkId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TalkId);
		}
		if (OptionIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(OptionIndex);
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
		if (TalkId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TalkId);
		}
		if (OptionIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OptionIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FlowOptionInfo other)
	{
		if (other != null)
		{
			if (other.TalkId != 0)
			{
				TalkId = other.TalkId;
			}
			if (other.OptionIndex != 0)
			{
				OptionIndex = other.OptionIndex;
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
				TalkId = input.ReadInt32();
				break;
			case 16u:
				OptionIndex = input.ReadInt32();
				break;
			}
		}
	}
}
