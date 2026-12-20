using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorOutlookAddNotify)]
public sealed class MotorOutlookAddNotify : IMessage<MotorOutlookAddNotify>, IMessage, IEquatable<MotorOutlookAddNotify>, IDeepCloneable<MotorOutlookAddNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotorSkinFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_motorSkin_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> motorSkin_ = new RepeatedField<int>();

	public const int MotorStickerFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_motorSticker_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> motorSticker_ = new RepeatedField<int>();

	public const int MotorDecorationFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_motorDecoration_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> motorDecoration_ = new RepeatedField<int>();

	public const int MotorFrameFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_motorFrame_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> motorFrame_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MotorSkin => motorSkin_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MotorSticker => motorSticker_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MotorDecoration => motorDecoration_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MotorFrame => motorFrame_;

	public static MotorOutlookAddNotify Create()
	{
		return new MotorOutlookAddNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookAddNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookAddNotify(MotorOutlookAddNotify other)
		: this()
	{
		motorSkin_ = other.motorSkin_.Clone();
		motorSticker_ = other.motorSticker_.Clone();
		motorDecoration_ = other.motorDecoration_.Clone();
		motorFrame_ = other.motorFrame_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookAddNotify Clone()
	{
		return new MotorOutlookAddNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOutlookAddNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOutlookAddNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!motorSkin_.Equals(other.motorSkin_))
		{
			return false;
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ((object)motorSkin_).GetHashCode();
		num ^= ((object)motorSticker_).GetHashCode();
		num ^= ((object)motorDecoration_).GetHashCode();
		num ^= ((object)motorFrame_).GetHashCode();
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
		motorSkin_.WriteTo(ref output, _repeated_motorSkin_codec);
		motorFrame_.WriteTo(ref output, _repeated_motorFrame_codec);
		motorSticker_.WriteTo(ref output, _repeated_motorSticker_codec);
		motorDecoration_.WriteTo(ref output, _repeated_motorDecoration_codec);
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
		num += motorSkin_.CalculateSize(_repeated_motorSkin_codec);
		num += motorSticker_.CalculateSize(_repeated_motorSticker_codec);
		num += motorDecoration_.CalculateSize(_repeated_motorDecoration_codec);
		num += motorFrame_.CalculateSize(_repeated_motorFrame_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorOutlookAddNotify other)
	{
		if (other != null)
		{
			motorSkin_.Add((IEnumerable<int>)other.motorSkin_);
			motorSticker_.Add((IEnumerable<int>)other.motorSticker_);
			motorDecoration_.Add((IEnumerable<int>)other.motorDecoration_);
			motorFrame_.Add((IEnumerable<int>)other.motorFrame_);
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
				motorSkin_.AddEntriesFrom(ref input, _repeated_motorSkin_codec);
				break;
			case 16u:
			case 18u:
				motorFrame_.AddEntriesFrom(ref input, _repeated_motorFrame_codec);
				break;
			case 80u:
			case 82u:
				motorSticker_.AddEntriesFrom(ref input, _repeated_motorSticker_codec);
				break;
			case 112u:
			case 114u:
				motorDecoration_.AddEntriesFrom(ref input, _repeated_motorDecoration_codec);
				break;
			}
		}
	}
}
