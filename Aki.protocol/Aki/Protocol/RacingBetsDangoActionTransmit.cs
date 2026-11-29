using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsDangoActionTransmit : IMessage<RacingBetsDangoActionTransmit>, IMessage, IEquatable<RacingBetsDangoActionTransmit>, IDeepCloneable<RacingBetsDangoActionTransmit>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DataFieldNumber = 1;

	private static readonly FieldCodec<RacingBetsTransmitData> _repeated_data_codec = FieldCodec.ForMessage<RacingBetsTransmitData>(10u, RacingBetsTransmitData.Parser);

	private readonly RepeatedField<RacingBetsTransmitData> data_ = new RepeatedField<RacingBetsTransmitData>();

	public const int TriggerDangoIdFieldNumber = 4;

	private int triggerDangoId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RacingBetsTransmitData> Data => data_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TriggerDangoId
	{
		get
		{
			return triggerDangoId_;
		}
		set
		{
			triggerDangoId_ = value;
		}
	}

	public static RacingBetsDangoActionTransmit Create()
	{
		return new RacingBetsDangoActionTransmit();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionTransmit()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionTransmit(RacingBetsDangoActionTransmit other)
		: this()
	{
		data_ = other.data_.Clone();
		triggerDangoId_ = other.triggerDangoId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsDangoActionTransmit Clone()
	{
		return new RacingBetsDangoActionTransmit(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsDangoActionTransmit);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsDangoActionTransmit other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!data_.Equals(other.data_))
		{
			return false;
		}
		if (TriggerDangoId != other.TriggerDangoId)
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
		num ^= ((object)data_).GetHashCode();
		if (TriggerDangoId != 0)
		{
			num ^= TriggerDangoId.GetHashCode();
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
		data_.WriteTo(ref output, _repeated_data_codec);
		if (TriggerDangoId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(TriggerDangoId);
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
		num += data_.CalculateSize(_repeated_data_codec);
		if (TriggerDangoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TriggerDangoId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsDangoActionTransmit other)
	{
		if (other != null)
		{
			data_.Add((IEnumerable<RacingBetsTransmitData>)other.data_);
			if (other.TriggerDangoId != 0)
			{
				TriggerDangoId = other.TriggerDangoId;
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
				data_.AddEntriesFrom(ref input, _repeated_data_codec);
				break;
			case 32u:
				TriggerDangoId = input.ReadInt32();
				break;
			}
		}
	}
}
