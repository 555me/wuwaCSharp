using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TreasureBoxSlotInfo : IMessage<TreasureBoxSlotInfo>, IMessage, IEquatable<TreasureBoxSlotInfo>, IDeepCloneable<TreasureBoxSlotInfo>, IBufferMessage
{
	private static readonly MessageParser<TreasureBoxSlotInfo> _parser = new MessageParser<TreasureBoxSlotInfo>((Func<TreasureBoxSlotInfo>)(() => new TreasureBoxSlotInfo()));

	private UnknownFieldSet _unknownFields;

	public const int DetectionSlotIdFieldNumber = 1;

	private long detectionSlotId_;

	public const int MarkIdFieldNumber = 2;

	private int markId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TreasureBoxSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DetectionSlotId
	{
		get
		{
			return detectionSlotId_;
		}
		set
		{
			detectionSlotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MarkId
	{
		get
		{
			return markId_;
		}
		set
		{
			markId_ = value;
		}
	}

	public static TreasureBoxSlotInfo Create()
	{
		return new TreasureBoxSlotInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureBoxSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureBoxSlotInfo(TreasureBoxSlotInfo other)
		: this()
	{
		detectionSlotId_ = other.detectionSlotId_;
		markId_ = other.markId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureBoxSlotInfo Clone()
	{
		return new TreasureBoxSlotInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TreasureBoxSlotInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TreasureBoxSlotInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DetectionSlotId != other.DetectionSlotId)
		{
			return false;
		}
		if (MarkId != other.MarkId)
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
		if (DetectionSlotId != 0L)
		{
			num ^= DetectionSlotId.GetHashCode();
		}
		if (MarkId != 0)
		{
			num ^= MarkId.GetHashCode();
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
		if (DetectionSlotId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(DetectionSlotId);
		}
		if (MarkId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MarkId);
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
		if (DetectionSlotId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DetectionSlotId);
		}
		if (MarkId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MarkId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TreasureBoxSlotInfo other)
	{
		if (other != null)
		{
			if (other.DetectionSlotId != 0L)
			{
				DetectionSlotId = other.DetectionSlotId;
			}
			if (other.MarkId != 0)
			{
				MarkId = other.MarkId;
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
				DetectionSlotId = input.ReadInt64();
				break;
			case 16u:
				MarkId = input.ReadInt32();
				break;
			}
		}
	}
}
