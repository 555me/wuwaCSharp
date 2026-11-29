using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TreasureBoxParam : IMessage<TreasureBoxParam>, IMessage, IEquatable<TreasureBoxParam>, IDeepCloneable<TreasureBoxParam>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TreasureBoxFieldNumber = 1;

	private static readonly FieldCodec<MarkPointRequestInfo> _repeated_treasureBox_codec = FieldCodec.ForMessage<MarkPointRequestInfo>(10u, MarkPointRequestInfo.Parser);

	private readonly RepeatedField<MarkPointRequestInfo> treasureBox_ = new RepeatedField<MarkPointRequestInfo>();

	public const int DetectionSlotIdFieldNumber = 2;

	private long detectionSlotId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MarkPointRequestInfo> TreasureBox => treasureBox_;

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

	public static TreasureBoxParam Create()
	{
		return new TreasureBoxParam();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureBoxParam()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureBoxParam(TreasureBoxParam other)
		: this()
	{
		treasureBox_ = other.treasureBox_.Clone();
		detectionSlotId_ = other.detectionSlotId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TreasureBoxParam Clone()
	{
		return new TreasureBoxParam(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TreasureBoxParam);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TreasureBoxParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!treasureBox_.Equals(other.treasureBox_))
		{
			return false;
		}
		if (DetectionSlotId != other.DetectionSlotId)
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
		num ^= ((object)treasureBox_).GetHashCode();
		if (DetectionSlotId != 0L)
		{
			num ^= DetectionSlotId.GetHashCode();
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
		treasureBox_.WriteTo(ref output, _repeated_treasureBox_codec);
		if (DetectionSlotId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(DetectionSlotId);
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
		num += treasureBox_.CalculateSize(_repeated_treasureBox_codec);
		if (DetectionSlotId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DetectionSlotId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TreasureBoxParam other)
	{
		if (other != null)
		{
			treasureBox_.Add((IEnumerable<MarkPointRequestInfo>)other.treasureBox_);
			if (other.DetectionSlotId != 0L)
			{
				DetectionSlotId = other.DetectionSlotId;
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
			case 10u:
				treasureBox_.AddEntriesFrom(ref input, _repeated_treasureBox_codec);
				break;
			case 16u:
				DetectionSlotId = input.ReadInt64();
				break;
			}
		}
	}
}
