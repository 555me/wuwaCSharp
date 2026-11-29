using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorOutlookEquippedPb : IMessage<MotorOutlookEquippedPb>, IMessage, IEquatable<MotorOutlookEquippedPb>, IDeepCloneable<MotorOutlookEquippedPb>, IBufferMessage
{
	private static readonly MessageParser<MotorOutlookEquippedPb> _parser = new MessageParser<MotorOutlookEquippedPb>((Func<MotorOutlookEquippedPb>)(() => new MotorOutlookEquippedPb()));

	private UnknownFieldSet _unknownFields;

	public const int SkinEquippedFieldNumber = 1;

	private int skinEquipped_;

	public const int StickerEquippedFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_stickerEquipped_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> stickerEquipped_ = new RepeatedField<int>();

	public const int DecorationsEquippedFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_decorationsEquipped_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> decorationsEquipped_ = new RepeatedField<int>();

	public const int FrameEquippedFieldNumber = 4;

	private int frameEquipped_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MotorOutlookEquippedPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkinEquipped
	{
		get
		{
			return skinEquipped_;
		}
		set
		{
			skinEquipped_ = value;
		}
	}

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

	public static MotorOutlookEquippedPb Create()
	{
		return new MotorOutlookEquippedPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEquippedPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEquippedPb(MotorOutlookEquippedPb other)
		: this()
	{
		skinEquipped_ = other.skinEquipped_;
		stickerEquipped_ = other.stickerEquipped_.Clone();
		decorationsEquipped_ = other.decorationsEquipped_.Clone();
		frameEquipped_ = other.frameEquipped_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEquippedPb Clone()
	{
		return new MotorOutlookEquippedPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOutlookEquippedPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOutlookEquippedPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SkinEquipped != other.SkinEquipped)
		{
			return false;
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
		if (SkinEquipped != 0)
		{
			num ^= SkinEquipped.GetHashCode();
		}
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
		if (SkinEquipped != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SkinEquipped);
		}
		stickerEquipped_.WriteTo(ref output, _repeated_stickerEquipped_codec);
		decorationsEquipped_.WriteTo(ref output, _repeated_decorationsEquipped_codec);
		if (FrameEquipped != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(FrameEquipped);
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
		if (SkinEquipped != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkinEquipped);
		}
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
	public void MergeFrom(MotorOutlookEquippedPb other)
	{
		if (other != null)
		{
			if (other.SkinEquipped != 0)
			{
				SkinEquipped = other.SkinEquipped;
			}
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
				SkinEquipped = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				stickerEquipped_.AddEntriesFrom(ref input, _repeated_stickerEquipped_codec);
				break;
			case 24u:
			case 26u:
				decorationsEquipped_.AddEntriesFrom(ref input, _repeated_decorationsEquipped_codec);
				break;
			case 32u:
				FrameEquipped = input.ReadInt32();
				break;
			}
		}
	}
}
