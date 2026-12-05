using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TowerDefencePassInfo : IMessage<TowerDefencePassInfo>, IMessage, IEquatable<TowerDefencePassInfo>, IDeepCloneable<TowerDefencePassInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerPassInfoFieldNumber = 1;

	private static readonly FieldCodec<TowerDefencePassPlayerInfo> _repeated_playerPassInfo_codec = FieldCodec.ForMessage<TowerDefencePassPlayerInfo>(10u, TowerDefencePassPlayerInfo.Parser);

	private readonly RepeatedField<TowerDefencePassPlayerInfo> playerPassInfo_ = new RepeatedField<TowerDefencePassPlayerInfo>();

	public const int PassTimeFieldNumber = 2;

	private int passTime_;

	public const int OwnerIdFieldNumber = 4;

	private int ownerId_;

	public const int ScoreFieldNumber = 3;

	private int score_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerDefencePassPlayerInfo> PlayerPassInfo => playerPassInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PassTime
	{
		get
		{
			return passTime_;
		}
		set
		{
			passTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OwnerId
	{
		get
		{
			return ownerId_;
		}
		set
		{
			ownerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	public static TowerDefencePassInfo Create()
	{
		return new TowerDefencePassInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefencePassInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefencePassInfo(TowerDefencePassInfo other)
		: this()
	{
		playerPassInfo_ = other.playerPassInfo_.Clone();
		passTime_ = other.passTime_;
		ownerId_ = other.ownerId_;
		score_ = other.score_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefencePassInfo Clone()
	{
		return new TowerDefencePassInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerDefencePassInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerDefencePassInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!playerPassInfo_.Equals(other.playerPassInfo_))
		{
			return false;
		}
		if (PassTime != other.PassTime)
		{
			return false;
		}
		if (OwnerId != other.OwnerId)
		{
			return false;
		}
		if (Score != other.Score)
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
		num ^= ((object)playerPassInfo_).GetHashCode();
		if (PassTime != 0)
		{
			num ^= PassTime.GetHashCode();
		}
		if (OwnerId != 0)
		{
			num ^= OwnerId.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		playerPassInfo_.WriteTo(ref output, _repeated_playerPassInfo_codec);
		if (PassTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PassTime);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Score);
		}
		if (OwnerId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(OwnerId);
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
		num += playerPassInfo_.CalculateSize(_repeated_playerPassInfo_codec);
		if (PassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassTime);
		}
		if (OwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OwnerId);
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerDefencePassInfo other)
	{
		if (other != null)
		{
			playerPassInfo_.Add((IEnumerable<TowerDefencePassPlayerInfo>)other.playerPassInfo_);
			if (other.PassTime != 0)
			{
				PassTime = other.PassTime;
			}
			if (other.OwnerId != 0)
			{
				OwnerId = other.OwnerId;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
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
			case 10u:
				playerPassInfo_.AddEntriesFrom(ref input, _repeated_playerPassInfo_codec);
				break;
			case 16u:
				PassTime = input.ReadInt32();
				break;
			case 24u:
				Score = input.ReadInt32();
				break;
			case 32u:
				OwnerId = input.ReadInt32();
				break;
			}
		}
	}
}
