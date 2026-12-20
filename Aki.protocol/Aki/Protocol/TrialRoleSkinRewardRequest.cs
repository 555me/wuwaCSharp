using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrialRoleSkinRewardRequest)]
public sealed class TrialRoleSkinRewardRequest : IMessage<TrialRoleSkinRewardRequest>, IMessage, IEquatable<TrialRoleSkinRewardRequest>, IDeepCloneable<TrialRoleSkinRewardRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleSkinTrialInfoIdFieldNumber = 4;

	private int roleSkinTrialInfoId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleSkinTrialInfoId
	{
		get
		{
			return roleSkinTrialInfoId_;
		}
		set
		{
			roleSkinTrialInfoId_ = value;
		}
	}

	public static TrialRoleSkinRewardRequest Create()
	{
		return new TrialRoleSkinRewardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrialRoleSkinRewardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrialRoleSkinRewardRequest(TrialRoleSkinRewardRequest other)
		: this()
	{
		roleSkinTrialInfoId_ = other.roleSkinTrialInfoId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrialRoleSkinRewardRequest Clone()
	{
		return new TrialRoleSkinRewardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrialRoleSkinRewardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrialRoleSkinRewardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleSkinTrialInfoId != other.RoleSkinTrialInfoId)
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
		if (RoleSkinTrialInfoId != 0)
		{
			num ^= RoleSkinTrialInfoId.GetHashCode();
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
		if (RoleSkinTrialInfoId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoleSkinTrialInfoId);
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
		if (RoleSkinTrialInfoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleSkinTrialInfoId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrialRoleSkinRewardRequest other)
	{
		if (other != null)
		{
			if (other.RoleSkinTrialInfoId != 0)
			{
				RoleSkinTrialInfoId = other.RoleSkinTrialInfoId;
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
			if (num != 32)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				RoleSkinTrialInfoId = input.ReadInt32();
			}
		}
	}
}
