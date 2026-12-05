using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomInteractionInfoUpdateNotify)]
public sealed class PhantomInteractionInfoUpdateNotify : IMessage<PhantomInteractionInfoUpdateNotify>, IMessage, IEquatable<PhantomInteractionInfoUpdateNotify>, IDeepCloneable<PhantomInteractionInfoUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockIllustratedPhantomFieldNumber = 15;

	private UnlockIllustratedPhantom unlockIllustratedPhantom_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public UnlockIllustratedPhantom UnlockIllustratedPhantom
	{
		get
		{
			return unlockIllustratedPhantom_;
		}
		set
		{
			unlockIllustratedPhantom_ = value;
		}
	}

	public static PhantomInteractionInfoUpdateNotify Create()
	{
		return new PhantomInteractionInfoUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomInteractionInfoUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomInteractionInfoUpdateNotify(PhantomInteractionInfoUpdateNotify other)
		: this()
	{
		unlockIllustratedPhantom_ = ((other.unlockIllustratedPhantom_ != null) ? other.unlockIllustratedPhantom_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomInteractionInfoUpdateNotify Clone()
	{
		return new PhantomInteractionInfoUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomInteractionInfoUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomInteractionInfoUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(UnlockIllustratedPhantom, other.UnlockIllustratedPhantom))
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
		if (unlockIllustratedPhantom_ != null)
		{
			num ^= UnlockIllustratedPhantom.GetHashCode();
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
		if (unlockIllustratedPhantom_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)UnlockIllustratedPhantom);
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
		if (unlockIllustratedPhantom_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UnlockIllustratedPhantom);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomInteractionInfoUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.unlockIllustratedPhantom_ != null)
		{
			if (unlockIllustratedPhantom_ == null)
			{
				UnlockIllustratedPhantom = new UnlockIllustratedPhantom();
			}
			UnlockIllustratedPhantom.MergeFrom(other.UnlockIllustratedPhantom);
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
			if (unlockIllustratedPhantom_ == null)
			{
				UnlockIllustratedPhantom = new UnlockIllustratedPhantom();
			}
			input.ReadMessage((IMessage)(object)UnlockIllustratedPhantom);
		}
	}
}
