using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorOutlookRegionPb : IMessage<MotorOutlookRegionPb>, IMessage, IEquatable<MotorOutlookRegionPb>, IDeepCloneable<MotorOutlookRegionPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotorStickerFieldNumber = 4;

	private static readonly FieldCodec<MotorOutlookIdTimePairPb> _repeated_motorSticker_codec = FieldCodec.ForMessage<MotorOutlookIdTimePairPb>(34u, MotorOutlookIdTimePairPb.Parser);

	private readonly RepeatedField<MotorOutlookIdTimePairPb> motorSticker_ = new RepeatedField<MotorOutlookIdTimePairPb>();

	public const int MotorDecorationFieldNumber = 5;

	private static readonly FieldCodec<MotorOutlookIdTimePairPb> _repeated_motorDecoration_codec = FieldCodec.ForMessage<MotorOutlookIdTimePairPb>(42u, MotorOutlookIdTimePairPb.Parser);

	private readonly RepeatedField<MotorOutlookIdTimePairPb> motorDecoration_ = new RepeatedField<MotorOutlookIdTimePairPb>();

	public const int MotorFrameFieldNumber = 6;

	private static readonly FieldCodec<MotorOutlookIdTimePairPb> _repeated_motorFrame_codec = FieldCodec.ForMessage<MotorOutlookIdTimePairPb>(50u, MotorOutlookIdTimePairPb.Parser);

	private readonly RepeatedField<MotorOutlookIdTimePairPb> motorFrame_ = new RepeatedField<MotorOutlookIdTimePairPb>();

	public const int MotorStickerIdFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_motorStickerId_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> motorStickerId_ = new RepeatedField<int>();

	public const int MotorDecorationIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_motorDecorationId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> motorDecorationId_ = new RepeatedField<int>();

	public const int MotorFrameIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_motorFrameId_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> motorFrameId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorOutlookIdTimePairPb> MotorSticker => motorSticker_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorOutlookIdTimePairPb> MotorDecoration => motorDecoration_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorOutlookIdTimePairPb> MotorFrame => motorFrame_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MotorStickerId => motorStickerId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MotorDecorationId => motorDecorationId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MotorFrameId => motorFrameId_;

	public static MotorOutlookRegionPb Create()
	{
		return new MotorOutlookRegionPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookRegionPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookRegionPb(MotorOutlookRegionPb other)
		: this()
	{
		motorSticker_ = other.motorSticker_.Clone();
		motorDecoration_ = other.motorDecoration_.Clone();
		motorFrame_ = other.motorFrame_.Clone();
		motorStickerId_ = other.motorStickerId_.Clone();
		motorDecorationId_ = other.motorDecorationId_.Clone();
		motorFrameId_ = other.motorFrameId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookRegionPb Clone()
	{
		return new MotorOutlookRegionPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOutlookRegionPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOutlookRegionPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!motorSticker_.Equals(other.motorSticker_))
		{
			return false;
		}
		if (!motorDecoration_.Equals(other.motorDecoration_))
		{
			return false;
		}
		if (!motorFrame_.Equals(other.motorFrame_))
		{
			return false;
		}
		if (!motorStickerId_.Equals(other.motorStickerId_))
		{
			return false;
		}
		if (!motorDecorationId_.Equals(other.motorDecorationId_))
		{
			return false;
		}
		if (!motorFrameId_.Equals(other.motorFrameId_))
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
		num ^= ((object)motorSticker_).GetHashCode();
		num ^= ((object)motorDecoration_).GetHashCode();
		num ^= ((object)motorFrame_).GetHashCode();
		num ^= ((object)motorStickerId_).GetHashCode();
		num ^= ((object)motorDecorationId_).GetHashCode();
		num ^= ((object)motorFrameId_).GetHashCode();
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
		motorStickerId_.WriteTo(ref output, _repeated_motorStickerId_codec);
		motorDecorationId_.WriteTo(ref output, _repeated_motorDecorationId_codec);
		motorFrameId_.WriteTo(ref output, _repeated_motorFrameId_codec);
		motorSticker_.WriteTo(ref output, _repeated_motorSticker_codec);
		motorDecoration_.WriteTo(ref output, _repeated_motorDecoration_codec);
		motorFrame_.WriteTo(ref output, _repeated_motorFrame_codec);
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
		num += motorSticker_.CalculateSize(_repeated_motorSticker_codec);
		num += motorDecoration_.CalculateSize(_repeated_motorDecoration_codec);
		num += motorFrame_.CalculateSize(_repeated_motorFrame_codec);
		num += motorStickerId_.CalculateSize(_repeated_motorStickerId_codec);
		num += motorDecorationId_.CalculateSize(_repeated_motorDecorationId_codec);
		num += motorFrameId_.CalculateSize(_repeated_motorFrameId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorOutlookRegionPb other)
	{
		if (other != null)
		{
			motorSticker_.Add((IEnumerable<MotorOutlookIdTimePairPb>)other.motorSticker_);
			motorDecoration_.Add((IEnumerable<MotorOutlookIdTimePairPb>)other.motorDecoration_);
			motorFrame_.Add((IEnumerable<MotorOutlookIdTimePairPb>)other.motorFrame_);
			motorStickerId_.Add((IEnumerable<int>)other.motorStickerId_);
			motorDecorationId_.Add((IEnumerable<int>)other.motorDecorationId_);
			motorFrameId_.Add((IEnumerable<int>)other.motorFrameId_);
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
			case 10u:
				motorStickerId_.AddEntriesFrom(ref input, _repeated_motorStickerId_codec);
				break;
			case 16u:
			case 18u:
				motorDecorationId_.AddEntriesFrom(ref input, _repeated_motorDecorationId_codec);
				break;
			case 24u:
			case 26u:
				motorFrameId_.AddEntriesFrom(ref input, _repeated_motorFrameId_codec);
				break;
			case 34u:
				motorSticker_.AddEntriesFrom(ref input, _repeated_motorSticker_codec);
				break;
			case 42u:
				motorDecoration_.AddEntriesFrom(ref input, _repeated_motorDecoration_codec);
				break;
			case 50u:
				motorFrame_.AddEntriesFrom(ref input, _repeated_motorFrame_codec);
				break;
			}
		}
	}
}
