using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorOutlookEquippedChangeNotify)]
public sealed class MotorOutlookEquippedChangeNotify : IMessage<MotorOutlookEquippedChangeNotify>, IMessage, IEquatable<MotorOutlookEquippedChangeNotify>, IDeepCloneable<MotorOutlookEquippedChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotorOutlookEquippedFieldNumber = 6;

	private MotorOutlookEquippedPb motorOutlookEquipped_;

	public const int LatestMotorSkinSuitFieldNumber = 14;

	private static readonly FieldCodec<MotorOutlookEquippedPb> _repeated_latestMotorSkinSuit_codec = FieldCodec.ForMessage<MotorOutlookEquippedPb>(114u, MotorOutlookEquippedPb.Parser);

	private readonly RepeatedField<MotorOutlookEquippedPb> latestMotorSkinSuit_ = new RepeatedField<MotorOutlookEquippedPb>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEquippedPb MotorOutlookEquipped
	{
		get
		{
			return motorOutlookEquipped_;
		}
		set
		{
			motorOutlookEquipped_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorOutlookEquippedPb> LatestMotorSkinSuit => latestMotorSkinSuit_;

	public static MotorOutlookEquippedChangeNotify Create()
	{
		return new MotorOutlookEquippedChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEquippedChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEquippedChangeNotify(MotorOutlookEquippedChangeNotify other)
		: this()
	{
		motorOutlookEquipped_ = ((other.motorOutlookEquipped_ != null) ? other.motorOutlookEquipped_.Clone() : null);
		latestMotorSkinSuit_ = other.latestMotorSkinSuit_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEquippedChangeNotify Clone()
	{
		return new MotorOutlookEquippedChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOutlookEquippedChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOutlookEquippedChangeNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MotorOutlookEquipped, other.MotorOutlookEquipped))
		{
			return false;
		}
		if (!latestMotorSkinSuit_.Equals(other.latestMotorSkinSuit_))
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
		if (motorOutlookEquipped_ != null)
		{
			num ^= MotorOutlookEquipped.GetHashCode();
		}
		num ^= ((object)latestMotorSkinSuit_).GetHashCode();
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
		if (motorOutlookEquipped_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)MotorOutlookEquipped);
		}
		latestMotorSkinSuit_.WriteTo(ref output, _repeated_latestMotorSkinSuit_codec);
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
		if (motorOutlookEquipped_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorOutlookEquipped);
		}
		num += latestMotorSkinSuit_.CalculateSize(_repeated_latestMotorSkinSuit_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorOutlookEquippedChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.motorOutlookEquipped_ != null)
		{
			if (motorOutlookEquipped_ == null)
			{
				MotorOutlookEquipped = new MotorOutlookEquippedPb();
			}
			MotorOutlookEquipped.MergeFrom(other.MotorOutlookEquipped);
		}
		latestMotorSkinSuit_.Add((IEnumerable<MotorOutlookEquippedPb>)other.latestMotorSkinSuit_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 50u:
				if (motorOutlookEquipped_ == null)
				{
					MotorOutlookEquipped = new MotorOutlookEquippedPb();
				}
				input.ReadMessage((IMessage)(object)MotorOutlookEquipped);
				break;
			case 114u:
				latestMotorSkinSuit_.AddEntriesFrom(ref input, _repeated_latestMotorSkinSuit_codec);
				break;
			}
		}
	}
}
