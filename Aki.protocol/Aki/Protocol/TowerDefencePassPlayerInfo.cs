using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TowerDefencePassPlayerInfo : IMessage<TowerDefencePassPlayerInfo>, IMessage, IEquatable<TowerDefencePassPlayerInfo>, IDeepCloneable<TowerDefencePassPlayerInfo>, IBufferMessage
{
	private static readonly MessageParser<TowerDefencePassPlayerInfo> _parser = new MessageParser<TowerDefencePassPlayerInfo>((Func<TowerDefencePassPlayerInfo>)(() => new TowerDefencePassPlayerInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleListFieldNumber = 1;

	private static readonly FieldCodec<TowerDefenceRolePassInfo> _repeated_roleList_codec = FieldCodec.ForMessage<TowerDefenceRolePassInfo>(10u, TowerDefenceRolePassInfo.Parser);

	private readonly RepeatedField<TowerDefenceRolePassInfo> roleList_ = new RepeatedField<TowerDefenceRolePassInfo>();

	public const int NameFieldNumber = 2;

	private string name_ = "";

	public const int PlayerIdFieldNumber = 4;

	private int playerId_;

	public const int HeadIdFieldNumber = 5;

	private int headId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TowerDefencePassPlayerInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerDefenceRolePassInfo> RoleList => roleList_;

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

	public static TowerDefencePassPlayerInfo Create()
	{
		return new TowerDefencePassPlayerInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefencePassPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefencePassPlayerInfo(TowerDefencePassPlayerInfo other)
		: this()
	{
		roleList_ = other.roleList_.Clone();
		name_ = other.name_;
		playerId_ = other.playerId_;
		headId_ = other.headId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerDefencePassPlayerInfo Clone()
	{
		return new TowerDefencePassPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerDefencePassPlayerInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerDefencePassPlayerInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleList_.Equals(other.roleList_))
		{
			return false;
		}
		if (Name != other.Name)
		{
			return false;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (HeadId != other.HeadId)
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
		num ^= ((object)roleList_).GetHashCode();
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
		}
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (HeadId != 0)
		{
			num ^= HeadId.GetHashCode();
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
		roleList_.WriteTo(ref output, _repeated_roleList_codec);
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(Name);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(PlayerId);
		}
		if (HeadId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(HeadId);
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
		num += roleList_.CalculateSize(_repeated_roleList_codec);
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
		}
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (HeadId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HeadId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerDefencePassPlayerInfo other)
	{
		if (other != null)
		{
			roleList_.Add((IEnumerable<TowerDefenceRolePassInfo>)other.roleList_);
			if (other.Name.Length != 0)
			{
				Name = other.Name;
			}
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.HeadId != 0)
			{
				HeadId = other.HeadId;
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
				roleList_.AddEntriesFrom(ref input, _repeated_roleList_codec);
				break;
			case 18u:
				Name = input.ReadString();
				break;
			case 32u:
				PlayerId = input.ReadInt32();
				break;
			case 40u:
				HeadId = input.ReadInt32();
				break;
			}
		}
	}
}
