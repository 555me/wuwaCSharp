using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.NewPlayerSupportSetCurUseTrialRoleRequest)]
public sealed class NewPlayerSupportSetCurUseTrialRoleRequest : IMessage<NewPlayerSupportSetCurUseTrialRoleRequest>, IMessage, IEquatable<NewPlayerSupportSetCurUseTrialRoleRequest>, IDeepCloneable<NewPlayerSupportSetCurUseTrialRoleRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TrialRoleIdFieldNumber = 11;

	private int trialRoleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TrialRoleId
	{
		get
		{
			return trialRoleId_;
		}
		set
		{
			trialRoleId_ = value;
		}
	}

	public static NewPlayerSupportSetCurUseTrialRoleRequest Create()
	{
		return new NewPlayerSupportSetCurUseTrialRoleRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportSetCurUseTrialRoleRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportSetCurUseTrialRoleRequest(NewPlayerSupportSetCurUseTrialRoleRequest other)
		: this()
	{
		trialRoleId_ = other.trialRoleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewPlayerSupportSetCurUseTrialRoleRequest Clone()
	{
		return new NewPlayerSupportSetCurUseTrialRoleRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewPlayerSupportSetCurUseTrialRoleRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewPlayerSupportSetCurUseTrialRoleRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TrialRoleId != other.TrialRoleId)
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
		if (TrialRoleId != 0)
		{
			num ^= TrialRoleId.GetHashCode();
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
		if (TrialRoleId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(TrialRoleId);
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
		if (TrialRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TrialRoleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NewPlayerSupportSetCurUseTrialRoleRequest other)
	{
		if (other != null)
		{
			if (other.TrialRoleId != 0)
			{
				TrialRoleId = other.TrialRoleId;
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
			if (num != 88)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				TrialRoleId = input.ReadInt32();
			}
		}
	}
}
