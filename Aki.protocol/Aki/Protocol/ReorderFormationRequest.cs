using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ReorderFormationRequest)]
public sealed class ReorderFormationRequest : IMessage<ReorderFormationRequest>, IMessage, IEquatable<ReorderFormationRequest>, IDeepCloneable<ReorderFormationRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FormationIdFieldNumber = 15;

	private int formationId_;

	public const int TargetIdFieldNumber = 14;

	private int targetId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FormationId
	{
		get
		{
			return formationId_;
		}
		set
		{
			formationId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetId
	{
		get
		{
			return targetId_;
		}
		set
		{
			targetId_ = value;
		}
	}

	public static ReorderFormationRequest Create()
	{
		return new ReorderFormationRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReorderFormationRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReorderFormationRequest(ReorderFormationRequest other)
		: this()
	{
		formationId_ = other.formationId_;
		targetId_ = other.targetId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReorderFormationRequest Clone()
	{
		return new ReorderFormationRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ReorderFormationRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ReorderFormationRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FormationId != other.FormationId)
		{
			return false;
		}
		if (TargetId != other.TargetId)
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
		if (FormationId != 0)
		{
			num ^= FormationId.GetHashCode();
		}
		if (TargetId != 0)
		{
			num ^= TargetId.GetHashCode();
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
		if (TargetId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(TargetId);
		}
		if (FormationId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(FormationId);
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
		if (FormationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FormationId);
		}
		if (TargetId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ReorderFormationRequest other)
	{
		if (other != null)
		{
			if (other.FormationId != 0)
			{
				FormationId = other.FormationId;
			}
			if (other.TargetId != 0)
			{
				TargetId = other.TargetId;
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
			case 112u:
				TargetId = input.ReadInt32();
				break;
			case 120u:
				FormationId = input.ReadInt32();
				break;
			}
		}
	}
}
