using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorOutlookOwnedPb : IMessage<MotorOutlookOwnedPb>, IMessage, IEquatable<MotorOutlookOwnedPb>, IDeepCloneable<MotorOutlookOwnedPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkinOwnedFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_skinOwned_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> skinOwned_ = new RepeatedField<int>();

	public const int StickerOwnedFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_stickerOwned_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> stickerOwned_ = new RepeatedField<int>();

	public const int DecorationsOwnedFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_decorationsOwned_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> decorationsOwned_ = new RepeatedField<int>();

	public const int FrameOwnedFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_frameOwned_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> frameOwned_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkinOwned => skinOwned_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> StickerOwned => stickerOwned_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DecorationsOwned => decorationsOwned_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FrameOwned => frameOwned_;

	public static MotorOutlookOwnedPb Create()
	{
		return new MotorOutlookOwnedPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookOwnedPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookOwnedPb(MotorOutlookOwnedPb other)
		: this()
	{
		skinOwned_ = other.skinOwned_.Clone();
		stickerOwned_ = other.stickerOwned_.Clone();
		decorationsOwned_ = other.decorationsOwned_.Clone();
		frameOwned_ = other.frameOwned_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookOwnedPb Clone()
	{
		return new MotorOutlookOwnedPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOutlookOwnedPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOutlookOwnedPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!skinOwned_.Equals(other.skinOwned_))
		{
			return false;
		}
		if (!stickerOwned_.Equals(other.stickerOwned_))
		{
			return false;
		}
		if (!decorationsOwned_.Equals(other.decorationsOwned_))
		{
			return false;
		}
		if (!frameOwned_.Equals(other.frameOwned_))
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
		num ^= ((object)skinOwned_).GetHashCode();
		num ^= ((object)stickerOwned_).GetHashCode();
		num ^= ((object)decorationsOwned_).GetHashCode();
		num ^= ((object)frameOwned_).GetHashCode();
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
		stickerOwned_.WriteTo(ref output, _repeated_stickerOwned_codec);
		skinOwned_.WriteTo(ref output, _repeated_skinOwned_codec);
		decorationsOwned_.WriteTo(ref output, _repeated_decorationsOwned_codec);
		frameOwned_.WriteTo(ref output, _repeated_frameOwned_codec);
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
		num += skinOwned_.CalculateSize(_repeated_skinOwned_codec);
		num += stickerOwned_.CalculateSize(_repeated_stickerOwned_codec);
		num += decorationsOwned_.CalculateSize(_repeated_decorationsOwned_codec);
		num += frameOwned_.CalculateSize(_repeated_frameOwned_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorOutlookOwnedPb other)
	{
		if (other != null)
		{
			skinOwned_.Add((IEnumerable<int>)other.skinOwned_);
			stickerOwned_.Add((IEnumerable<int>)other.stickerOwned_);
			decorationsOwned_.Add((IEnumerable<int>)other.decorationsOwned_);
			frameOwned_.Add((IEnumerable<int>)other.frameOwned_);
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
				stickerOwned_.AddEntriesFrom(ref input, _repeated_stickerOwned_codec);
				break;
			case 16u:
			case 18u:
				skinOwned_.AddEntriesFrom(ref input, _repeated_skinOwned_codec);
				break;
			case 24u:
			case 26u:
				decorationsOwned_.AddEntriesFrom(ref input, _repeated_decorationsOwned_codec);
				break;
			case 32u:
			case 34u:
				frameOwned_.AddEntriesFrom(ref input, _repeated_frameOwned_codec);
				break;
			}
		}
	}
}
