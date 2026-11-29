using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class roleInfo : IMessage<roleInfo>, IMessage, IEquatable<roleInfo>, IDeepCloneable<roleInfo>, IBufferMessage
{
	private static readonly MessageParser<roleInfo> _parser = new MessageParser<roleInfo>((Func<roleInfo>)(() => new roleInfo()));

	private UnknownFieldSet _unknownFields;

	public const int RoleIdFieldNumber = 1;

	private int roleId_;

	public const int NameFieldNumber = 2;

	private string name_ = "";

	public const int LevelFieldNumber = 3;

	private int level_;

	public const int ExpFieldNumber = 4;

	private int exp_;

	public const int BreakthroughFieldNumber = 5;

	private int breakthrough_;

	public const int SkillsFieldNumber = 6;

	private static readonly FieldCodec<ArrayIntInt> _repeated_skills_codec = FieldCodec.ForMessage<ArrayIntInt>(50u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> skills_ = new RepeatedField<ArrayIntInt>();

	public const int PhantomFieldNumber = 7;

	private static readonly FieldCodec<ArrayIntInt> _repeated_phantom_codec = FieldCodec.ForMessage<ArrayIntInt>(58u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> phantom_ = new RepeatedField<ArrayIntInt>();

	public const int StarFieldNumber = 8;

	private int star_;

	public const int FavorFieldNumber = 10;

	private int favor_;

	public const int ResonFieldNumber = 11;

	private static readonly FieldCodec<ResonInfo> _repeated_reson_codec = FieldCodec.ForMessage<ResonInfo>(90u, ResonInfo.Parser);

	private readonly RepeatedField<ResonInfo> reson_ = new RepeatedField<ResonInfo>();

	public const int CurModelFieldNumber = 12;

	private int curModel_;

	public const int ModelsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_models_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> models_ = new RepeatedField<int>();

	public const int BasePropFieldNumber = 14;

	private static readonly FieldCodec<ArrayIntInt> _repeated_baseProp_codec = FieldCodec.ForMessage<ArrayIntInt>(114u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> baseProp_ = new RepeatedField<ArrayIntInt>();

	public const int AddPropFieldNumber = 15;

	private static readonly FieldCodec<ArrayIntInt> _repeated_addProp_codec = FieldCodec.ForMessage<ArrayIntInt>(122u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> addProp_ = new RepeatedField<ArrayIntInt>();

	public const int CreateTimeFieldNumber = 17;

	private uint createTime_;

	public const int SkillNodeStateFieldNumber = 19;

	private static readonly FieldCodec<ArraySkillNode> _repeated_skillNodeState_codec = FieldCodec.ForMessage<ArraySkillNode>(154u, ArraySkillNode.Parser);

	private readonly RepeatedField<ArraySkillNode> skillNodeState_ = new RepeatedField<ArraySkillNode>();

	public const int ResonantChainGroupIndexFieldNumber = 20;

	private int resonantChainGroupIndex_;

	public const int SkinIdFieldNumber = 21;

	private int skinId_;

	public const int EnableSelfBgmFieldNumber = 22;

	private bool enableSelfBgm_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<roleInfo> Parser => _parser;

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
	public RepeatedField<ArrayIntInt> Skills => skills_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> Phantom => phantom_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Star
	{
		get
		{
			return star_;
		}
		set
		{
			star_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Favor
	{
		get
		{
			return favor_;
		}
		set
		{
			favor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ResonInfo> Reson => reson_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurModel
	{
		get
		{
			return curModel_;
		}
		set
		{
			curModel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Models => models_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> BaseProp => baseProp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> AddProp => addProp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CreateTime
	{
		get
		{
			return createTime_;
		}
		set
		{
			createTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArraySkillNode> SkillNodeState => skillNodeState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ResonantChainGroupIndex
	{
		get
		{
			return resonantChainGroupIndex_;
		}
		set
		{
			resonantChainGroupIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkinId
	{
		get
		{
			return skinId_;
		}
		set
		{
			skinId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EnableSelfBgm
	{
		get
		{
			return enableSelfBgm_;
		}
		set
		{
			enableSelfBgm_ = value;
		}
	}

	public static roleInfo Create()
	{
		return new roleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public roleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public roleInfo(roleInfo other)
		: this()
	{
		roleId_ = other.roleId_;
		name_ = other.name_;
		level_ = other.level_;
		exp_ = other.exp_;
		breakthrough_ = other.breakthrough_;
		skills_ = other.skills_.Clone();
		phantom_ = other.phantom_.Clone();
		star_ = other.star_;
		favor_ = other.favor_;
		reson_ = other.reson_.Clone();
		curModel_ = other.curModel_;
		models_ = other.models_.Clone();
		baseProp_ = other.baseProp_.Clone();
		addProp_ = other.addProp_.Clone();
		createTime_ = other.createTime_;
		skillNodeState_ = other.skillNodeState_.Clone();
		resonantChainGroupIndex_ = other.resonantChainGroupIndex_;
		skinId_ = other.skinId_;
		enableSelfBgm_ = other.enableSelfBgm_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public roleInfo Clone()
	{
		return new roleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as roleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(roleInfo other)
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
		if (Name != other.Name)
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
		if (!skills_.Equals(other.skills_))
		{
			return false;
		}
		if (!phantom_.Equals(other.phantom_))
		{
			return false;
		}
		if (Star != other.Star)
		{
			return false;
		}
		if (Favor != other.Favor)
		{
			return false;
		}
		if (!reson_.Equals(other.reson_))
		{
			return false;
		}
		if (CurModel != other.CurModel)
		{
			return false;
		}
		if (!models_.Equals(other.models_))
		{
			return false;
		}
		if (!baseProp_.Equals(other.baseProp_))
		{
			return false;
		}
		if (!addProp_.Equals(other.addProp_))
		{
			return false;
		}
		if (CreateTime != other.CreateTime)
		{
			return false;
		}
		if (!skillNodeState_.Equals(other.skillNodeState_))
		{
			return false;
		}
		if (ResonantChainGroupIndex != other.ResonantChainGroupIndex)
		{
			return false;
		}
		if (SkinId != other.SkinId)
		{
			return false;
		}
		if (EnableSelfBgm != other.EnableSelfBgm)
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
		if (Name.Length != 0)
		{
			num ^= Name.GetHashCode();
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
		num ^= ((object)skills_).GetHashCode();
		num ^= ((object)phantom_).GetHashCode();
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		if (Favor != 0)
		{
			num ^= Favor.GetHashCode();
		}
		num ^= ((object)reson_).GetHashCode();
		if (CurModel != 0)
		{
			num ^= CurModel.GetHashCode();
		}
		num ^= ((object)models_).GetHashCode();
		num ^= ((object)baseProp_).GetHashCode();
		num ^= ((object)addProp_).GetHashCode();
		if (CreateTime != 0)
		{
			num ^= CreateTime.GetHashCode();
		}
		num ^= ((object)skillNodeState_).GetHashCode();
		if (ResonantChainGroupIndex != 0)
		{
			num ^= ResonantChainGroupIndex.GetHashCode();
		}
		if (SkinId != 0)
		{
			num ^= SkinId.GetHashCode();
		}
		if (EnableSelfBgm)
		{
			num ^= EnableSelfBgm.GetHashCode();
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
		if (RoleId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoleId);
		}
		if (Name.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(Name);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Level);
		}
		if (Exp != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Exp);
		}
		if (Breakthrough != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Breakthrough);
		}
		skills_.WriteTo(ref output, _repeated_skills_codec);
		phantom_.WriteTo(ref output, _repeated_phantom_codec);
		if (Star != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Star);
		}
		if (Favor != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(Favor);
		}
		reson_.WriteTo(ref output, _repeated_reson_codec);
		if (CurModel != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(CurModel);
		}
		models_.WriteTo(ref output, _repeated_models_codec);
		baseProp_.WriteTo(ref output, _repeated_baseProp_codec);
		addProp_.WriteTo(ref output, _repeated_addProp_codec);
		if (CreateTime != 0)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteUInt32(CreateTime);
		}
		skillNodeState_.WriteTo(ref output, _repeated_skillNodeState_codec);
		if (ResonantChainGroupIndex != 0)
		{
			output.WriteRawTag((byte)160, (byte)1);
			output.WriteInt32(ResonantChainGroupIndex);
		}
		if (SkinId != 0)
		{
			output.WriteRawTag((byte)168, (byte)1);
			output.WriteInt32(SkinId);
		}
		if (EnableSelfBgm)
		{
			output.WriteRawTag((byte)176, (byte)1);
			output.WriteBool(EnableSelfBgm);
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
		if (RoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoleId);
		}
		if (Name.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Name);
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
		num += skills_.CalculateSize(_repeated_skills_codec);
		num += phantom_.CalculateSize(_repeated_phantom_codec);
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		if (Favor != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Favor);
		}
		num += reson_.CalculateSize(_repeated_reson_codec);
		if (CurModel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurModel);
		}
		num += models_.CalculateSize(_repeated_models_codec);
		num += baseProp_.CalculateSize(_repeated_baseProp_codec);
		num += addProp_.CalculateSize(_repeated_addProp_codec);
		if (CreateTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CreateTime);
		}
		num += skillNodeState_.CalculateSize(_repeated_skillNodeState_codec);
		if (ResonantChainGroupIndex != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ResonantChainGroupIndex);
		}
		if (SkinId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkinId);
		}
		if (EnableSelfBgm)
		{
			num += 3;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(roleInfo other)
	{
		if (other != null)
		{
			if (other.RoleId != 0)
			{
				RoleId = other.RoleId;
			}
			if (other.Name.Length != 0)
			{
				Name = other.Name;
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
			skills_.Add((IEnumerable<ArrayIntInt>)other.skills_);
			phantom_.Add((IEnumerable<ArrayIntInt>)other.phantom_);
			if (other.Star != 0)
			{
				Star = other.Star;
			}
			if (other.Favor != 0)
			{
				Favor = other.Favor;
			}
			reson_.Add((IEnumerable<ResonInfo>)other.reson_);
			if (other.CurModel != 0)
			{
				CurModel = other.CurModel;
			}
			models_.Add((IEnumerable<int>)other.models_);
			baseProp_.Add((IEnumerable<ArrayIntInt>)other.baseProp_);
			addProp_.Add((IEnumerable<ArrayIntInt>)other.addProp_);
			if (other.CreateTime != 0)
			{
				CreateTime = other.CreateTime;
			}
			skillNodeState_.Add((IEnumerable<ArraySkillNode>)other.skillNodeState_);
			if (other.ResonantChainGroupIndex != 0)
			{
				ResonantChainGroupIndex = other.ResonantChainGroupIndex;
			}
			if (other.SkinId != 0)
			{
				SkinId = other.SkinId;
			}
			if (other.EnableSelfBgm)
			{
				EnableSelfBgm = other.EnableSelfBgm;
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
				RoleId = input.ReadInt32();
				break;
			case 18u:
				Name = input.ReadString();
				break;
			case 24u:
				Level = input.ReadInt32();
				break;
			case 32u:
				Exp = input.ReadInt32();
				break;
			case 40u:
				Breakthrough = input.ReadInt32();
				break;
			case 50u:
				skills_.AddEntriesFrom(ref input, _repeated_skills_codec);
				break;
			case 58u:
				phantom_.AddEntriesFrom(ref input, _repeated_phantom_codec);
				break;
			case 64u:
				Star = input.ReadInt32();
				break;
			case 80u:
				Favor = input.ReadInt32();
				break;
			case 90u:
				reson_.AddEntriesFrom(ref input, _repeated_reson_codec);
				break;
			case 96u:
				CurModel = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				models_.AddEntriesFrom(ref input, _repeated_models_codec);
				break;
			case 114u:
				baseProp_.AddEntriesFrom(ref input, _repeated_baseProp_codec);
				break;
			case 122u:
				addProp_.AddEntriesFrom(ref input, _repeated_addProp_codec);
				break;
			case 136u:
				CreateTime = input.ReadUInt32();
				break;
			case 154u:
				skillNodeState_.AddEntriesFrom(ref input, _repeated_skillNodeState_codec);
				break;
			case 160u:
				ResonantChainGroupIndex = input.ReadInt32();
				break;
			case 168u:
				SkinId = input.ReadInt32();
				break;
			case 176u:
				EnableSelfBgm = input.ReadBool();
				break;
			}
		}
	}
}
