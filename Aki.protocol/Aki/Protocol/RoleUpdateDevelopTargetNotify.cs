using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleUpdateDevelopTargetNotify)]
public sealed class RoleUpdateDevelopTargetNotify : IMessage<RoleUpdateDevelopTargetNotify>, IMessage, IEquatable<RoleUpdateDevelopTargetNotify>, IDeepCloneable<RoleUpdateDevelopTargetNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 4;

	private int roleId_;

	public const int PlanIdFieldNumber = 11;

	private int planId_;

	public const int FirstPhantomIdFieldNumber = 13;

	private int firstPhantomId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlanId
	{
		get
		{
			return planId_;
		}
		set
		{
			planId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FirstPhantomId
	{
		get
		{
			return firstPhantomId_;
		}
		set
		{
			firstPhantomId_ = value;
		}
	}

	public static RoleUpdateDevelopTargetNotify Create()
	{
		return new RoleUpdateDevelopTargetNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleUpdateDevelopTargetNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleUpdateDevelopTargetNotify(RoleUpdateDevelopTargetNotify other)
		: this()
	{
		roleId_ = other.roleId_;
		planId_ = other.planId_;
		firstPhantomId_ = other.firstPhantomId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleUpdateDevelopTargetNotify Clone()
	{
		return new RoleUpdateDevelopTargetNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleUpdateDevelopTargetNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleUpdateDevelopTargetNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (PlanId != other.PlanId)
		{
			return false;
		}
		if (FirstPhantomId != other.FirstPhantomId)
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (PlanId != 0)
		{
			num ^= PlanId.GetHashCode();
		}
		if (FirstPhantomId != 0)
		{
			num ^= FirstPhantomId.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoleId);
		}
		if (PlanId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(PlanId);
		}
		if (FirstPhantomId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(FirstPhantomId);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (PlanId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlanId);
		}
		if (FirstPhantomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPhantomId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleUpdateDevelopTargetNotify other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.PlanId != 0)
			{
				PlanId = other.PlanId;
			}
			if (other.FirstPhantomId != 0)
			{
				FirstPhantomId = other.FirstPhantomId;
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
			case 32u:
				RoleId = input.ReadInt32();
				break;
			case 88u:
				PlanId = input.ReadInt32();
				break;
			case 104u:
				FirstPhantomId = input.ReadInt32();
				break;
			}
		}
	}
}
