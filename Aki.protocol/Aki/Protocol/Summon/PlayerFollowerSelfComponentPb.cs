using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Summon;

public sealed class PlayerFollowerSelfComponentPb : IMessage<PlayerFollowerSelfComponentPb>, IMessage, IEquatable<PlayerFollowerSelfComponentPb>, IDeepCloneable<PlayerFollowerSelfComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerEntityIdFieldNumber = 1;

	private long playerEntityId_;

	public const int SummonConfigIdFieldNumber = 2;

	private int summonConfigId_;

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
	public int SummonConfigId
	{
		get
		{
			return summonConfigId_;
		}
		set
		{
			summonConfigId_ = value;
		}
	}

	public static PlayerFollowerSelfComponentPb Create()
	{
		return new PlayerFollowerSelfComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerFollowerSelfComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerFollowerSelfComponentPb(PlayerFollowerSelfComponentPb other)
		: this()
	{
		playerEntityId_ = other.playerEntityId_;
		summonConfigId_ = other.summonConfigId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerFollowerSelfComponentPb Clone()
	{
		return new PlayerFollowerSelfComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerFollowerSelfComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerFollowerSelfComponentPb other)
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
		if (SummonConfigId != other.SummonConfigId)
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
		if (SummonConfigId != 0)
		{
			num ^= SummonConfigId.GetHashCode();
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
		if (SummonConfigId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SummonConfigId);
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
		if (SummonConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SummonConfigId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlayerFollowerSelfComponentPb other)
	{
		if (other != null)
		{
			if (other.PlayerEntityId != 0L)
			{
				PlayerEntityId = other.PlayerEntityId;
			}
			if (other.SummonConfigId != 0)
			{
				SummonConfigId = other.SummonConfigId;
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
				SummonConfigId = input.ReadInt32();
				break;
			}
		}
	}
}
