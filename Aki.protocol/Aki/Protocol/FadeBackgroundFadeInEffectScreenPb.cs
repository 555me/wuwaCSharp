using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FadeBackgroundFadeInEffectScreenPb : IMessage<FadeBackgroundFadeInEffectScreenPb>, IMessage, IEquatable<FadeBackgroundFadeInEffectScreenPb>, IDeepCloneable<FadeBackgroundFadeInEffectScreenPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ScreenEffectFieldNumber = 1;

	private string screenEffect_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ScreenEffect
	{
		get
		{
			return screenEffect_;
		}
		set
		{
			screenEffect_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static FadeBackgroundFadeInEffectScreenPb Create()
	{
		return new FadeBackgroundFadeInEffectScreenPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeInEffectScreenPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeInEffectScreenPb(FadeBackgroundFadeInEffectScreenPb other)
		: this()
	{
		screenEffect_ = other.screenEffect_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FadeBackgroundFadeInEffectScreenPb Clone()
	{
		return new FadeBackgroundFadeInEffectScreenPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FadeBackgroundFadeInEffectScreenPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FadeBackgroundFadeInEffectScreenPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ScreenEffect != other.ScreenEffect)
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
		if (ScreenEffect.Length != 0)
		{
			num ^= ScreenEffect.GetHashCode();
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
		if (ScreenEffect.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(ScreenEffect);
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
		if (ScreenEffect.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ScreenEffect);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FadeBackgroundFadeInEffectScreenPb other)
	{
		if (other != null)
		{
			if (other.ScreenEffect.Length != 0)
			{
				ScreenEffect = other.ScreenEffect;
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				ScreenEffect = input.ReadString();
			}
		}
	}
}
