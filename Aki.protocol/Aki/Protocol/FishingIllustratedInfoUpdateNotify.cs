using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingIllustratedInfoUpdateNotify)]
public sealed class FishingIllustratedInfoUpdateNotify : IMessage<FishingIllustratedInfoUpdateNotify>, IMessage, IEquatable<FishingIllustratedInfoUpdateNotify>, IDeepCloneable<FishingIllustratedInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IllustratedInfoFieldNumber = 12;

	private OneFishingIllustratedInfo illustratedInfo_;

	public const int UnlockDetectionsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unlockDetections_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unlockDetections_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneFishingIllustratedInfo IllustratedInfo
	{
		get
		{
			return illustratedInfo_;
		}
		set
		{
			illustratedInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockDetections => unlockDetections_;

	public static FishingIllustratedInfoUpdateNotify Create()
	{
		return new FishingIllustratedInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingIllustratedInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingIllustratedInfoUpdateNotify(FishingIllustratedInfoUpdateNotify other)
		: this()
	{
		illustratedInfo_ = ((other.illustratedInfo_ != null) ? other.illustratedInfo_.Clone() : null);
		unlockDetections_ = other.unlockDetections_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingIllustratedInfoUpdateNotify Clone()
	{
		return new FishingIllustratedInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingIllustratedInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingIllustratedInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(IllustratedInfo, other.IllustratedInfo))
		{
			return false;
		}
		if (!unlockDetections_.Equals(other.unlockDetections_))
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
		if (illustratedInfo_ != null)
		{
			num ^= IllustratedInfo.GetHashCode();
		}
		num ^= ((object)unlockDetections_).GetHashCode();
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
		unlockDetections_.WriteTo(ref output, _repeated_unlockDetections_codec);
		if (illustratedInfo_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)IllustratedInfo);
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
		if (illustratedInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)IllustratedInfo);
		}
		num += unlockDetections_.CalculateSize(_repeated_unlockDetections_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingIllustratedInfoUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.illustratedInfo_ != null)
		{
			if (illustratedInfo_ == null)
			{
				IllustratedInfo = new OneFishingIllustratedInfo();
			}
			IllustratedInfo.MergeFrom(other.IllustratedInfo);
		}
		unlockDetections_.Add((IEnumerable<int>)other.unlockDetections_);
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
			case 32u:
			case 34u:
				unlockDetections_.AddEntriesFrom(ref input, _repeated_unlockDetections_codec);
				break;
			case 98u:
				if (illustratedInfo_ == null)
				{
					IllustratedInfo = new OneFishingIllustratedInfo();
				}
				input.ReadMessage((IMessage)(object)IllustratedInfo);
				break;
			}
		}
	}
}
