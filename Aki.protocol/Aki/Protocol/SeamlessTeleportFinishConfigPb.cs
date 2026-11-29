using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SeamlessTeleportFinishConfigPb : IMessage<SeamlessTeleportFinishConfigPb>, IMessage, IEquatable<SeamlessTeleportFinishConfigPb>, IDeepCloneable<SeamlessTeleportFinishConfigPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsNotStopScreenEffectFieldNumber = 1;

	private bool isNotStopScreenEffect_;

	public const int EffectExtraStateFieldNumber = 2;

	private int effectExtraState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNotStopScreenEffect
	{
		get
		{
			return isNotStopScreenEffect_;
		}
		set
		{
			isNotStopScreenEffect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EffectExtraState
	{
		get
		{
			return effectExtraState_;
		}
		set
		{
			effectExtraState_ = value;
		}
	}

	public static SeamlessTeleportFinishConfigPb Create()
	{
		return new SeamlessTeleportFinishConfigPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SeamlessTeleportFinishConfigPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SeamlessTeleportFinishConfigPb(SeamlessTeleportFinishConfigPb other)
		: this()
	{
		isNotStopScreenEffect_ = other.isNotStopScreenEffect_;
		effectExtraState_ = other.effectExtraState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SeamlessTeleportFinishConfigPb Clone()
	{
		return new SeamlessTeleportFinishConfigPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SeamlessTeleportFinishConfigPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SeamlessTeleportFinishConfigPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsNotStopScreenEffect != other.IsNotStopScreenEffect)
		{
			return false;
		}
		if (EffectExtraState != other.EffectExtraState)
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
		if (IsNotStopScreenEffect)
		{
			num ^= IsNotStopScreenEffect.GetHashCode();
		}
		if (EffectExtraState != 0)
		{
			num ^= EffectExtraState.GetHashCode();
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
		if (IsNotStopScreenEffect)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsNotStopScreenEffect);
		}
		if (EffectExtraState != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(EffectExtraState);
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
		if (IsNotStopScreenEffect)
		{
			num += 2;
		}
		if (EffectExtraState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectExtraState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SeamlessTeleportFinishConfigPb other)
	{
		if (other != null)
		{
			if (other.IsNotStopScreenEffect)
			{
				IsNotStopScreenEffect = other.IsNotStopScreenEffect;
			}
			if (other.EffectExtraState != 0)
			{
				EffectExtraState = other.EffectExtraState;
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
				IsNotStopScreenEffect = input.ReadBool();
				break;
			case 16u:
				EffectExtraState = input.ReadInt32();
				break;
			}
		}
	}
}
