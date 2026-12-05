using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleUpdateDevelopTargetRequest)]
public sealed class RoleUpdateDevelopTargetRequest : IMessage<RoleUpdateDevelopTargetRequest>, IMessage, IEquatable<RoleUpdateDevelopTargetRequest>, IDeepCloneable<RoleUpdateDevelopTargetRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 3;

	private int roleId_;

	public const int SourceFieldNumber = 11;

	private int source_;

	public const int PlanIdFieldNumber = 9;

	private int planId_;

	public const int FirstPhantomIdFieldNumber = 4;

	private int firstPhantomId_;

	public const int CoreFieldNumber = 7;

	private int core_;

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
	public int Source
	{
		get
		{
			return source_;
		}
		set
		{
			source_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Core
	{
		get
		{
			return core_;
		}
		set
		{
			core_ = value;
		}
	}

	public static RoleUpdateDevelopTargetRequest Create()
	{
		return new RoleUpdateDevelopTargetRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleUpdateDevelopTargetRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleUpdateDevelopTargetRequest(RoleUpdateDevelopTargetRequest other)
		: this()
	{
		roleId_ = other.roleId_;
		source_ = other.source_;
		planId_ = other.planId_;
		firstPhantomId_ = other.firstPhantomId_;
		core_ = other.core_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleUpdateDevelopTargetRequest Clone()
	{
		return new RoleUpdateDevelopTargetRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleUpdateDevelopTargetRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleUpdateDevelopTargetRequest other)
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
		if (Source != other.Source)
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
		if (Core != other.Core)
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
		if (Source != 0)
		{
			num ^= Source.GetHashCode();
		}
		if (PlanId != 0)
		{
			num ^= PlanId.GetHashCode();
		}
		if (FirstPhantomId != 0)
		{
			num ^= FirstPhantomId.GetHashCode();
		}
		if (Core != 0)
		{
			num ^= Core.GetHashCode();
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
			output.WriteRawTag((byte)24);
			output.WriteInt32(RoleId);
		}
		if (FirstPhantomId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(FirstPhantomId);
		}
		if (Core != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Core);
		}
		if (PlanId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(PlanId);
		}
		if (Source != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(Source);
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
		if (Source != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Source);
		}
		if (PlanId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlanId);
		}
		if (FirstPhantomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstPhantomId);
		}
		if (Core != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Core);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleUpdateDevelopTargetRequest other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.Source != 0)
			{
				Source = other.Source;
			}
			if (other.PlanId != 0)
			{
				PlanId = other.PlanId;
			}
			if (other.FirstPhantomId != 0)
			{
				FirstPhantomId = other.FirstPhantomId;
			}
			if (other.Core != 0)
			{
				Core = other.Core;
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
			case 24u:
				RoleId = input.ReadInt32();
				break;
			case 32u:
				FirstPhantomId = input.ReadInt32();
				break;
			case 56u:
				Core = input.ReadInt32();
				break;
			case 72u:
				PlanId = input.ReadInt32();
				break;
			case 88u:
				Source = input.ReadInt32();
				break;
			}
		}
	}
}
