using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TransitionWithSpineLoadingPb : IMessage<TransitionWithSpineLoadingPb>, IMessage, IEquatable<TransitionWithSpineLoadingPb>, IDeepCloneable<TransitionWithSpineLoadingPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ICustomScreenTypeBasePbFieldNumber = 1;

	private ICustomScreenTypeBasePb iCustomScreenTypeBasePb_;

	public const int FadeBackgroundFadeInEffectPbFieldNumber = 2;

	private FadeBackgroundFadeInEffectPb fadeBackgroundFadeInEffectPb_;

	public const int FadeBackgroundFadeOutEffectPbFieldNumber = 3;

	private FadeBackgroundFadeOutEffectPb fadeBackgroundFadeOutEffectPb_;

	public const int KeepTimeFieldNumber = 4;

	private static readonly float KeepTimeDefaultValue = 0f;

	private float keepTime_;

	public const int ICustomShowUiPbFieldNumber = 5;

	private ICustomShowUiPb iCustomShowUiPb_;

	public const int StartAkEventFieldNumber = 6;

	private static readonly string StartAkEventDefaultValue = "";

	private string startAkEvent_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenTypeBasePb ICustomScreenTypeBasePb
	{
		get
		{
			return iCustomScreenTypeBasePb_;
		}
		set
		{
			iCustomScreenTypeBasePb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeInEffectPb FadeBackgroundFadeInEffectPb
	{
		get
		{
			return fadeBackgroundFadeInEffectPb_;
		}
		set
		{
			fadeBackgroundFadeInEffectPb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeOutEffectPb FadeBackgroundFadeOutEffectPb
	{
		get
		{
			return fadeBackgroundFadeOutEffectPb_;
		}
		set
		{
			fadeBackgroundFadeOutEffectPb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float KeepTime
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return keepTime_;
			}
			return KeepTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			keepTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasKeepTime => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomShowUiPb ICustomShowUiPb
	{
		get
		{
			return iCustomShowUiPb_;
		}
		set
		{
			iCustomShowUiPb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string StartAkEvent
	{
		get
		{
			return startAkEvent_ ?? StartAkEventDefaultValue;
		}
		set
		{
			startAkEvent_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasStartAkEvent => startAkEvent_ != null;

	public static TransitionWithSpineLoadingPb Create()
	{
		return new TransitionWithSpineLoadingPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionWithSpineLoadingPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionWithSpineLoadingPb(TransitionWithSpineLoadingPb other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		iCustomScreenTypeBasePb_ = ((other.iCustomScreenTypeBasePb_ != null) ? other.iCustomScreenTypeBasePb_.Clone() : null);
		fadeBackgroundFadeInEffectPb_ = ((other.fadeBackgroundFadeInEffectPb_ != null) ? other.fadeBackgroundFadeInEffectPb_.Clone() : null);
		fadeBackgroundFadeOutEffectPb_ = ((other.fadeBackgroundFadeOutEffectPb_ != null) ? other.fadeBackgroundFadeOutEffectPb_.Clone() : null);
		keepTime_ = other.keepTime_;
		iCustomShowUiPb_ = ((other.iCustomShowUiPb_ != null) ? other.iCustomShowUiPb_.Clone() : null);
		startAkEvent_ = other.startAkEvent_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionWithSpineLoadingPb Clone()
	{
		return new TransitionWithSpineLoadingPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearKeepTime()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearStartAkEvent()
	{
		startAkEvent_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TransitionWithSpineLoadingPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TransitionWithSpineLoadingPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ICustomScreenTypeBasePb, other.ICustomScreenTypeBasePb))
		{
			return false;
		}
		if (!object.Equals(FadeBackgroundFadeInEffectPb, other.FadeBackgroundFadeInEffectPb))
		{
			return false;
		}
		if (!object.Equals(FadeBackgroundFadeOutEffectPb, other.FadeBackgroundFadeOutEffectPb))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(KeepTime, other.KeepTime))
		{
			return false;
		}
		if (!object.Equals(ICustomShowUiPb, other.ICustomShowUiPb))
		{
			return false;
		}
		if (StartAkEvent != other.StartAkEvent)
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
		if (iCustomScreenTypeBasePb_ != null)
		{
			num ^= ICustomScreenTypeBasePb.GetHashCode();
		}
		if (fadeBackgroundFadeInEffectPb_ != null)
		{
			num ^= FadeBackgroundFadeInEffectPb.GetHashCode();
		}
		if (fadeBackgroundFadeOutEffectPb_ != null)
		{
			num ^= FadeBackgroundFadeOutEffectPb.GetHashCode();
		}
		if (HasKeepTime)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(KeepTime);
		}
		if (iCustomShowUiPb_ != null)
		{
			num ^= ICustomShowUiPb.GetHashCode();
		}
		if (HasStartAkEvent)
		{
			num ^= StartAkEvent.GetHashCode();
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
		if (iCustomScreenTypeBasePb_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)ICustomScreenTypeBasePb);
		}
		if (fadeBackgroundFadeInEffectPb_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)FadeBackgroundFadeInEffectPb);
		}
		if (fadeBackgroundFadeOutEffectPb_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)FadeBackgroundFadeOutEffectPb);
		}
		if (HasKeepTime)
		{
			output.WriteRawTag((byte)37);
			output.WriteFloat(KeepTime);
		}
		if (iCustomShowUiPb_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)ICustomShowUiPb);
		}
		if (HasStartAkEvent)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(StartAkEvent);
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
		if (iCustomScreenTypeBasePb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ICustomScreenTypeBasePb);
		}
		if (fadeBackgroundFadeInEffectPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FadeBackgroundFadeInEffectPb);
		}
		if (fadeBackgroundFadeOutEffectPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FadeBackgroundFadeOutEffectPb);
		}
		if (HasKeepTime)
		{
			num += 5;
		}
		if (iCustomShowUiPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ICustomShowUiPb);
		}
		if (HasStartAkEvent)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StartAkEvent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TransitionWithSpineLoadingPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.iCustomScreenTypeBasePb_ != null)
		{
			if (iCustomScreenTypeBasePb_ == null)
			{
				ICustomScreenTypeBasePb = new ICustomScreenTypeBasePb();
			}
			ICustomScreenTypeBasePb.MergeFrom(other.ICustomScreenTypeBasePb);
		}
		if (other.fadeBackgroundFadeInEffectPb_ != null)
		{
			if (fadeBackgroundFadeInEffectPb_ == null)
			{
				FadeBackgroundFadeInEffectPb = new FadeBackgroundFadeInEffectPb();
			}
			FadeBackgroundFadeInEffectPb.MergeFrom(other.FadeBackgroundFadeInEffectPb);
		}
		if (other.fadeBackgroundFadeOutEffectPb_ != null)
		{
			if (fadeBackgroundFadeOutEffectPb_ == null)
			{
				FadeBackgroundFadeOutEffectPb = new FadeBackgroundFadeOutEffectPb();
			}
			FadeBackgroundFadeOutEffectPb.MergeFrom(other.FadeBackgroundFadeOutEffectPb);
		}
		if (other.HasKeepTime)
		{
			KeepTime = other.KeepTime;
		}
		if (other.iCustomShowUiPb_ != null)
		{
			if (iCustomShowUiPb_ == null)
			{
				ICustomShowUiPb = new ICustomShowUiPb();
			}
			ICustomShowUiPb.MergeFrom(other.ICustomShowUiPb);
		}
		if (other.HasStartAkEvent)
		{
			StartAkEvent = other.StartAkEvent;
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
				if (iCustomScreenTypeBasePb_ == null)
				{
					ICustomScreenTypeBasePb = new ICustomScreenTypeBasePb();
				}
				input.ReadMessage((IMessage)(object)ICustomScreenTypeBasePb);
				break;
			case 18u:
				if (fadeBackgroundFadeInEffectPb_ == null)
				{
					FadeBackgroundFadeInEffectPb = new FadeBackgroundFadeInEffectPb();
				}
				input.ReadMessage((IMessage)(object)FadeBackgroundFadeInEffectPb);
				break;
			case 26u:
				if (fadeBackgroundFadeOutEffectPb_ == null)
				{
					FadeBackgroundFadeOutEffectPb = new FadeBackgroundFadeOutEffectPb();
				}
				input.ReadMessage((IMessage)(object)FadeBackgroundFadeOutEffectPb);
				break;
			case 37u:
				KeepTime = input.ReadFloat();
				break;
			case 42u:
				if (iCustomShowUiPb_ == null)
				{
					ICustomShowUiPb = new ICustomShowUiPb();
				}
				input.ReadMessage((IMessage)(object)ICustomShowUiPb);
				break;
			case 50u:
				StartAkEvent = input.ReadString();
				break;
			}
		}
	}
}
