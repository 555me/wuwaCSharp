using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SrvFighterInfo : IMessage<SrvFighterInfo>, IMessage, IEquatable<SrvFighterInfo>, IDeepCloneable<SrvFighterInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int ExpFieldNumber = 3;

	private int exp_;

	public const int BreakthroughFieldNumber = 4;

	private int breakthrough_;

	public const int PropDataListFieldNumber = 5;

	private static readonly FieldCodec<PropConfig> _repeated_propDataList_codec = FieldCodec.ForMessage<PropConfig>(42u, PropConfig.Parser);

	private readonly RepeatedField<PropConfig> propDataList_ = new RepeatedField<PropConfig>();

	public const int SrvFighterSkillInfoFieldNumber = 6;

	private static readonly FieldCodec<SrvFighterSkillInfo> _repeated_srvFighterSkillInfo_codec = FieldCodec.ForMessage<SrvFighterSkillInfo>(50u, Aki.Protocol.SrvFighterSkillInfo.Parser);

	private readonly RepeatedField<SrvFighterSkillInfo> srvFighterSkillInfo_ = new RepeatedField<SrvFighterSkillInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleId
	{
		get
		{
			return roleId_;
		}
		set
		{
			roleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Exp
	{
		get
		{
			return exp_;
		}
		set
		{
			exp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Breakthrough
	{
		get
		{
			return breakthrough_;
		}
		set
		{
			breakthrough_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PropConfig> PropDataList => propDataList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SrvFighterSkillInfo> SrvFighterSkillInfo => srvFighterSkillInfo_;

	public static SrvFighterInfo Create()
	{
		return new SrvFighterInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SrvFighterInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SrvFighterInfo(SrvFighterInfo other)
		: this()
	{
		roleId_ = other.roleId_;
		level_ = other.level_;
		exp_ = other.exp_;
		breakthrough_ = other.breakthrough_;
		propDataList_ = other.propDataList_.Clone();
		srvFighterSkillInfo_ = other.srvFighterSkillInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SrvFighterInfo Clone()
	{
		return new SrvFighterInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SrvFighterInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SrvFighterInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoleId != other.RoleId)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (Exp != other.Exp)
		{
			return false;
		}
		if (Breakthrough != other.Breakthrough)
		{
			return false;
		}
		if (!propDataList_.Equals(other.propDataList_))
		{
			return false;
		}
		if (!srvFighterSkillInfo_.Equals(other.srvFighterSkillInfo_))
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
		if (RoleId != 0)
		{
			num ^= RoleId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (Exp != 0)
		{
			num ^= Exp.GetHashCode();
		}
		if (Breakthrough != 0)
		{
			num ^= Breakthrough.GetHashCode();
		}
		num ^= ((object)propDataList_).GetHashCode();
		num ^= ((object)srvFighterSkillInfo_).GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleId);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Exp);
		}
		if (Breakthrough != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Breakthrough);
		}
		propDataList_.WriteTo(ref output, _repeated_propDataList_codec);
		srvFighterSkillInfo_.WriteTo(ref output, _repeated_srvFighterSkillInfo_codec);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (Exp != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Exp);
		}
		if (Breakthrough != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Breakthrough);
		}
		num += propDataList_.CalculateSize(_repeated_propDataList_codec);
		num += srvFighterSkillInfo_.CalculateSize(_repeated_srvFighterSkillInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SrvFighterInfo other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.Exp != 0)
			{
				Exp = other.Exp;
			}
			if (other.Breakthrough != 0)
			{
				Breakthrough = other.Breakthrough;
			}
			propDataList_.Add((IEnumerable<PropConfig>)other.propDataList_);
			srvFighterSkillInfo_.Add((IEnumerable<SrvFighterSkillInfo>)other.srvFighterSkillInfo_);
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
				RoleId = input.ReadInt32();
				break;
			case 16u:
				Level = input.ReadInt32();
				break;
			case 24u:
				Exp = input.ReadInt32();
				break;
			case 32u:
				Breakthrough = input.ReadInt32();
				break;
			case 42u:
				propDataList_.AddEntriesFrom(ref input, _repeated_propDataList_codec);
				break;
			case 50u:
				srvFighterSkillInfo_.AddEntriesFrom(ref input, _repeated_srvFighterSkillInfo_codec);
				break;
			}
		}
	}
}
