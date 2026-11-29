using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PublicTowerDefenceInfo : IMessage<PublicTowerDefenceInfo>, IMessage, IEquatable<PublicTowerDefenceInfo>, IDeepCloneable<PublicTowerDefenceInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TowerDefenceInfoFieldNumber = 1;

	private static readonly FieldCodec<OneTowerDefencePassInfo> _repeated_towerDefenceInfo_codec = FieldCodec.ForMessage<OneTowerDefencePassInfo>(10u, OneTowerDefencePassInfo.Parser);

	private readonly RepeatedField<OneTowerDefencePassInfo> towerDefenceInfo_ = new RepeatedField<OneTowerDefencePassInfo>();

	public const int ShowNameFieldNumber = 2;

	private bool showName_;

	public const int PlayerIdFieldNumber = 3;

	private int playerId_;

	public const int NameFieldNumber = 4;

	private string name_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneTowerDefencePassInfo> TowerDefenceInfo => towerDefenceInfo_;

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

	public static PublicTowerDefenceInfo Create()
	{
		return new PublicTowerDefenceInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicTowerDefenceInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicTowerDefenceInfo(PublicTowerDefenceInfo other)
		: this()
	{
		towerDefenceInfo_ = other.towerDefenceInfo_.Clone();
		showName_ = other.showName_;
		playerId_ = other.playerId_;
		name_ = other.name_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PublicTowerDefenceInfo Clone()
	{
		return new PublicTowerDefenceInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PublicTowerDefenceInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PublicTowerDefenceInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!towerDefenceInfo_.Equals(other.towerDefenceInfo_))
		{
			return false;
		}
		if (ShowName != other.ShowName)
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
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ((object)towerDefenceInfo_).GetHashCode();
		if (ShowName)
		{
			num ^= ShowName.GetHashCode();
		}
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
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
		towerDefenceInfo_.WriteTo(ref output, _repeated_towerDefenceInfo_codec);
		if (ShowName)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(ShowName);
		}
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
		num += towerDefenceInfo_.CalculateSize(_repeated_towerDefenceInfo_codec);
		if (ShowName)
		{
			num += 2;
		}
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PublicTowerDefenceInfo other)
	{
		if (other != null)
		{
			towerDefenceInfo_.Add((IEnumerable<OneTowerDefencePassInfo>)other.towerDefenceInfo_);
			if (other.ShowName)
			{
				ShowName = other.ShowName;
			}
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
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
				towerDefenceInfo_.AddEntriesFrom(ref input, _repeated_towerDefenceInfo_codec);
				break;
			case 16u:
				ShowName = input.ReadBool();
				break;
			case 24u:
				PlayerId = input.ReadInt32();
				break;
			case 34u:
				Name = input.ReadString();
				break;
			}
		}
	}
}
