using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BeforeHitPush)]
public sealed class BeforeHitPush : IMessage<BeforeHitPush>, IMessage, IEquatable<BeforeHitPush>, IDeepCloneable<BeforeHitPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BeforeHitInformationFieldNumber = 15;

	private BeforeHitInformation beforeHitInformation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeforeHitInformation BeforeHitInformation
	{
		get
		{
			return beforeHitInformation_;
		}
		set
		{
			beforeHitInformation_ = value;
		}
	}

	public static BeforeHitPush Create()
	{
		return new BeforeHitPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeforeHitPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeforeHitPush(BeforeHitPush other)
		: this()
	{
		beforeHitInformation_ = ((other.beforeHitInformation_ != null) ? other.beforeHitInformation_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeforeHitPush Clone()
	{
		return new BeforeHitPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BeforeHitPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BeforeHitPush other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(BeforeHitInformation, other.BeforeHitInformation))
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
		if (beforeHitInformation_ != null)
		{
			num ^= BeforeHitInformation.GetHashCode();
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
		if (beforeHitInformation_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)BeforeHitInformation);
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
		if (beforeHitInformation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BeforeHitInformation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BeforeHitPush other)
	{
		if (other == null)
		{
			return;
		}
		if (other.beforeHitInformation_ != null)
		{
			if (beforeHitInformation_ == null)
			{
				BeforeHitInformation = new BeforeHitInformation();
			}
			BeforeHitInformation.MergeFrom(other.BeforeHitInformation);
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
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (beforeHitInformation_ == null)
			{
				BeforeHitInformation = new BeforeHitInformation();
			}
			input.ReadMessage((IMessage)(object)BeforeHitInformation);
		}
	}
}
