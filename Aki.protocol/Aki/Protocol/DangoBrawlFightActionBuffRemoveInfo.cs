using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlFightActionBuffRemoveInfo : IMessage<DangoBrawlFightActionBuffRemoveInfo>, IMessage, IEquatable<DangoBrawlFightActionBuffRemoveInfo>, IDeepCloneable<DangoBrawlFightActionBuffRemoveInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BuffUIdFieldNumber = 1;

	private int buffUId_;

	public const int TargetFighterUIdFieldNumber = 2;

	private int targetFighterUId_;

	public const int SourceItemUIdFieldNumber = 3;

	private int sourceItemUId_;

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

	public static DangoBrawlFightActionBuffRemoveInfo Create()
	{
		return new DangoBrawlFightActionBuffRemoveInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionBuffRemoveInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionBuffRemoveInfo(DangoBrawlFightActionBuffRemoveInfo other)
		: this()
	{
		buffUId_ = other.buffUId_;
		targetFighterUId_ = other.targetFighterUId_;
		sourceItemUId_ = other.sourceItemUId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlFightActionBuffRemoveInfo Clone()
	{
		return new DangoBrawlFightActionBuffRemoveInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlFightActionBuffRemoveInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlFightActionBuffRemoveInfo other)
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
		if (TargetFighterUId != other.TargetFighterUId)
		{
			return false;
		}
		if (SourceItemUId != other.SourceItemUId)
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
		if (TargetFighterUId != 0)
		{
			num ^= TargetFighterUId.GetHashCode();
		}
		if (SourceItemUId != 0)
		{
			num ^= SourceItemUId.GetHashCode();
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
		if (TargetFighterUId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TargetFighterUId);
		}
		if (SourceItemUId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SourceItemUId);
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
		if (TargetFighterUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetFighterUId);
		}
		if (SourceItemUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceItemUId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlFightActionBuffRemoveInfo other)
	{
		if (other != null)
		{
			if (other.BuffUId != 0)
			{
				BuffUId = other.BuffUId;
			}
			if (other.TargetFighterUId != 0)
			{
				TargetFighterUId = other.TargetFighterUId;
			}
			if (other.SourceItemUId != 0)
			{
				SourceItemUId = other.SourceItemUId;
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
				TargetFighterUId = input.ReadInt32();
				break;
			case 24u:
				SourceItemUId = input.ReadInt32();
				break;
			}
		}
	}
}
