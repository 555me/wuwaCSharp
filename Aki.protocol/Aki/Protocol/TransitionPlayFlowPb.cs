using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TransitionPlayFlowPb : IMessage<TransitionPlayFlowPb>, IMessage, IEquatable<TransitionPlayFlowPb>, IDeepCloneable<TransitionPlayFlowPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActionParamPbFieldNumber = 1;

	private TransitionPlayFlowActionParamPb actionParamPb_;

	public const int FadeBackgroundFadeInEffectPbFieldNumber = 2;

	private FadeBackgroundFadeInEffectPb fadeBackgroundFadeInEffectPb_;

	public const int FadeBackgroundFadeOutEffectPbFieldNumber = 3;

	private FadeBackgroundFadeOutEffectPb fadeBackgroundFadeOutEffectPb_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionPlayFlowActionParamPb ActionParamPb
	{
		get
		{
			return actionParamPb_;
		}
		set
		{
			actionParamPb_ = value;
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

	public static TransitionPlayFlowPb Create()
	{
		return new TransitionPlayFlowPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionPlayFlowPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionPlayFlowPb(TransitionPlayFlowPb other)
		: this()
	{
		actionParamPb_ = ((other.actionParamPb_ != null) ? other.actionParamPb_.Clone() : null);
		fadeBackgroundFadeInEffectPb_ = ((other.fadeBackgroundFadeInEffectPb_ != null) ? other.fadeBackgroundFadeInEffectPb_.Clone() : null);
		fadeBackgroundFadeOutEffectPb_ = ((other.fadeBackgroundFadeOutEffectPb_ != null) ? other.fadeBackgroundFadeOutEffectPb_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionPlayFlowPb Clone()
	{
		return new TransitionPlayFlowPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TransitionPlayFlowPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TransitionPlayFlowPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ActionParamPb, other.ActionParamPb))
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (actionParamPb_ != null)
		{
			num ^= ActionParamPb.GetHashCode();
		}
		if (fadeBackgroundFadeInEffectPb_ != null)
		{
			num ^= FadeBackgroundFadeInEffectPb.GetHashCode();
		}
		if (fadeBackgroundFadeOutEffectPb_ != null)
		{
			num ^= FadeBackgroundFadeOutEffectPb.GetHashCode();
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
		if (actionParamPb_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)ActionParamPb);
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
		if (actionParamPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ActionParamPb);
		}
		if (fadeBackgroundFadeInEffectPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FadeBackgroundFadeInEffectPb);
		}
		if (fadeBackgroundFadeOutEffectPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FadeBackgroundFadeOutEffectPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TransitionPlayFlowPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.actionParamPb_ != null)
		{
			if (actionParamPb_ == null)
			{
				ActionParamPb = new TransitionPlayFlowActionParamPb();
			}
			ActionParamPb.MergeFrom(other.ActionParamPb);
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
				if (actionParamPb_ == null)
				{
					ActionParamPb = new TransitionPlayFlowActionParamPb();
				}
				input.ReadMessage((IMessage)(object)ActionParamPb);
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
			}
		}
	}
}
