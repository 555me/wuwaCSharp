using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Summon;

public sealed class SummonerComponentPb : IMessage<SummonerComponentPb>, IMessage, IEquatable<SummonerComponentPb>, IDeepCloneable<SummonerComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SummonerIdFieldNumber = 1;

	private long summonerId_;

	public const int SummonCfgIdFieldNumber = 2;

	private int summonCfgId_;

	public const int SummonSkillIdFieldNumber = 3;

	private int summonSkillId_;

	public const int PlayerIdFieldNumber = 4;

	private int playerId_;

	public const int TypeFieldNumber = 5;

	private ESummonType type_;

	public const int AvatarCfgIdFieldNumber = 6;

	private int avatarCfgId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SummonerId
	{
		get
		{
			return summonerId_;
		}
		set
		{
			summonerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SummonCfgId
	{
		get
		{
			return summonCfgId_;
		}
		set
		{
			summonCfgId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SummonSkillId
	{
		get
		{
			return summonSkillId_;
		}
		set
		{
			summonSkillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ESummonType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AvatarCfgId
	{
		get
		{
			return avatarCfgId_;
		}
		set
		{
			avatarCfgId_ = value;
		}
	}

	public static SummonerComponentPb Create()
	{
		return new SummonerComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonerComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonerComponentPb(SummonerComponentPb other)
		: this()
	{
		summonerId_ = other.summonerId_;
		summonCfgId_ = other.summonCfgId_;
		summonSkillId_ = other.summonSkillId_;
		playerId_ = other.playerId_;
		type_ = other.type_;
		avatarCfgId_ = other.avatarCfgId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonerComponentPb Clone()
	{
		return new SummonerComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SummonerComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SummonerComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SummonerId != other.SummonerId)
		{
			return false;
		}
		if (SummonCfgId != other.SummonCfgId)
		{
			return false;
		}
		if (SummonSkillId != other.SummonSkillId)
		{
			return false;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (AvatarCfgId != other.AvatarCfgId)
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
		if (SummonerId != 0L)
		{
			num ^= SummonerId.GetHashCode();
		}
		if (SummonCfgId != 0)
		{
			num ^= SummonCfgId.GetHashCode();
		}
		if (SummonSkillId != 0)
		{
			num ^= SummonSkillId.GetHashCode();
		}
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (Type != ESummonType.Default)
		{
			num ^= Type.GetHashCode();
		}
		if (AvatarCfgId != 0)
		{
			num ^= AvatarCfgId.GetHashCode();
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
		if (SummonerId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(SummonerId);
		}
		if (SummonCfgId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SummonCfgId);
		}
		if (SummonSkillId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SummonSkillId);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(PlayerId);
		}
		if (Type != ESummonType.Default)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)Type);
		}
		if (AvatarCfgId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(AvatarCfgId);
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
		if (SummonerId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SummonerId);
		}
		if (SummonCfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SummonCfgId);
		}
		if (SummonSkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SummonSkillId);
		}
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (Type != ESummonType.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (AvatarCfgId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AvatarCfgId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SummonerComponentPb other)
	{
		if (other != null)
		{
			if (other.SummonerId != 0L)
			{
				SummonerId = other.SummonerId;
			}
			if (other.SummonCfgId != 0)
			{
				SummonCfgId = other.SummonCfgId;
			}
			if (other.SummonSkillId != 0)
			{
				SummonSkillId = other.SummonSkillId;
			}
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.Type != ESummonType.Default)
			{
				Type = other.Type;
			}
			if (other.AvatarCfgId != 0)
			{
				AvatarCfgId = other.AvatarCfgId;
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
				SummonerId = input.ReadInt64();
				break;
			case 16u:
				SummonCfgId = input.ReadInt32();
				break;
			case 24u:
				SummonSkillId = input.ReadInt32();
				break;
			case 32u:
				PlayerId = input.ReadInt32();
				break;
			case 40u:
				Type = (ESummonType)input.ReadEnum();
				break;
			case 48u:
				AvatarCfgId = input.ReadInt32();
				break;
			}
		}
	}
}
