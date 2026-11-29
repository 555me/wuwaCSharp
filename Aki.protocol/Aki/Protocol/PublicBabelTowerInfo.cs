using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PublicBabelTowerInfo : IMessage<PublicBabelTowerInfo>, IMessage, IEquatable<PublicBabelTowerInfo>, IDeepCloneable<PublicBabelTowerInfo>, IBufferMessage
{
	private static readonly MessageParser<PublicBabelTowerInfo> _parser = new MessageParser<PublicBabelTowerInfo>((Func<PublicBabelTowerInfo>)(() => new PublicBabelTowerInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ChallengeInfoFieldNumber = 1;

	private static readonly FieldCodec<PublicBabelTowerChallengeInfo> _repeated_challengeInfo_codec = FieldCodec.ForMessage<PublicBabelTowerChallengeInfo>(10u, PublicBabelTowerChallengeInfo.Parser);

	private readonly RepeatedField<PublicBabelTowerChallengeInfo> challengeInfo_ = new RepeatedField<PublicBabelTowerChallengeInfo>();

	public const int PlayerIdFieldNumber = 3;

	private int playerId_;

	public const int NameFieldNumber = 4;

	private string name_ = "";

	public const int HeadIdFieldNumber = 5;

	private int headId_;

	public const int TitleIdFieldNumber = 6;

	private int titleId_;

	public const int TitleExtraParamFieldNumber = 7;

	private int titleExtraParam_;

	public const int ShowNameFieldNumber = 9;

	private bool showName_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PublicBabelTowerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PublicBabelTowerChallengeInfo> ChallengeInfo => challengeInfo_;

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
	public string Name
	{
		get
		{
			return name_;
		}
		set
		{
			name_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HeadId
	{
		get
		{
			return headId_;
		}
		set
		{
			headId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TitleId
	{
		get
		{
			return titleId_;
		}
		set
		{
			titleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TitleExtraParam
	{
		get
		{
			return titleExtraParam_;
		}
		set
		{
			titleExtraParam_ = value;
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

	public static PublicBabelTowerInfo Create()
	{
		return new PublicBabelTowerInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicBabelTowerInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicBabelTowerInfo(PublicBabelTowerInfo other)
		: this()
	{
		challengeInfo_ = other.challengeInfo_.Clone();
		playerId_ = other.playerId_;
		name_ = other.name_;
		headId_ = other.headId_;
		titleId_ = other.titleId_;
		titleExtraParam_ = other.titleExtraParam_;
		showName_ = other.showName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicBabelTowerInfo Clone()
	{
		return new PublicBabelTowerInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PublicBabelTowerInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PublicBabelTowerInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!challengeInfo_.Equals(other.challengeInfo_))
		{
			return false;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (HeadId != other.HeadId)
		{
			return false;
		}
		if (TitleId != other.TitleId)
		{
			return false;
		}
		if (TitleExtraParam != other.TitleExtraParam)
		{
			return false;
		}
		if (ShowName != other.ShowName)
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
		num ^= ((object)challengeInfo_).GetHashCode();
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (HeadId != 0)
		{
			num ^= HeadId.GetHashCode();
		}
		if (TitleId != 0)
		{
			num ^= TitleId.GetHashCode();
		}
		if (TitleExtraParam != 0)
		{
			num ^= TitleExtraParam.GetHashCode();
		}
		if (ShowName)
		{
			num ^= ShowName.GetHashCode();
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
		challengeInfo_.WriteTo(ref output, _repeated_challengeInfo_codec);
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PlayerId);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(Name);
		}
		if (HeadId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(HeadId);
		}
		if (TitleId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(TitleId);
		}
		if (TitleExtraParam != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(TitleExtraParam);
		}
		if (ShowName)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(ShowName);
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
		num += challengeInfo_.CalculateSize(_repeated_challengeInfo_codec);
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (HeadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadId);
		}
		if (TitleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TitleId);
		}
		if (TitleExtraParam != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TitleExtraParam);
		}
		if (ShowName)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PublicBabelTowerInfo other)
	{
		if (other != null)
		{
			challengeInfo_.Add((IEnumerable<PublicBabelTowerChallengeInfo>)other.challengeInfo_);
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.HeadId != 0)
			{
				HeadId = other.HeadId;
			}
			if (other.TitleId != 0)
			{
				TitleId = other.TitleId;
			}
			if (other.TitleExtraParam != 0)
			{
				TitleExtraParam = other.TitleExtraParam;
			}
			if (other.ShowName)
			{
				ShowName = other.ShowName;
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
				challengeInfo_.AddEntriesFrom(ref input, _repeated_challengeInfo_codec);
				break;
			case 24u:
				PlayerId = input.ReadInt32();
				break;
			case 34u:
				Name = input.ReadString();
				break;
			case 40u:
				HeadId = input.ReadInt32();
				break;
			case 48u:
				TitleId = input.ReadInt32();
				break;
			case 56u:
				TitleExtraParam = input.ReadInt32();
				break;
			case 72u:
				ShowName = input.ReadBool();
				break;
			}
		}
	}
}
