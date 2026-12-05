using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AbyssChallengeInfo : IMessage<AbyssChallengeInfo>, IMessage, IEquatable<AbyssChallengeInfo>, IDeepCloneable<AbyssChallengeInfo>, IBufferMessage
{
	private static readonly MessageParser<AbyssChallengeInfo> _parser = new MessageParser<AbyssChallengeInfo>((Func<AbyssChallengeInfo>)(() => new AbyssChallengeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PlayerInfosFieldNumber = 1;

	private static readonly FieldCodec<AbyssChallengePassPlayerInfo> _repeated_playerInfos_codec = FieldCodec.ForMessage<AbyssChallengePassPlayerInfo>(10u, AbyssChallengePassPlayerInfo.Parser);

	private readonly RepeatedField<AbyssChallengePassPlayerInfo> playerInfos_ = new RepeatedField<AbyssChallengePassPlayerInfo>();

	public const int PassTimeFieldNumber = 2;

	private int passTime_;

	public const int ChallengeIdFieldNumber = 3;

	private int challengeId_;

	public const int IsSingleFieldNumber = 4;

	private bool isSingle_;

	public const int ShowNameFieldNumber = 5;

	private bool showName_;

	public const int OwnerIdFieldNumber = 6;

	private int ownerId_;

	public const int PassWaveFieldNumber = 7;

	private int passWave_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AbyssChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssChallengePassPlayerInfo> PlayerInfos => playerInfos_;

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
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSingle
	{
		get
		{
			return isSingle_;
		}
		set
		{
			isSingle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ShowName
	{
		get
		{
			return showName_;
		}
		set
		{
			showName_ = value;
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
	public int PassWave
	{
		get
		{
			return passWave_;
		}
		set
		{
			passWave_ = value;
		}
	}

	public static AbyssChallengeInfo Create()
	{
		return new AbyssChallengeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeInfo(AbyssChallengeInfo other)
		: this()
	{
		playerInfos_ = other.playerInfos_.Clone();
		passTime_ = other.passTime_;
		challengeId_ = other.challengeId_;
		isSingle_ = other.isSingle_;
		showName_ = other.showName_;
		ownerId_ = other.ownerId_;
		passWave_ = other.passWave_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallengeInfo Clone()
	{
		return new AbyssChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssChallengeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssChallengeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!playerInfos_.Equals(other.playerInfos_))
		{
			return false;
		}
		if (PassTime != other.PassTime)
		{
			return false;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (IsSingle != other.IsSingle)
		{
			return false;
		}
		if (ShowName != other.ShowName)
		{
			return false;
		}
		if (OwnerId != other.OwnerId)
		{
			return false;
		}
		if (PassWave != other.PassWave)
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
		num ^= ((object)playerInfos_).GetHashCode();
		if (PassTime != 0)
		{
			num ^= PassTime.GetHashCode();
		}
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (IsSingle)
		{
			num ^= IsSingle.GetHashCode();
		}
		if (ShowName)
		{
			num ^= ShowName.GetHashCode();
		}
		if (OwnerId != 0)
		{
			num ^= OwnerId.GetHashCode();
		}
		if (PassWave != 0)
		{
			num ^= PassWave.GetHashCode();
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
		playerInfos_.WriteTo(ref output, _repeated_playerInfos_codec);
		if (PassTime != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PassTime);
		}
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ChallengeId);
		}
		if (IsSingle)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsSingle);
		}
		if (ShowName)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(ShowName);
		}
		if (OwnerId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(OwnerId);
		}
		if (PassWave != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(PassWave);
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
		num += playerInfos_.CalculateSize(_repeated_playerInfos_codec);
		if (PassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassTime);
		}
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (IsSingle)
		{
			num += 2;
		}
		if (ShowName)
		{
			num += 2;
		}
		if (OwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OwnerId);
		}
		if (PassWave != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassWave);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssChallengeInfo other)
	{
		if (other != null)
		{
			playerInfos_.Add((IEnumerable<AbyssChallengePassPlayerInfo>)other.playerInfos_);
			if (other.PassTime != 0)
			{
				PassTime = other.PassTime;
			}
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			if (other.IsSingle)
			{
				IsSingle = other.IsSingle;
			}
			if (other.ShowName)
			{
				ShowName = other.ShowName;
			}
			if (other.OwnerId != 0)
			{
				OwnerId = other.OwnerId;
			}
			if (other.PassWave != 0)
			{
				PassWave = other.PassWave;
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
				playerInfos_.AddEntriesFrom(ref input, _repeated_playerInfos_codec);
				break;
			case 16u:
				PassTime = input.ReadInt32();
				break;
			case 24u:
				ChallengeId = input.ReadInt32();
				break;
			case 32u:
				IsSingle = input.ReadBool();
				break;
			case 40u:
				ShowName = input.ReadBool();
				break;
			case 48u:
				OwnerId = input.ReadInt32();
				break;
			case 56u:
				PassWave = input.ReadInt32();
				break;
			}
		}
	}
}
