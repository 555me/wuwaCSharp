using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BeControlledComponentPb : IMessage<BeControlledComponentPb>, IMessage, IEquatable<BeControlledComponentPb>, IDeepCloneable<BeControlledComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerEntityIdFieldNumber = 1;

	private long playerEntityId_;

	public const int RelationIdFieldNumber = 2;

	private int relationId_;

	public const int IsShowFieldNumber = 3;

	private bool isShow_;

	public const int MatchIndexFieldNumber = 4;

	private int matchIndex_;

	public const int ContextIdFieldNumber = 5;

	private long contextId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PlayerEntityId
	{
		get
		{
			return playerEntityId_;
		}
		set
		{
			playerEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RelationId
	{
		get
		{
			return relationId_;
		}
		set
		{
			relationId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsShow
	{
		get
		{
			return isShow_;
		}
		set
		{
			isShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MatchIndex
	{
		get
		{
			return matchIndex_;
		}
		set
		{
			matchIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ContextId
	{
		get
		{
			return contextId_;
		}
		set
		{
			contextId_ = value;
		}
	}

	public static BeControlledComponentPb Create()
	{
		return new BeControlledComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledComponentPb(BeControlledComponentPb other)
		: this()
	{
		playerEntityId_ = other.playerEntityId_;
		relationId_ = other.relationId_;
		isShow_ = other.isShow_;
		matchIndex_ = other.matchIndex_;
		contextId_ = other.contextId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledComponentPb Clone()
	{
		return new BeControlledComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BeControlledComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BeControlledComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerEntityId != other.PlayerEntityId)
		{
			return false;
		}
		if (RelationId != other.RelationId)
		{
			return false;
		}
		if (IsShow != other.IsShow)
		{
			return false;
		}
		if (MatchIndex != other.MatchIndex)
		{
			return false;
		}
		if (ContextId != other.ContextId)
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
		if (PlayerEntityId != 0L)
		{
			num ^= PlayerEntityId.GetHashCode();
		}
		if (RelationId != 0)
		{
			num ^= RelationId.GetHashCode();
		}
		if (IsShow)
		{
			num ^= IsShow.GetHashCode();
		}
		if (MatchIndex != 0)
		{
			num ^= MatchIndex.GetHashCode();
		}
		if (ContextId != 0L)
		{
			num ^= ContextId.GetHashCode();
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
		if (PlayerEntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(PlayerEntityId);
		}
		if (RelationId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RelationId);
		}
		if (IsShow)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsShow);
		}
		if (MatchIndex != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MatchIndex);
		}
		if (ContextId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(ContextId);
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
		if (PlayerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PlayerEntityId);
		}
		if (RelationId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RelationId);
		}
		if (IsShow)
		{
			num += 2;
		}
		if (MatchIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MatchIndex);
		}
		if (ContextId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ContextId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BeControlledComponentPb other)
	{
		if (other != null)
		{
			if (other.PlayerEntityId != 0L)
			{
				PlayerEntityId = other.PlayerEntityId;
			}
			if (other.RelationId != 0)
			{
				RelationId = other.RelationId;
			}
			if (other.IsShow)
			{
				IsShow = other.IsShow;
			}
			if (other.MatchIndex != 0)
			{
				MatchIndex = other.MatchIndex;
			}
			if (other.ContextId != 0L)
			{
				ContextId = other.ContextId;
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
				PlayerEntityId = input.ReadInt64();
				break;
			case 16u:
				RelationId = input.ReadInt32();
				break;
			case 24u:
				IsShow = input.ReadBool();
				break;
			case 32u:
				MatchIndex = input.ReadInt32();
				break;
			case 40u:
				ContextId = input.ReadInt64();
				break;
			}
		}
	}
}
