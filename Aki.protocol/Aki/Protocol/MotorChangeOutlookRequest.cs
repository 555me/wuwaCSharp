using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorChangeOutlookRequest)]
public sealed class MotorChangeOutlookRequest : IMessage<MotorChangeOutlookRequest>, IMessage, IEquatable<MotorChangeOutlookRequest>, IDeepCloneable<MotorChangeOutlookRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StickerEquippedFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_stickerEquipped_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> stickerEquipped_ = new RepeatedField<int>();

	public const int DecorationsEquippedFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_decorationsEquipped_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> decorationsEquipped_ = new RepeatedField<int>();

	public const int FrameEquippedFieldNumber = 7;

	private int frameEquipped_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> StickerEquipped => stickerEquipped_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DecorationsEquipped => decorationsEquipped_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FrameEquipped
	{
		get
		{
			return frameEquipped_;
		}
		set
		{
			frameEquipped_ = value;
		}
	}

	public static MotorChangeOutlookRequest Create()
	{
		return new MotorChangeOutlookRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorChangeOutlookRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorChangeOutlookRequest(MotorChangeOutlookRequest other)
		: this()
	{
		stickerEquipped_ = other.stickerEquipped_.Clone();
		decorationsEquipped_ = other.decorationsEquipped_.Clone();
		frameEquipped_ = other.frameEquipped_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorChangeOutlookRequest Clone()
	{
		return new MotorChangeOutlookRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorChangeOutlookRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorChangeOutlookRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!stickerEquipped_.Equals(other.stickerEquipped_))
		{
			return false;
		}
		if (!decorationsEquipped_.Equals(other.decorationsEquipped_))
		{
			return false;
		}
		if (FrameEquipped != other.FrameEquipped)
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
		num ^= ((object)stickerEquipped_).GetHashCode();
		num ^= ((object)decorationsEquipped_).GetHashCode();
		if (FrameEquipped != 0)
		{
			num ^= FrameEquipped.GetHashCode();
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
		decorationsEquipped_.WriteTo(ref output, _repeated_decorationsEquipped_codec);
		if (FrameEquipped != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(FrameEquipped);
		}
		stickerEquipped_.WriteTo(ref output, _repeated_stickerEquipped_codec);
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
		num += stickerEquipped_.CalculateSize(_repeated_stickerEquipped_codec);
		num += decorationsEquipped_.CalculateSize(_repeated_decorationsEquipped_codec);
		if (FrameEquipped != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FrameEquipped);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorChangeOutlookRequest other)
	{
		if (other != null)
		{
			stickerEquipped_.Add((IEnumerable<int>)other.stickerEquipped_);
			decorationsEquipped_.Add((IEnumerable<int>)other.decorationsEquipped_);
			if (other.FrameEquipped != 0)
			{
				FrameEquipped = other.FrameEquipped;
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
			case 10u:
				decorationsEquipped_.AddEntriesFrom(ref input, _repeated_decorationsEquipped_codec);
				break;
			case 56u:
				FrameEquipped = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				stickerEquipped_.AddEntriesFrom(ref input, _repeated_stickerEquipped_codec);
				break;
			}
		}
	}
}
