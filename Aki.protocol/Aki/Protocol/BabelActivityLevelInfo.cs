using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BabelActivityLevelInfo : IMessage<BabelActivityLevelInfo>, IMessage, IEquatable<BabelActivityLevelInfo>, IDeepCloneable<BabelActivityLevelInfo>, IBufferMessage
{
	private static readonly MessageParser<BabelActivityLevelInfo> _parser = new MessageParser<BabelActivityLevelInfo>((Func<BabelActivityLevelInfo>)(() => new BabelActivityLevelInfo()));

	private UnknownFieldSet _unknownFields;

	public const int LevelsIdFieldNumber = 1;

	private int levelsId_;

	public const int UnlockTimeFieldNumber = 2;

	private long unlockTime_;

	public const int BabelDeTermIdFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_babelDeTermId_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> babelDeTermId_ = new RepeatedField<int>();

	public const int LimitWeaponTypesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_limitWeaponTypes_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> limitWeaponTypes_ = new RepeatedField<int>();

	public const int BuffSelectionFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_buffSelection_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> buffSelection_ = new RepeatedField<int>();

	public const int RoleSelectionFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_roleSelection_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> roleSelection_ = new RepeatedField<int>();

	public const int PassStarFieldNumber = 7;

	private int passStar_;

	public const int IsFinishedFieldNumber = 8;

	private bool isFinished_;

	public const int MaxPassRoleSelectionFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_maxPassRoleSelection_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> maxPassRoleSelection_ = new RepeatedField<int>();

	public const int MaxPassBuffSelectionFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_maxPassBuffSelection_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> maxPassBuffSelection_ = new RepeatedField<int>();

	public const int MaxPassStarFieldNumber = 11;

	private int maxPassStar_;

	public const int SkillBranchIdFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_skillBranchId_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> skillBranchId_ = new RepeatedField<int>();

	public const int MaxPassUseTimeFieldNumber = 13;

	private int maxPassUseTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BabelActivityLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelsId
	{
		get
		{
			return levelsId_;
		}
		set
		{
			levelsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTime
	{
		get
		{
			return unlockTime_;
		}
		set
		{
			unlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BabelDeTermId => babelDeTermId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LimitWeaponTypes => limitWeaponTypes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> BuffSelection => buffSelection_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoleSelection => roleSelection_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PassStar
	{
		get
		{
			return passStar_;
		}
		set
		{
			passStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFinished
	{
		get
		{
			return isFinished_;
		}
		set
		{
			isFinished_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MaxPassRoleSelection => maxPassRoleSelection_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MaxPassBuffSelection => maxPassBuffSelection_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxPassStar
	{
		get
		{
			return maxPassStar_;
		}
		set
		{
			maxPassStar_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SkillBranchId => skillBranchId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxPassUseTime
	{
		get
		{
			return maxPassUseTime_;
		}
		set
		{
			maxPassUseTime_ = value;
		}
	}

	public static BabelActivityLevelInfo Create()
	{
		return new BabelActivityLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityLevelInfo(BabelActivityLevelInfo other)
		: this()
	{
		levelsId_ = other.levelsId_;
		unlockTime_ = other.unlockTime_;
		babelDeTermId_ = other.babelDeTermId_.Clone();
		limitWeaponTypes_ = other.limitWeaponTypes_.Clone();
		buffSelection_ = other.buffSelection_.Clone();
		roleSelection_ = other.roleSelection_.Clone();
		passStar_ = other.passStar_;
		isFinished_ = other.isFinished_;
		maxPassRoleSelection_ = other.maxPassRoleSelection_.Clone();
		maxPassBuffSelection_ = other.maxPassBuffSelection_.Clone();
		maxPassStar_ = other.maxPassStar_;
		skillBranchId_ = other.skillBranchId_.Clone();
		maxPassUseTime_ = other.maxPassUseTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BabelActivityLevelInfo Clone()
	{
		return new BabelActivityLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BabelActivityLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BabelActivityLevelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelsId != other.LevelsId)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (!babelDeTermId_.Equals(other.babelDeTermId_))
		{
			return false;
		}
		if (!limitWeaponTypes_.Equals(other.limitWeaponTypes_))
		{
			return false;
		}
		if (!buffSelection_.Equals(other.buffSelection_))
		{
			return false;
		}
		if (!roleSelection_.Equals(other.roleSelection_))
		{
			return false;
		}
		if (PassStar != other.PassStar)
		{
			return false;
		}
		if (IsFinished != other.IsFinished)
		{
			return false;
		}
		if (!maxPassRoleSelection_.Equals(other.maxPassRoleSelection_))
		{
			return false;
		}
		if (!maxPassBuffSelection_.Equals(other.maxPassBuffSelection_))
		{
			return false;
		}
		if (MaxPassStar != other.MaxPassStar)
		{
			return false;
		}
		if (!skillBranchId_.Equals(other.skillBranchId_))
		{
			return false;
		}
		if (MaxPassUseTime != other.MaxPassUseTime)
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
		if (LevelsId != 0)
		{
			num ^= LevelsId.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		num ^= ((object)babelDeTermId_).GetHashCode();
		num ^= ((object)limitWeaponTypes_).GetHashCode();
		num ^= ((object)buffSelection_).GetHashCode();
		num ^= ((object)roleSelection_).GetHashCode();
		if (PassStar != 0)
		{
			num ^= PassStar.GetHashCode();
		}
		if (IsFinished)
		{
			num ^= IsFinished.GetHashCode();
		}
		num ^= ((object)maxPassRoleSelection_).GetHashCode();
		num ^= ((object)maxPassBuffSelection_).GetHashCode();
		if (MaxPassStar != 0)
		{
			num ^= MaxPassStar.GetHashCode();
		}
		num ^= ((object)skillBranchId_).GetHashCode();
		if (MaxPassUseTime != 0)
		{
			num ^= MaxPassUseTime.GetHashCode();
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
		if (LevelsId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelsId);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(UnlockTime);
		}
		babelDeTermId_.WriteTo(ref output, _repeated_babelDeTermId_codec);
		limitWeaponTypes_.WriteTo(ref output, _repeated_limitWeaponTypes_codec);
		buffSelection_.WriteTo(ref output, _repeated_buffSelection_codec);
		roleSelection_.WriteTo(ref output, _repeated_roleSelection_codec);
		if (PassStar != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(PassStar);
		}
		if (IsFinished)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsFinished);
		}
		maxPassRoleSelection_.WriteTo(ref output, _repeated_maxPassRoleSelection_codec);
		maxPassBuffSelection_.WriteTo(ref output, _repeated_maxPassBuffSelection_codec);
		if (MaxPassStar != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(MaxPassStar);
		}
		skillBranchId_.WriteTo(ref output, _repeated_skillBranchId_codec);
		if (MaxPassUseTime != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(MaxPassUseTime);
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
		if (LevelsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelsId);
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		num += babelDeTermId_.CalculateSize(_repeated_babelDeTermId_codec);
		num += limitWeaponTypes_.CalculateSize(_repeated_limitWeaponTypes_codec);
		num += buffSelection_.CalculateSize(_repeated_buffSelection_codec);
		num += roleSelection_.CalculateSize(_repeated_roleSelection_codec);
		if (PassStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassStar);
		}
		if (IsFinished)
		{
			num += 2;
		}
		num += maxPassRoleSelection_.CalculateSize(_repeated_maxPassRoleSelection_codec);
		num += maxPassBuffSelection_.CalculateSize(_repeated_maxPassBuffSelection_codec);
		if (MaxPassStar != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxPassStar);
		}
		num += skillBranchId_.CalculateSize(_repeated_skillBranchId_codec);
		if (MaxPassUseTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxPassUseTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BabelActivityLevelInfo other)
	{
		if (other != null)
		{
			if (other.LevelsId != 0)
			{
				LevelsId = other.LevelsId;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			babelDeTermId_.Add((IEnumerable<int>)other.babelDeTermId_);
			limitWeaponTypes_.Add((IEnumerable<int>)other.limitWeaponTypes_);
			buffSelection_.Add((IEnumerable<int>)other.buffSelection_);
			roleSelection_.Add((IEnumerable<int>)other.roleSelection_);
			if (other.PassStar != 0)
			{
				PassStar = other.PassStar;
			}
			if (other.IsFinished)
			{
				IsFinished = other.IsFinished;
			}
			maxPassRoleSelection_.Add((IEnumerable<int>)other.maxPassRoleSelection_);
			maxPassBuffSelection_.Add((IEnumerable<int>)other.maxPassBuffSelection_);
			if (other.MaxPassStar != 0)
			{
				MaxPassStar = other.MaxPassStar;
			}
			skillBranchId_.Add((IEnumerable<int>)other.skillBranchId_);
			if (other.MaxPassUseTime != 0)
			{
				MaxPassUseTime = other.MaxPassUseTime;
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
				LevelsId = input.ReadInt32();
				break;
			case 16u:
				UnlockTime = input.ReadInt64();
				break;
			case 24u:
			case 26u:
				babelDeTermId_.AddEntriesFrom(ref input, _repeated_babelDeTermId_codec);
				break;
			case 32u:
			case 34u:
				limitWeaponTypes_.AddEntriesFrom(ref input, _repeated_limitWeaponTypes_codec);
				break;
			case 40u:
			case 42u:
				buffSelection_.AddEntriesFrom(ref input, _repeated_buffSelection_codec);
				break;
			case 48u:
			case 50u:
				roleSelection_.AddEntriesFrom(ref input, _repeated_roleSelection_codec);
				break;
			case 56u:
				PassStar = input.ReadInt32();
				break;
			case 64u:
				IsFinished = input.ReadBool();
				break;
			case 72u:
			case 74u:
				maxPassRoleSelection_.AddEntriesFrom(ref input, _repeated_maxPassRoleSelection_codec);
				break;
			case 80u:
			case 82u:
				maxPassBuffSelection_.AddEntriesFrom(ref input, _repeated_maxPassBuffSelection_codec);
				break;
			case 88u:
				MaxPassStar = input.ReadInt32();
				break;
			case 96u:
			case 98u:
				skillBranchId_.AddEntriesFrom(ref input, _repeated_skillBranchId_codec);
				break;
			case 104u:
				MaxPassUseTime = input.ReadInt32();
				break;
			}
		}
	}
}
