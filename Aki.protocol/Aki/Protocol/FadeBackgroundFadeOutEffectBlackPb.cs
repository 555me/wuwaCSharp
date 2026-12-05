using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FadeBackgroundFadeOutEffectBlackPb : IMessage<FadeBackgroundFadeOutEffectBlackPb>, IMessage, IEquatable<FadeBackgroundFadeOutEffectBlackPb>, IDeepCloneable<FadeBackgroundFadeOutEffectBlackPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int FadeColorFieldNumber = 1;

	private int fadeColor_;

	public const int FadeInTimeFieldNumber = 2;

	private static readonly float FadeInTimeDefaultValue;

	private float fadeInTime_;

	public const int FadeOutTimeFieldNumber = 3;

	private static readonly float FadeOutTimeDefaultValue;

	private float fadeOutTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FadeColor
	{
		get
		{
			return fadeColor_;
		}
		set
		{
			fadeColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FadeInTime
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return fadeInTime_;
			}
			return FadeInTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			fadeInTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFadeInTime => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FadeOutTime
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return fadeOutTime_;
			}
			return FadeOutTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			fadeOutTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFadeOutTime => (_hasBits0 & 2) != 0;

	public static FadeBackgroundFadeOutEffectBlackPb Create()
	{
		return new FadeBackgroundFadeOutEffectBlackPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeOutEffectBlackPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeOutEffectBlackPb(FadeBackgroundFadeOutEffectBlackPb other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		fadeColor_ = other.fadeColor_;
		fadeInTime_ = other.fadeInTime_;
		fadeOutTime_ = other.fadeOutTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeOutEffectBlackPb Clone()
	{
		return new FadeBackgroundFadeOutEffectBlackPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFadeInTime()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFadeOutTime()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FadeBackgroundFadeOutEffectBlackPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FadeBackgroundFadeOutEffectBlackPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FadeColor != other.FadeColor)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FadeInTime, other.FadeInTime))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FadeOutTime, other.FadeOutTime))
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
		if (FadeColor != 0)
		{
			num ^= FadeColor.GetHashCode();
		}
		if (HasFadeInTime)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FadeInTime);
		}
		if (HasFadeOutTime)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FadeOutTime);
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
		if (FadeColor != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FadeColor);
		}
		if (HasFadeInTime)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(FadeInTime);
		}
		if (HasFadeOutTime)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(FadeOutTime);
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
		if (FadeColor != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FadeColor);
		}
		if (HasFadeInTime)
		{
			num += 5;
		}
		if (HasFadeOutTime)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FadeBackgroundFadeOutEffectBlackPb other)
	{
		if (other != null)
		{
			if (other.FadeColor != 0)
			{
				FadeColor = other.FadeColor;
			}
			if (other.HasFadeInTime)
			{
				FadeInTime = other.FadeInTime;
			}
			if (other.HasFadeOutTime)
			{
				FadeOutTime = other.FadeOutTime;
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
				FadeColor = input.ReadInt32();
				break;
			case 21u:
				FadeInTime = input.ReadFloat();
				break;
			case 29u:
				FadeOutTime = input.ReadFloat();
				break;
			}
		}
	}
}
