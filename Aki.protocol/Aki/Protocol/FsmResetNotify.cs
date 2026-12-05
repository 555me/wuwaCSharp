using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FsmResetNotify)]
public sealed class FsmResetNotify : IMessage<FsmResetNotify>, IMessage, IEquatable<FsmResetNotify>, IDeepCloneable<FsmResetNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityFsmComponentPbFieldNumber = 14;

	private EntityFsmComponentPb entityFsmComponentPb_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityFsmComponentPb EntityFsmComponentPb
	{
		get
		{
			return entityFsmComponentPb_;
		}
		set
		{
			entityFsmComponentPb_ = value;
		}
	}

	public static FsmResetNotify Create()
	{
		return new FsmResetNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmResetNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmResetNotify(FsmResetNotify other)
		: this()
	{
		entityFsmComponentPb_ = ((other.entityFsmComponentPb_ != null) ? other.entityFsmComponentPb_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmResetNotify Clone()
	{
		return new FsmResetNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FsmResetNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FsmResetNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(EntityFsmComponentPb, other.EntityFsmComponentPb))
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
		if (entityFsmComponentPb_ != null)
		{
			num ^= EntityFsmComponentPb.GetHashCode();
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
		if (entityFsmComponentPb_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)EntityFsmComponentPb);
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
		if (entityFsmComponentPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityFsmComponentPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FsmResetNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.entityFsmComponentPb_ != null)
		{
			if (entityFsmComponentPb_ == null)
			{
				EntityFsmComponentPb = new EntityFsmComponentPb();
			}
			EntityFsmComponentPb.MergeFrom(other.EntityFsmComponentPb);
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
			if (num != 114)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (entityFsmComponentPb_ == null)
			{
				EntityFsmComponentPb = new EntityFsmComponentPb();
			}
			input.ReadMessage((IMessage)(object)EntityFsmComponentPb);
		}
	}
}
