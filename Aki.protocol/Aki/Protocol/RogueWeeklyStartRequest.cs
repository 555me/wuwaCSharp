using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueWeeklyStartRequest)]
public sealed class RogueWeeklyStartRequest : IMessage<RogueWeeklyStartRequest>, IMessage, IEquatable<RogueWeeklyStartRequest>, IDeepCloneable<RogueWeeklyStartRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CycleIdFieldNumber = 9;

	private int cycleId_;

	public const int RolesFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_roles_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> roles_ = new RepeatedField<int>();

	public const int SkillBranchIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_skillBranchIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> skillBranchIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CycleId
	{
		get
		{
			return cycleId_;
		}
		set
		{
			cycleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Roles => roles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkillBranchIds => skillBranchIds_;

	public static RogueWeeklyStartRequest Create()
	{
		return new RogueWeeklyStartRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyStartRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyStartRequest(RogueWeeklyStartRequest other)
		: this()
	{
		cycleId_ = other.cycleId_;
		roles_ = other.roles_.Clone();
		skillBranchIds_ = other.skillBranchIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyStartRequest Clone()
	{
		return new RogueWeeklyStartRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyStartRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyStartRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CycleId != other.CycleId)
		{
			return false;
		}
		if (!roles_.Equals(other.roles_))
		{
			return false;
		}
		if (!skillBranchIds_.Equals(other.skillBranchIds_))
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
		if (CycleId != 0)
		{
			num ^= CycleId.GetHashCode();
		}
		num ^= ((object)roles_).GetHashCode();
		num ^= ((object)skillBranchIds_).GetHashCode();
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
		skillBranchIds_.WriteTo(ref output, _repeated_skillBranchIds_codec);
		if (CycleId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(CycleId);
		}
		roles_.WriteTo(ref output, _repeated_roles_codec);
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
		if (CycleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CycleId);
		}
		num += roles_.CalculateSize(_repeated_roles_codec);
		num += skillBranchIds_.CalculateSize(_repeated_skillBranchIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWeeklyStartRequest other)
	{
		if (other != null)
		{
			if (other.CycleId != 0)
			{
				CycleId = other.CycleId;
			}
			roles_.Add((IEnumerable<int>)other.roles_);
			skillBranchIds_.Add((IEnumerable<int>)other.skillBranchIds_);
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
			case 26u:
				skillBranchIds_.AddEntriesFrom(ref input, _repeated_skillBranchIds_codec);
				break;
			case 72u:
				CycleId = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				roles_.AddEntriesFrom(ref input, _repeated_roles_codec);
				break;
			}
		}
	}
}
