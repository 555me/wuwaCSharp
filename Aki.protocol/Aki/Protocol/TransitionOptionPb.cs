using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TransitionOptionPb : IMessage<TransitionOptionPb>, IMessage, IEquatable<TransitionOptionPb>, IDeepCloneable<TransitionOptionPb>, IBufferMessage
{
	public enum OptionOneofCase
	{
		None = 0,
		TransitionMp4 = 2,
		TransitionFlow = 3,
		TransitionInSeamless = 4,
		FadeInScreenShowType = 5,
		TransitionWithCharacterDisplay = 6,
		TransitionWithCustomLoading = 7,
		TransitionWithSpineLoadingPb = 8,
		TransitionWithSpecialCustomLoadingPb = 9,
		PlayFlowPb = 10
	}

	private UnknownFieldSet _unknownFields;

	public const int TransitionTypeFieldNumber = 1;

	private TransitionType transitionType_;

	public const int TransitionMp4FieldNumber = 2;

	public const int TransitionFlowFieldNumber = 3;

	public const int TransitionInSeamlessFieldNumber = 4;

	public const int FadeInScreenShowTypeFieldNumber = 5;

	public const int TransitionWithCharacterDisplayFieldNumber = 6;

	public const int TransitionWithCustomLoadingFieldNumber = 7;

	public const int TransitionWithSpineLoadingPbFieldNumber = 8;

	public const int TransitionWithSpecialCustomLoadingPbFieldNumber = 9;

	public const int PlayFlowPbFieldNumber = 10;

	private object option_;

	private OptionOneofCase optionCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionType TransitionType
	{
		get
		{
			return transitionType_;
		}
		set
		{
			transitionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionMp4Pb TransitionMp4
	{
		get
		{
			if (optionCase_ != OptionOneofCase.TransitionMp4)
			{
				return null;
			}
			return (TransitionMp4Pb)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = ((value != null) ? OptionOneofCase.TransitionMp4 : OptionOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionFlowPb TransitionFlow
	{
		get
		{
			if (optionCase_ != OptionOneofCase.TransitionFlow)
			{
				return null;
			}
			return (TransitionFlowPb)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = ((value != null) ? OptionOneofCase.TransitionFlow : OptionOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionInSeamlessPb TransitionInSeamless
	{
		get
		{
			if (optionCase_ != OptionOneofCase.TransitionInSeamless)
			{
				return null;
			}
			return (TransitionInSeamlessPb)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = ((value != null) ? OptionOneofCase.TransitionInSeamless : OptionOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FadeInScreenShowType
	{
		get
		{
			if (!HasFadeInScreenShowType)
			{
				return 0;
			}
			return (int)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = OptionOneofCase.FadeInScreenShowType;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFadeInScreenShowType => optionCase_ == OptionOneofCase.FadeInScreenShowType;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionWithCharacterDisplayPb TransitionWithCharacterDisplay
	{
		get
		{
			if (optionCase_ != OptionOneofCase.TransitionWithCharacterDisplay)
			{
				return null;
			}
			return (TransitionWithCharacterDisplayPb)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = ((value != null) ? OptionOneofCase.TransitionWithCharacterDisplay : OptionOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionWithCustomLoadingPb TransitionWithCustomLoading
	{
		get
		{
			if (optionCase_ != OptionOneofCase.TransitionWithCustomLoading)
			{
				return null;
			}
			return (TransitionWithCustomLoadingPb)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = ((value != null) ? OptionOneofCase.TransitionWithCustomLoading : OptionOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionWithSpineLoadingPb TransitionWithSpineLoadingPb
	{
		get
		{
			if (optionCase_ != OptionOneofCase.TransitionWithSpineLoadingPb)
			{
				return null;
			}
			return (TransitionWithSpineLoadingPb)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = ((value != null) ? OptionOneofCase.TransitionWithSpineLoadingPb : OptionOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionWithSpecialCustomLoadingPb TransitionWithSpecialCustomLoadingPb
	{
		get
		{
			if (optionCase_ != OptionOneofCase.TransitionWithSpecialCustomLoadingPb)
			{
				return null;
			}
			return (TransitionWithSpecialCustomLoadingPb)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = ((value != null) ? OptionOneofCase.TransitionWithSpecialCustomLoadingPb : OptionOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionPlayFlowPb PlayFlowPb
	{
		get
		{
			if (optionCase_ != OptionOneofCase.PlayFlowPb)
			{
				return null;
			}
			return (TransitionPlayFlowPb)option_;
		}
		set
		{
			option_ = value;
			optionCase_ = ((value != null) ? OptionOneofCase.PlayFlowPb : OptionOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OptionOneofCase OptionCase => optionCase_;

	public static TransitionOptionPb Create()
	{
		return new TransitionOptionPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionOptionPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionOptionPb(TransitionOptionPb other)
		: this()
	{
		transitionType_ = other.transitionType_;
		switch (other.OptionCase)
		{
		case OptionOneofCase.TransitionMp4:
			TransitionMp4 = other.TransitionMp4.Clone();
			break;
		case OptionOneofCase.TransitionFlow:
			TransitionFlow = other.TransitionFlow.Clone();
			break;
		case OptionOneofCase.TransitionInSeamless:
			TransitionInSeamless = other.TransitionInSeamless.Clone();
			break;
		case OptionOneofCase.FadeInScreenShowType:
			FadeInScreenShowType = other.FadeInScreenShowType;
			break;
		case OptionOneofCase.TransitionWithCharacterDisplay:
			TransitionWithCharacterDisplay = other.TransitionWithCharacterDisplay.Clone();
			break;
		case OptionOneofCase.TransitionWithCustomLoading:
			TransitionWithCustomLoading = other.TransitionWithCustomLoading.Clone();
			break;
		case OptionOneofCase.TransitionWithSpineLoadingPb:
			TransitionWithSpineLoadingPb = other.TransitionWithSpineLoadingPb.Clone();
			break;
		case OptionOneofCase.TransitionWithSpecialCustomLoadingPb:
			TransitionWithSpecialCustomLoadingPb = other.TransitionWithSpecialCustomLoadingPb.Clone();
			break;
		case OptionOneofCase.PlayFlowPb:
			PlayFlowPb = other.PlayFlowPb.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionOptionPb Clone()
	{
		return new TransitionOptionPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFadeInScreenShowType()
	{
		if (HasFadeInScreenShowType)
		{
			ClearOption();
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOption()
	{
		optionCase_ = OptionOneofCase.None;
		option_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TransitionOptionPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TransitionOptionPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TransitionType != other.TransitionType)
		{
			return false;
		}
		if (!object.Equals(TransitionMp4, other.TransitionMp4))
		{
			return false;
		}
		if (!object.Equals(TransitionFlow, other.TransitionFlow))
		{
			return false;
		}
		if (!object.Equals(TransitionInSeamless, other.TransitionInSeamless))
		{
			return false;
		}
		if (FadeInScreenShowType != other.FadeInScreenShowType)
		{
			return false;
		}
		if (!object.Equals(TransitionWithCharacterDisplay, other.TransitionWithCharacterDisplay))
		{
			return false;
		}
		if (!object.Equals(TransitionWithCustomLoading, other.TransitionWithCustomLoading))
		{
			return false;
		}
		if (!object.Equals(TransitionWithSpineLoadingPb, other.TransitionWithSpineLoadingPb))
		{
			return false;
		}
		if (!object.Equals(TransitionWithSpecialCustomLoadingPb, other.TransitionWithSpecialCustomLoadingPb))
		{
			return false;
		}
		if (!object.Equals(PlayFlowPb, other.PlayFlowPb))
		{
			return false;
		}
		if (OptionCase != other.OptionCase)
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
		if (TransitionType != TransitionType.Empty)
		{
			num ^= TransitionType.GetHashCode();
		}
		if (optionCase_ == OptionOneofCase.TransitionMp4)
		{
			num ^= TransitionMp4.GetHashCode();
		}
		if (optionCase_ == OptionOneofCase.TransitionFlow)
		{
			num ^= TransitionFlow.GetHashCode();
		}
		if (optionCase_ == OptionOneofCase.TransitionInSeamless)
		{
			num ^= TransitionInSeamless.GetHashCode();
		}
		if (HasFadeInScreenShowType)
		{
			num ^= FadeInScreenShowType.GetHashCode();
		}
		if (optionCase_ == OptionOneofCase.TransitionWithCharacterDisplay)
		{
			num ^= TransitionWithCharacterDisplay.GetHashCode();
		}
		if (optionCase_ == OptionOneofCase.TransitionWithCustomLoading)
		{
			num ^= TransitionWithCustomLoading.GetHashCode();
		}
		if (optionCase_ == OptionOneofCase.TransitionWithSpineLoadingPb)
		{
			num ^= TransitionWithSpineLoadingPb.GetHashCode();
		}
		if (optionCase_ == OptionOneofCase.TransitionWithSpecialCustomLoadingPb)
		{
			num ^= TransitionWithSpecialCustomLoadingPb.GetHashCode();
		}
		if (optionCase_ == OptionOneofCase.PlayFlowPb)
		{
			num ^= PlayFlowPb.GetHashCode();
		}
		num ^= (int)optionCase_;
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
		if (TransitionType != TransitionType.Empty)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)TransitionType);
		}
		if (optionCase_ == OptionOneofCase.TransitionMp4)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)TransitionMp4);
		}
		if (optionCase_ == OptionOneofCase.TransitionFlow)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)TransitionFlow);
		}
		if (optionCase_ == OptionOneofCase.TransitionInSeamless)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)TransitionInSeamless);
		}
		if (HasFadeInScreenShowType)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(FadeInScreenShowType);
		}
		if (optionCase_ == OptionOneofCase.TransitionWithCharacterDisplay)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)TransitionWithCharacterDisplay);
		}
		if (optionCase_ == OptionOneofCase.TransitionWithCustomLoading)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)TransitionWithCustomLoading);
		}
		if (optionCase_ == OptionOneofCase.TransitionWithSpineLoadingPb)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)TransitionWithSpineLoadingPb);
		}
		if (optionCase_ == OptionOneofCase.TransitionWithSpecialCustomLoadingPb)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)TransitionWithSpecialCustomLoadingPb);
		}
		if (optionCase_ == OptionOneofCase.PlayFlowPb)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)PlayFlowPb);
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
		if (TransitionType != TransitionType.Empty)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TransitionType);
		}
		if (optionCase_ == OptionOneofCase.TransitionMp4)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransitionMp4);
		}
		if (optionCase_ == OptionOneofCase.TransitionFlow)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransitionFlow);
		}
		if (optionCase_ == OptionOneofCase.TransitionInSeamless)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransitionInSeamless);
		}
		if (HasFadeInScreenShowType)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FadeInScreenShowType);
		}
		if (optionCase_ == OptionOneofCase.TransitionWithCharacterDisplay)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransitionWithCharacterDisplay);
		}
		if (optionCase_ == OptionOneofCase.TransitionWithCustomLoading)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransitionWithCustomLoading);
		}
		if (optionCase_ == OptionOneofCase.TransitionWithSpineLoadingPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransitionWithSpineLoadingPb);
		}
		if (optionCase_ == OptionOneofCase.TransitionWithSpecialCustomLoadingPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TransitionWithSpecialCustomLoadingPb);
		}
		if (optionCase_ == OptionOneofCase.PlayFlowPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PlayFlowPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TransitionOptionPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TransitionType != TransitionType.Empty)
		{
			TransitionType = other.TransitionType;
		}
		switch (other.OptionCase)
		{
		case OptionOneofCase.TransitionMp4:
			if (TransitionMp4 == null)
			{
				TransitionMp4 = new TransitionMp4Pb();
			}
			TransitionMp4.MergeFrom(other.TransitionMp4);
			break;
		case OptionOneofCase.TransitionFlow:
			if (TransitionFlow == null)
			{
				TransitionFlow = new TransitionFlowPb();
			}
			TransitionFlow.MergeFrom(other.TransitionFlow);
			break;
		case OptionOneofCase.TransitionInSeamless:
			if (TransitionInSeamless == null)
			{
				TransitionInSeamless = new TransitionInSeamlessPb();
			}
			TransitionInSeamless.MergeFrom(other.TransitionInSeamless);
			break;
		case OptionOneofCase.FadeInScreenShowType:
			FadeInScreenShowType = other.FadeInScreenShowType;
			break;
		case OptionOneofCase.TransitionWithCharacterDisplay:
			if (TransitionWithCharacterDisplay == null)
			{
				TransitionWithCharacterDisplay = new TransitionWithCharacterDisplayPb();
			}
			TransitionWithCharacterDisplay.MergeFrom(other.TransitionWithCharacterDisplay);
			break;
		case OptionOneofCase.TransitionWithCustomLoading:
			if (TransitionWithCustomLoading == null)
			{
				TransitionWithCustomLoading = new TransitionWithCustomLoadingPb();
			}
			TransitionWithCustomLoading.MergeFrom(other.TransitionWithCustomLoading);
			break;
		case OptionOneofCase.TransitionWithSpineLoadingPb:
			if (TransitionWithSpineLoadingPb == null)
			{
				TransitionWithSpineLoadingPb = new TransitionWithSpineLoadingPb();
			}
			TransitionWithSpineLoadingPb.MergeFrom(other.TransitionWithSpineLoadingPb);
			break;
		case OptionOneofCase.TransitionWithSpecialCustomLoadingPb:
			if (TransitionWithSpecialCustomLoadingPb == null)
			{
				TransitionWithSpecialCustomLoadingPb = new TransitionWithSpecialCustomLoadingPb();
			}
			TransitionWithSpecialCustomLoadingPb.MergeFrom(other.TransitionWithSpecialCustomLoadingPb);
			break;
		case OptionOneofCase.PlayFlowPb:
			if (PlayFlowPb == null)
			{
				PlayFlowPb = new TransitionPlayFlowPb();
			}
			PlayFlowPb.MergeFrom(other.PlayFlowPb);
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
			case 8u:
				TransitionType = (TransitionType)input.ReadEnum();
				break;
			case 18u:
			{
				TransitionMp4Pb transitionMp4Pb = new TransitionMp4Pb();
				if (optionCase_ == OptionOneofCase.TransitionMp4)
				{
					transitionMp4Pb.MergeFrom(TransitionMp4);
				}
				input.ReadMessage((IMessage)(object)transitionMp4Pb);
				TransitionMp4 = transitionMp4Pb;
				break;
			}
			case 26u:
			{
				TransitionFlowPb transitionFlowPb = new TransitionFlowPb();
				if (optionCase_ == OptionOneofCase.TransitionFlow)
				{
					transitionFlowPb.MergeFrom(TransitionFlow);
				}
				input.ReadMessage((IMessage)(object)transitionFlowPb);
				TransitionFlow = transitionFlowPb;
				break;
			}
			case 34u:
			{
				TransitionInSeamlessPb transitionInSeamlessPb = new TransitionInSeamlessPb();
				if (optionCase_ == OptionOneofCase.TransitionInSeamless)
				{
					transitionInSeamlessPb.MergeFrom(TransitionInSeamless);
				}
				input.ReadMessage((IMessage)(object)transitionInSeamlessPb);
				TransitionInSeamless = transitionInSeamlessPb;
				break;
			}
			case 40u:
				FadeInScreenShowType = input.ReadInt32();
				break;
			case 50u:
			{
				TransitionWithCharacterDisplayPb transitionWithCharacterDisplayPb = new TransitionWithCharacterDisplayPb();
				if (optionCase_ == OptionOneofCase.TransitionWithCharacterDisplay)
				{
					transitionWithCharacterDisplayPb.MergeFrom(TransitionWithCharacterDisplay);
				}
				input.ReadMessage((IMessage)(object)transitionWithCharacterDisplayPb);
				TransitionWithCharacterDisplay = transitionWithCharacterDisplayPb;
				break;
			}
			case 58u:
			{
				TransitionWithCustomLoadingPb transitionWithCustomLoadingPb = new TransitionWithCustomLoadingPb();
				if (optionCase_ == OptionOneofCase.TransitionWithCustomLoading)
				{
					transitionWithCustomLoadingPb.MergeFrom(TransitionWithCustomLoading);
				}
				input.ReadMessage((IMessage)(object)transitionWithCustomLoadingPb);
				TransitionWithCustomLoading = transitionWithCustomLoadingPb;
				break;
			}
			case 66u:
			{
				TransitionWithSpineLoadingPb transitionWithSpineLoadingPb = new TransitionWithSpineLoadingPb();
				if (optionCase_ == OptionOneofCase.TransitionWithSpineLoadingPb)
				{
					transitionWithSpineLoadingPb.MergeFrom(TransitionWithSpineLoadingPb);
				}
				input.ReadMessage((IMessage)(object)transitionWithSpineLoadingPb);
				TransitionWithSpineLoadingPb = transitionWithSpineLoadingPb;
				break;
			}
			case 74u:
			{
				TransitionWithSpecialCustomLoadingPb transitionWithSpecialCustomLoadingPb = new TransitionWithSpecialCustomLoadingPb();
				if (optionCase_ == OptionOneofCase.TransitionWithSpecialCustomLoadingPb)
				{
					transitionWithSpecialCustomLoadingPb.MergeFrom(TransitionWithSpecialCustomLoadingPb);
				}
				input.ReadMessage((IMessage)(object)transitionWithSpecialCustomLoadingPb);
				TransitionWithSpecialCustomLoadingPb = transitionWithSpecialCustomLoadingPb;
				break;
			}
			case 82u:
			{
				TransitionPlayFlowPb transitionPlayFlowPb = new TransitionPlayFlowPb();
				if (optionCase_ == OptionOneofCase.PlayFlowPb)
				{
					transitionPlayFlowPb.MergeFrom(PlayFlowPb);
				}
				input.ReadMessage((IMessage)(object)transitionPlayFlowPb);
				PlayFlowPb = transitionPlayFlowPb;
				break;
			}
			}
		}
	}
}
