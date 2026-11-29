using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FadeBackgroundFadeOutEffectPb : IMessage<FadeBackgroundFadeOutEffectPb>, IMessage, IEquatable<FadeBackgroundFadeOutEffectPb>, IDeepCloneable<FadeBackgroundFadeOutEffectPb>, IBufferMessage
{
	public enum FadeOutEffectOneofCase
	{
		None,
		FadeBackgroundFadeOutEffectBlackPb,
		FadeBackgroundFadeOutEffectSceenPb
	}

	private UnknownFieldSet _unknownFields;

	public const int FadeBackgroundFadeOutEffectBlackPbFieldNumber = 1;

	public const int FadeBackgroundFadeOutEffectSceenPbFieldNumber = 2;

	private object fadeOutEffect_;

	private FadeOutEffectOneofCase fadeOutEffectCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeOutEffectBlackPb FadeBackgroundFadeOutEffectBlackPb
	{
		get
		{
			if (fadeOutEffectCase_ != FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectBlackPb)
			{
				return null;
			}
			return (FadeBackgroundFadeOutEffectBlackPb)fadeOutEffect_;
		}
		set
		{
			fadeOutEffect_ = value;
			fadeOutEffectCase_ = ((value != null) ? FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectBlackPb : FadeOutEffectOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeOutEffectSceenPb FadeBackgroundFadeOutEffectSceenPb
	{
		get
		{
			if (fadeOutEffectCase_ != FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectSceenPb)
			{
				return null;
			}
			return (FadeBackgroundFadeOutEffectSceenPb)fadeOutEffect_;
		}
		set
		{
			fadeOutEffect_ = value;
			fadeOutEffectCase_ = ((value != null) ? FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectSceenPb : FadeOutEffectOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeOutEffectOneofCase FadeOutEffectCase => fadeOutEffectCase_;

	public static FadeBackgroundFadeOutEffectPb Create()
	{
		return new FadeBackgroundFadeOutEffectPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeOutEffectPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeOutEffectPb(FadeBackgroundFadeOutEffectPb other)
		: this()
	{
		switch (other.FadeOutEffectCase)
		{
		case FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectBlackPb:
			FadeBackgroundFadeOutEffectBlackPb = other.FadeBackgroundFadeOutEffectBlackPb.Clone();
			break;
		case FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectSceenPb:
			FadeBackgroundFadeOutEffectSceenPb = other.FadeBackgroundFadeOutEffectSceenPb.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeOutEffectPb Clone()
	{
		return new FadeBackgroundFadeOutEffectPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFadeOutEffect()
	{
		fadeOutEffectCase_ = FadeOutEffectOneofCase.None;
		fadeOutEffect_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FadeBackgroundFadeOutEffectPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FadeBackgroundFadeOutEffectPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(FadeBackgroundFadeOutEffectBlackPb, other.FadeBackgroundFadeOutEffectBlackPb))
		{
			return false;
		}
		if (!object.Equals(FadeBackgroundFadeOutEffectSceenPb, other.FadeBackgroundFadeOutEffectSceenPb))
		{
			return false;
		}
		if (FadeOutEffectCase != other.FadeOutEffectCase)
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
		if (fadeOutEffectCase_ == FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectBlackPb)
		{
			num ^= FadeBackgroundFadeOutEffectBlackPb.GetHashCode();
		}
		if (fadeOutEffectCase_ == FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectSceenPb)
		{
			num ^= FadeBackgroundFadeOutEffectSceenPb.GetHashCode();
		}
		num ^= (int)fadeOutEffectCase_;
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
		if (fadeOutEffectCase_ == FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectBlackPb)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)FadeBackgroundFadeOutEffectBlackPb);
		}
		if (fadeOutEffectCase_ == FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectSceenPb)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)FadeBackgroundFadeOutEffectSceenPb);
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
		if (fadeOutEffectCase_ == FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectBlackPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FadeBackgroundFadeOutEffectBlackPb);
		}
		if (fadeOutEffectCase_ == FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectSceenPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FadeBackgroundFadeOutEffectSceenPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FadeBackgroundFadeOutEffectPb other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.FadeOutEffectCase)
		{
		case FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectBlackPb:
			if (FadeBackgroundFadeOutEffectBlackPb == null)
			{
				FadeBackgroundFadeOutEffectBlackPb = new FadeBackgroundFadeOutEffectBlackPb();
			}
			FadeBackgroundFadeOutEffectBlackPb.MergeFrom(other.FadeBackgroundFadeOutEffectBlackPb);
			break;
		case FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectSceenPb:
			if (FadeBackgroundFadeOutEffectSceenPb == null)
			{
				FadeBackgroundFadeOutEffectSceenPb = new FadeBackgroundFadeOutEffectSceenPb();
			}
			FadeBackgroundFadeOutEffectSceenPb.MergeFrom(other.FadeBackgroundFadeOutEffectSceenPb);
			break;
		}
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
			case 10u:
			{
				FadeBackgroundFadeOutEffectBlackPb fadeBackgroundFadeOutEffectBlackPb = new FadeBackgroundFadeOutEffectBlackPb();
				if (fadeOutEffectCase_ == FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectBlackPb)
				{
					fadeBackgroundFadeOutEffectBlackPb.MergeFrom(FadeBackgroundFadeOutEffectBlackPb);
				}
				input.ReadMessage((IMessage)(object)fadeBackgroundFadeOutEffectBlackPb);
				FadeBackgroundFadeOutEffectBlackPb = fadeBackgroundFadeOutEffectBlackPb;
				break;
			}
			case 18u:
			{
				FadeBackgroundFadeOutEffectSceenPb fadeBackgroundFadeOutEffectSceenPb = new FadeBackgroundFadeOutEffectSceenPb();
				if (fadeOutEffectCase_ == FadeOutEffectOneofCase.FadeBackgroundFadeOutEffectSceenPb)
				{
					fadeBackgroundFadeOutEffectSceenPb.MergeFrom(FadeBackgroundFadeOutEffectSceenPb);
				}
				input.ReadMessage((IMessage)(object)fadeBackgroundFadeOutEffectSceenPb);
				FadeBackgroundFadeOutEffectSceenPb = fadeBackgroundFadeOutEffectSceenPb;
				break;
			}
			}
		}
	}
}
