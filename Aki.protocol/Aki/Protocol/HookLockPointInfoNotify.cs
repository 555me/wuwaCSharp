using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HookLockPointInfoNotify)]
public sealed class HookLockPointInfoNotify : IMessage<HookLockPointInfoNotify>, IMessage, IEquatable<HookLockPointInfoNotify>, IDeepCloneable<HookLockPointInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int HookLockPointEntityIdFieldNumber = 15;

	private long hookLockPointEntityId_;

	public const int IsDisabledFieldNumber = 11;

	private bool isDisabled_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HookLockPointEntityId
	{
		get
		{
			return hookLockPointEntityId_;
		}
		set
		{
			hookLockPointEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsDisabled
	{
		get
		{
			return isDisabled_;
		}
		set
		{
			isDisabled_ = value;
		}
	}

	public static HookLockPointInfoNotify Create()
	{
		return new HookLockPointInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HookLockPointInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HookLockPointInfoNotify(HookLockPointInfoNotify other)
		: this()
	{
		hookLockPointEntityId_ = other.hookLockPointEntityId_;
		isDisabled_ = other.isDisabled_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HookLockPointInfoNotify Clone()
	{
		return new HookLockPointInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HookLockPointInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HookLockPointInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (HookLockPointEntityId != other.HookLockPointEntityId)
		{
			return false;
		}
		if (IsDisabled != other.IsDisabled)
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
		if (HookLockPointEntityId != 0L)
		{
			num ^= HookLockPointEntityId.GetHashCode();
		}
		if (IsDisabled)
		{
			num ^= IsDisabled.GetHashCode();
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
		if (IsDisabled)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsDisabled);
		}
		if (HookLockPointEntityId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(HookLockPointEntityId);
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
		if (HookLockPointEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HookLockPointEntityId);
		}
		if (IsDisabled)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HookLockPointInfoNotify other)
	{
		if (other != null)
		{
			if (other.HookLockPointEntityId != 0L)
			{
				HookLockPointEntityId = other.HookLockPointEntityId;
			}
			if (other.IsDisabled)
			{
				IsDisabled = other.IsDisabled;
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
			case 88u:
				IsDisabled = input.ReadBool();
				break;
			case 120u:
				HookLockPointEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
