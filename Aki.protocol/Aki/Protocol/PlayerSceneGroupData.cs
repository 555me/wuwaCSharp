using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PlayerSceneGroupData : IMessage<PlayerSceneGroupData>, IMessage, IEquatable<PlayerSceneGroupData>, IDeepCloneable<PlayerSceneGroupData>, IBufferMessage
{
	private static readonly MessageParser<PlayerSceneGroupData> _parser = new MessageParser<PlayerSceneGroupData>((Func<PlayerSceneGroupData>)(() => new PlayerSceneGroupData()));

	private UnknownFieldSet _unknownFields;

	public const int GroupFieldNumber = 1;

	private int group_;

	public const int FightRoleInfosFieldNumber = 2;

	private static readonly FieldCodec<SceneRoleInformation> _repeated_fightRoleInfos_codec = FieldCodec.ForMessage<SceneRoleInformation>(18u, SceneRoleInformation.Parser);

	private readonly RepeatedField<SceneRoleInformation> fightRoleInfos_ = new RepeatedField<SceneRoleInformation>();

	public const int CurRoleFieldNumber = 3;

	private int curRole_;

	public const int LivingStatusFieldNumber = 4;

	private LivingStatus livingStatus_;

	public const int FixedLocationByCfgFieldNumber = 5;

	private bool fixedLocationByCfg_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PlayerSceneGroupData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Group
	{
		get
		{
			return group_;
		}
		set
		{
			group_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SceneRoleInformation> FightRoleInfos => fightRoleInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurRole
	{
		get
		{
			return curRole_;
		}
		set
		{
			curRole_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivingStatus LivingStatus
	{
		get
		{
			return livingStatus_;
		}
		set
		{
			livingStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FixedLocationByCfg
	{
		get
		{
			return fixedLocationByCfg_;
		}
		set
		{
			fixedLocationByCfg_ = value;
		}
	}

	public static PlayerSceneGroupData Create()
	{
		return new PlayerSceneGroupData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSceneGroupData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSceneGroupData(PlayerSceneGroupData other)
		: this()
	{
		group_ = other.group_;
		fightRoleInfos_ = other.fightRoleInfos_.Clone();
		curRole_ = other.curRole_;
		livingStatus_ = other.livingStatus_;
		fixedLocationByCfg_ = other.fixedLocationByCfg_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlayerSceneGroupData Clone()
	{
		return new PlayerSceneGroupData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlayerSceneGroupData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlayerSceneGroupData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Group != other.Group)
		{
			return false;
		}
		if (!fightRoleInfos_.Equals(other.fightRoleInfos_))
		{
			return false;
		}
		if (CurRole != other.CurRole)
		{
			return false;
		}
		if (LivingStatus != other.LivingStatus)
		{
			return false;
		}
		if (FixedLocationByCfg != other.FixedLocationByCfg)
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
		if (Group != 0)
		{
			num ^= Group.GetHashCode();
		}
		num ^= ((object)fightRoleInfos_).GetHashCode();
		if (CurRole != 0)
		{
			num ^= CurRole.GetHashCode();
		}
		if (LivingStatus != LivingStatus.Alive)
		{
			num ^= LivingStatus.GetHashCode();
		}
		if (FixedLocationByCfg)
		{
			num ^= FixedLocationByCfg.GetHashCode();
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
		if (Group != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Group);
		}
		fightRoleInfos_.WriteTo(ref output, _repeated_fightRoleInfos_codec);
		if (CurRole != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurRole);
		}
		if (LivingStatus != LivingStatus.Alive)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)LivingStatus);
		}
		if (FixedLocationByCfg)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(FixedLocationByCfg);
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
		if (Group != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Group);
		}
		num += fightRoleInfos_.CalculateSize(_repeated_fightRoleInfos_codec);
		if (CurRole != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRole);
		}
		if (LivingStatus != LivingStatus.Alive)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)LivingStatus);
		}
		if (FixedLocationByCfg)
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
	public void MergeFrom(PlayerSceneGroupData other)
	{
		if (other != null)
		{
			if (other.Group != 0)
			{
				Group = other.Group;
			}
			fightRoleInfos_.Add((IEnumerable<SceneRoleInformation>)other.fightRoleInfos_);
			if (other.CurRole != 0)
			{
				CurRole = other.CurRole;
			}
			if (other.LivingStatus != LivingStatus.Alive)
			{
				LivingStatus = other.LivingStatus;
			}
			if (other.FixedLocationByCfg)
			{
				FixedLocationByCfg = other.FixedLocationByCfg;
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
				Group = input.ReadInt32();
				break;
			case 18u:
				fightRoleInfos_.AddEntriesFrom(ref input, _repeated_fightRoleInfos_codec);
				break;
			case 24u:
				CurRole = input.ReadInt32();
				break;
			case 32u:
				LivingStatus = (LivingStatus)input.ReadEnum();
				break;
			case 40u:
				FixedLocationByCfg = input.ReadBool();
				break;
			}
		}
	}
}
