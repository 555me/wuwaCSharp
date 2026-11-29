using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlFightActionBuffChangeInfo : IMessage<DangoBrawlFightActionBuffChangeInfo>, IMessage, IEquatable<DangoBrawlFightActionBuffChangeInfo>, IDeepCloneable<DangoBrawlFightActionBuffChangeInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BuffUIdFieldNumber = 1;

	private int buffUId_;

	public const int SourceFighterUIdFieldNumber = 2;

	private int sourceFighterUId_;

	public const int TargetFighterUIdFieldNumber = 3;

	private int targetFighterUId_;

	public const int BuffConfigIdFieldNumber = 4;

	private int buffConfigId_;

	public const int StackFieldNumber = 5;

	private int stack_;

	public const int RemainingMsFieldNumber = 6;

	private int remainingMs_;

	public const int SourceItemUIdFieldNumber = 7;

	private int sourceItemUId_;

	public const int NextReadyMsFieldNumber = 8;

	private int nextReadyMs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffUId
	{
		get
		{
			return buffUId_;
		}
		set
		{
			buffUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SourceFighterUId
	{
		get
		{
			return sourceFighterUId_;
		}
		set
		{
			sourceFighterUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetFighterUId
	{
		get
		{
			return targetFighterUId_;
		}
		set
		{
			targetFighterUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuffConfigId
	{
		get
		{
			return buffConfigId_;
		}
		set
		{
			buffConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Stack
	{
		get
		{
			return stack_;
		}
		set
		{
			stack_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RemainingMs
	{
		get
		{
			return remainingMs_;
		}
		set
		{
			remainingMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SourceItemUId
	{
		get
		{
			return sourceItemUId_;
		}
		set
		{
			sourceItemUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NextReadyMs
	{
		get
		{
			return nextReadyMs_;
		}
		set
		{
			nextReadyMs_ = value;
		}
	}

	public static DangoBrawlFightActionBuffChangeInfo Create()
	{
		return new DangoBrawlFightActionBuffChangeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionBuffChangeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionBuffChangeInfo(DangoBrawlFightActionBuffChangeInfo other)
		: this()
	{
		buffUId_ = other.buffUId_;
		sourceFighterUId_ = other.sourceFighterUId_;
		targetFighterUId_ = other.targetFighterUId_;
		buffConfigId_ = other.buffConfigId_;
		stack_ = other.stack_;
		remainingMs_ = other.remainingMs_;
		sourceItemUId_ = other.sourceItemUId_;
		nextReadyMs_ = other.nextReadyMs_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionBuffChangeInfo Clone()
	{
		return new DangoBrawlFightActionBuffChangeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlFightActionBuffChangeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlFightActionBuffChangeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BuffUId != other.BuffUId)
		{
			return false;
		}
		if (SourceFighterUId != other.SourceFighterUId)
		{
			return false;
		}
		if (TargetFighterUId != other.TargetFighterUId)
		{
			return false;
		}
		if (BuffConfigId != other.BuffConfigId)
		{
			return false;
		}
		if (Stack != other.Stack)
		{
			return false;
		}
		if (RemainingMs != other.RemainingMs)
		{
			return false;
		}
		if (SourceItemUId != other.SourceItemUId)
		{
			return false;
		}
		if (NextReadyMs != other.NextReadyMs)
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
		if (BuffUId != 0)
		{
			num ^= BuffUId.GetHashCode();
		}
		if (SourceFighterUId != 0)
		{
			num ^= SourceFighterUId.GetHashCode();
		}
		if (TargetFighterUId != 0)
		{
			num ^= TargetFighterUId.GetHashCode();
		}
		if (BuffConfigId != 0)
		{
			num ^= BuffConfigId.GetHashCode();
		}
		if (Stack != 0)
		{
			num ^= Stack.GetHashCode();
		}
		if (RemainingMs != 0)
		{
			num ^= RemainingMs.GetHashCode();
		}
		if (SourceItemUId != 0)
		{
			num ^= SourceItemUId.GetHashCode();
		}
		if (NextReadyMs != 0)
		{
			num ^= NextReadyMs.GetHashCode();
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
		if (BuffUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BuffUId);
		}
		if (SourceFighterUId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SourceFighterUId);
		}
		if (TargetFighterUId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TargetFighterUId);
		}
		if (BuffConfigId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BuffConfigId);
		}
		if (Stack != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Stack);
		}
		if (RemainingMs != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(RemainingMs);
		}
		if (SourceItemUId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(SourceItemUId);
		}
		if (NextReadyMs != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(NextReadyMs);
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
		if (BuffUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffUId);
		}
		if (SourceFighterUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceFighterUId);
		}
		if (TargetFighterUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetFighterUId);
		}
		if (BuffConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuffConfigId);
		}
		if (Stack != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Stack);
		}
		if (RemainingMs != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RemainingMs);
		}
		if (SourceItemUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceItemUId);
		}
		if (NextReadyMs != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NextReadyMs);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlFightActionBuffChangeInfo other)
	{
		if (other != null)
		{
			if (other.BuffUId != 0)
			{
				BuffUId = other.BuffUId;
			}
			if (other.SourceFighterUId != 0)
			{
				SourceFighterUId = other.SourceFighterUId;
			}
			if (other.TargetFighterUId != 0)
			{
				TargetFighterUId = other.TargetFighterUId;
			}
			if (other.BuffConfigId != 0)
			{
				BuffConfigId = other.BuffConfigId;
			}
			if (other.Stack != 0)
			{
				Stack = other.Stack;
			}
			if (other.RemainingMs != 0)
			{
				RemainingMs = other.RemainingMs;
			}
			if (other.SourceItemUId != 0)
			{
				SourceItemUId = other.SourceItemUId;
			}
			if (other.NextReadyMs != 0)
			{
				NextReadyMs = other.NextReadyMs;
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
			case 8u:
				BuffUId = input.ReadInt32();
				break;
			case 16u:
				SourceFighterUId = input.ReadInt32();
				break;
			case 24u:
				TargetFighterUId = input.ReadInt32();
				break;
			case 32u:
				BuffConfigId = input.ReadInt32();
				break;
			case 40u:
				Stack = input.ReadInt32();
				break;
			case 48u:
				RemainingMs = input.ReadInt32();
				break;
			case 56u:
				SourceItemUId = input.ReadInt32();
				break;
			case 64u:
				NextReadyMs = input.ReadInt32();
				break;
			}
		}
	}
}
