using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FadeBackgroundFadeInEffectPb : IMessage<FadeBackgroundFadeInEffectPb>, IMessage, IEquatable<FadeBackgroundFadeInEffectPb>, IDeepCloneable<FadeBackgroundFadeInEffectPb>, IBufferMessage
{
	public enum FadeInEffectPbOneofCase
	{
		None,
		FadeBackgroundFadeInEffectBlackPb,
		FadeBackgroundFadeInEffectScreenPb
	}

	private UnknownFieldSet _unknownFields;

	public const int FadeBackgroundFadeInEffectBlackPbFieldNumber = 1;

	public const int FadeBackgroundFadeInEffectScreenPbFieldNumber = 2;

	private object fadeInEffectPb_;

	private FadeInEffectPbOneofCase fadeInEffectPbCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeInEffectBlackPb FadeBackgroundFadeInEffectBlackPb
	{
		get
		{
			if (fadeInEffectPbCase_ != FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectBlackPb)
			{
				return null;
			}
			return (FadeBackgroundFadeInEffectBlackPb)fadeInEffectPb_;
		}
		set
		{
			fadeInEffectPb_ = value;
			fadeInEffectPbCase_ = ((value != null) ? FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectBlackPb : FadeInEffectPbOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeInEffectScreenPb FadeBackgroundFadeInEffectScreenPb
	{
		get
		{
			if (fadeInEffectPbCase_ != FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectScreenPb)
			{
				return null;
			}
			return (FadeBackgroundFadeInEffectScreenPb)fadeInEffectPb_;
		}
		set
		{
			fadeInEffectPb_ = value;
			fadeInEffectPbCase_ = ((value != null) ? FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectScreenPb : FadeInEffectPbOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeInEffectPbOneofCase FadeInEffectPbCase => fadeInEffectPbCase_;

	public static FadeBackgroundFadeInEffectPb Create()
	{
		return new FadeBackgroundFadeInEffectPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeInEffectPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeInEffectPb(FadeBackgroundFadeInEffectPb other)
		: this()
	{
		switch (other.FadeInEffectPbCase)
		{
		case FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectBlackPb:
			FadeBackgroundFadeInEffectBlackPb = other.FadeBackgroundFadeInEffectBlackPb.Clone();
			break;
		case FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectScreenPb:
			FadeBackgroundFadeInEffectScreenPb = other.FadeBackgroundFadeInEffectScreenPb.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeInEffectPb Clone()
	{
		return new FadeBackgroundFadeInEffectPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFadeInEffectPb()
	{
		fadeInEffectPbCase_ = FadeInEffectPbOneofCase.None;
		fadeInEffectPb_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FadeBackgroundFadeInEffectPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FadeBackgroundFadeInEffectPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(FadeBackgroundFadeInEffectBlackPb, other.FadeBackgroundFadeInEffectBlackPb))
		{
			return false;
		}
		if (!object.Equals(FadeBackgroundFadeInEffectScreenPb, other.FadeBackgroundFadeInEffectScreenPb))
		{
			return false;
		}
		if (FadeInEffectPbCase != other.FadeInEffectPbCase)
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
		if (fadeInEffectPbCase_ == FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectBlackPb)
		{
			num ^= FadeBackgroundFadeInEffectBlackPb.GetHashCode();
		}
		if (fadeInEffectPbCase_ == FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectScreenPb)
		{
			num ^= FadeBackgroundFadeInEffectScreenPb.GetHashCode();
		}
		num ^= (int)fadeInEffectPbCase_;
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
		if (fadeInEffectPbCase_ == FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectBlackPb)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)FadeBackgroundFadeInEffectBlackPb);
		}
		if (fadeInEffectPbCase_ == FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectScreenPb)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)FadeBackgroundFadeInEffectScreenPb);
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
		if (fadeInEffectPbCase_ == FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectBlackPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FadeBackgroundFadeInEffectBlackPb);
		}
		if (fadeInEffectPbCase_ == FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectScreenPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FadeBackgroundFadeInEffectScreenPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FadeBackgroundFadeInEffectPb other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.FadeInEffectPbCase)
		{
		case FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectBlackPb:
			if (FadeBackgroundFadeInEffectBlackPb == null)
			{
				FadeBackgroundFadeInEffectBlackPb = new FadeBackgroundFadeInEffectBlackPb();
			}
			FadeBackgroundFadeInEffectBlackPb.MergeFrom(other.FadeBackgroundFadeInEffectBlackPb);
			break;
		case FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectScreenPb:
			if (FadeBackgroundFadeInEffectScreenPb == null)
			{
				FadeBackgroundFadeInEffectScreenPb = new FadeBackgroundFadeInEffectScreenPb();
			}
			FadeBackgroundFadeInEffectScreenPb.MergeFrom(other.FadeBackgroundFadeInEffectScreenPb);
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
				FadeBackgroundFadeInEffectBlackPb fadeBackgroundFadeInEffectBlackPb = new FadeBackgroundFadeInEffectBlackPb();
				if (fadeInEffectPbCase_ == FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectBlackPb)
				{
					fadeBackgroundFadeInEffectBlackPb.MergeFrom(FadeBackgroundFadeInEffectBlackPb);
				}
				input.ReadMessage((IMessage)(object)fadeBackgroundFadeInEffectBlackPb);
				FadeBackgroundFadeInEffectBlackPb = fadeBackgroundFadeInEffectBlackPb;
				break;
			}
			case 18u:
			{
				FadeBackgroundFadeInEffectScreenPb fadeBackgroundFadeInEffectScreenPb = new FadeBackgroundFadeInEffectScreenPb();
				if (fadeInEffectPbCase_ == FadeInEffectPbOneofCase.FadeBackgroundFadeInEffectScreenPb)
				{
					fadeBackgroundFadeInEffectScreenPb.MergeFrom(FadeBackgroundFadeInEffectScreenPb);
				}
				input.ReadMessage((IMessage)(object)fadeBackgroundFadeInEffectScreenPb);
				FadeBackgroundFadeInEffectScreenPb = fadeBackgroundFadeInEffectScreenPb;
				break;
			}
			}
		}
	}
}
