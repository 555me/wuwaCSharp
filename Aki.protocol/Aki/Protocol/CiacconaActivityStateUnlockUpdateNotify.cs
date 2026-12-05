using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CiacconaActivityStateUnlockUpdateNotify)]
public sealed class CiacconaActivityStateUnlockUpdateNotify : IMessage<CiacconaActivityStateUnlockUpdateNotify>, IMessage, IEquatable<CiacconaActivityStateUnlockUpdateNotify>, IDeepCloneable<CiacconaActivityStateUnlockUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 11;

	private int activityId_;

	public const int State1UnlockFieldNumber = 2;

	private bool state1Unlock_;

	public const int State2UnlockFieldNumber = 14;

	private bool state2Unlock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool State1Unlock
	{
		get
		{
			return state1Unlock_;
		}
		set
		{
			state1Unlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool State2Unlock
	{
		get
		{
			return state2Unlock_;
		}
		set
		{
			state2Unlock_ = value;
		}
	}

	public static CiacconaActivityStateUnlockUpdateNotify Create()
	{
		return new CiacconaActivityStateUnlockUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaActivityStateUnlockUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaActivityStateUnlockUpdateNotify(CiacconaActivityStateUnlockUpdateNotify other)
		: this()
	{
		activityId_ = other.activityId_;
		state1Unlock_ = other.state1Unlock_;
		state2Unlock_ = other.state2Unlock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaActivityStateUnlockUpdateNotify Clone()
	{
		return new CiacconaActivityStateUnlockUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CiacconaActivityStateUnlockUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CiacconaActivityStateUnlockUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (State1Unlock != other.State1Unlock)
		{
			return false;
		}
		if (State2Unlock != other.State2Unlock)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (State1Unlock)
		{
			num ^= State1Unlock.GetHashCode();
		}
		if (State2Unlock)
		{
			num ^= State2Unlock.GetHashCode();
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
		if (State1Unlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(State1Unlock);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(ActivityId);
		}
		if (State2Unlock)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(State2Unlock);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (State1Unlock)
		{
			num += 2;
		}
		if (State2Unlock)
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
	public void MergeFrom(CiacconaActivityStateUnlockUpdateNotify other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.State1Unlock)
			{
				State1Unlock = other.State1Unlock;
			}
			if (other.State2Unlock)
			{
				State2Unlock = other.State2Unlock;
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
			case 16u:
				State1Unlock = input.ReadBool();
				break;
			case 88u:
				ActivityId = input.ReadInt32();
				break;
			case 112u:
				State2Unlock = input.ReadBool();
				break;
			}
		}
	}
}
