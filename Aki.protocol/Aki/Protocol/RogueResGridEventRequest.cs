using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResGridEventRequest)]
public sealed class RogueResGridEventRequest : IMessage<RogueResGridEventRequest>, IMessage, IEquatable<RogueResGridEventRequest>, IDeepCloneable<RogueResGridEventRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GridIndexFieldNumber = 14;

	private int gridIndex_;

	public const int OptionIndexFieldNumber = 8;

	private int optionIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GridIndex
	{
		get
		{
			return gridIndex_;
		}
		set
		{
			gridIndex_ = value;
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

	public static RogueResGridEventRequest Create()
	{
		return new RogueResGridEventRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGridEventRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGridEventRequest(RogueResGridEventRequest other)
		: this()
	{
		gridIndex_ = other.gridIndex_;
		optionIndex_ = other.optionIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGridEventRequest Clone()
	{
		return new RogueResGridEventRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResGridEventRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResGridEventRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GridIndex != other.GridIndex)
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
		if (GridIndex != 0)
		{
			num ^= GridIndex.GetHashCode();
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
		if (OptionIndex != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(OptionIndex);
		}
		if (GridIndex != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(GridIndex);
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
		if (GridIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GridIndex);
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
	public void MergeFrom(RogueResGridEventRequest other)
	{
		if (other != null)
		{
			if (other.GridIndex != 0)
			{
				GridIndex = other.GridIndex;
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
			case 64u:
				OptionIndex = input.ReadInt32();
				break;
			case 112u:
				GridIndex = input.ReadInt32();
				break;
			}
		}
	}
}
