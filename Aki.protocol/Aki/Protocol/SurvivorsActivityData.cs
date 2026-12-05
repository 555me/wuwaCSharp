using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SurvivorsActivityData : IMessage<SurvivorsActivityData>, IMessage, IEquatable<SurvivorsActivityData>, IDeepCloneable<SurvivorsActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NormalTaskDataFieldNumber = 1;

	private ActivityTaskData normalTaskData_;

	public const int ScoreTaskDatasFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_scoreTaskDatas_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> scoreTaskDatas_ = new RepeatedField<int>();

	public const int UnlockWeaponHandBooksFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockWeaponHandBooks_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockWeaponHandBooks_ = new RepeatedField<int>();

	public const int UnlockRoleHandBooksFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unlockRoleHandBooks_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unlockRoleHandBooks_ = new RepeatedField<int>();

	public const int UnlockItemHandBooksFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_unlockItemHandBooks_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> unlockItemHandBooks_ = new RepeatedField<int>();

	public const int TalentSkillDictFieldNumber = 6;

	private static readonly Codec<int, int> _map_talentSkillDict_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 50u);

	private readonly MapField<int, int> talentSkillDict_ = new MapField<int, int>();

	public const int SurvivorsChallengeInfosFieldNumber = 7;

	private static readonly FieldCodec<SurvivorsChallengeInfo> _repeated_survivorsChallengeInfos_codec = FieldCodec.ForMessage<SurvivorsChallengeInfo>(58u, SurvivorsChallengeInfo.Parser);

	private readonly RepeatedField<SurvivorsChallengeInfo> survivorsChallengeInfos_ = new RepeatedField<SurvivorsChallengeInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityTaskData NormalTaskData
	{
		get
		{
			return normalTaskData_;
		}
		set
		{
			normalTaskData_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ScoreTaskDatas => scoreTaskDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockWeaponHandBooks => unlockWeaponHandBooks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockRoleHandBooks => unlockRoleHandBooks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockItemHandBooks => unlockItemHandBooks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> TalentSkillDict => talentSkillDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SurvivorsChallengeInfo> SurvivorsChallengeInfos => survivorsChallengeInfos_;

	public static SurvivorsActivityData Create()
	{
		return new SurvivorsActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsActivityData(SurvivorsActivityData other)
		: this()
	{
		normalTaskData_ = ((other.normalTaskData_ != null) ? other.normalTaskData_.Clone() : null);
		scoreTaskDatas_ = other.scoreTaskDatas_.Clone();
		unlockWeaponHandBooks_ = other.unlockWeaponHandBooks_.Clone();
		unlockRoleHandBooks_ = other.unlockRoleHandBooks_.Clone();
		unlockItemHandBooks_ = other.unlockItemHandBooks_.Clone();
		talentSkillDict_ = other.talentSkillDict_.Clone();
		survivorsChallengeInfos_ = other.survivorsChallengeInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SurvivorsActivityData Clone()
	{
		return new SurvivorsActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SurvivorsActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SurvivorsActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(NormalTaskData, other.NormalTaskData))
		{
			return false;
		}
		if (!scoreTaskDatas_.Equals(other.scoreTaskDatas_))
		{
			return false;
		}
		if (!unlockWeaponHandBooks_.Equals(other.unlockWeaponHandBooks_))
		{
			return false;
		}
		if (!unlockRoleHandBooks_.Equals(other.unlockRoleHandBooks_))
		{
			return false;
		}
		if (!unlockItemHandBooks_.Equals(other.unlockItemHandBooks_))
		{
			return false;
		}
		if (!TalentSkillDict.Equals(other.TalentSkillDict))
		{
			return false;
		}
		if (!survivorsChallengeInfos_.Equals(other.survivorsChallengeInfos_))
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
		if (normalTaskData_ != null)
		{
			num ^= NormalTaskData.GetHashCode();
		}
		num ^= ((object)scoreTaskDatas_).GetHashCode();
		num ^= ((object)unlockWeaponHandBooks_).GetHashCode();
		num ^= ((object)unlockRoleHandBooks_).GetHashCode();
		num ^= ((object)unlockItemHandBooks_).GetHashCode();
		num ^= ((object)TalentSkillDict).GetHashCode();
		num ^= ((object)survivorsChallengeInfos_).GetHashCode();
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
		if (normalTaskData_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)NormalTaskData);
		}
		scoreTaskDatas_.WriteTo(ref output, _repeated_scoreTaskDatas_codec);
		unlockWeaponHandBooks_.WriteTo(ref output, _repeated_unlockWeaponHandBooks_codec);
		unlockRoleHandBooks_.WriteTo(ref output, _repeated_unlockRoleHandBooks_codec);
		unlockItemHandBooks_.WriteTo(ref output, _repeated_unlockItemHandBooks_codec);
		talentSkillDict_.WriteTo(ref output, _map_talentSkillDict_codec);
		survivorsChallengeInfos_.WriteTo(ref output, _repeated_survivorsChallengeInfos_codec);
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
		if (normalTaskData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)NormalTaskData);
		}
		num += scoreTaskDatas_.CalculateSize(_repeated_scoreTaskDatas_codec);
		num += unlockWeaponHandBooks_.CalculateSize(_repeated_unlockWeaponHandBooks_codec);
		num += unlockRoleHandBooks_.CalculateSize(_repeated_unlockRoleHandBooks_codec);
		num += unlockItemHandBooks_.CalculateSize(_repeated_unlockItemHandBooks_codec);
		num += talentSkillDict_.CalculateSize(_map_talentSkillDict_codec);
		num += survivorsChallengeInfos_.CalculateSize(_repeated_survivorsChallengeInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SurvivorsActivityData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.normalTaskData_ != null)
		{
			if (normalTaskData_ == null)
			{
				NormalTaskData = new ActivityTaskData();
			}
			NormalTaskData.MergeFrom(other.NormalTaskData);
		}
		scoreTaskDatas_.Add((IEnumerable<int>)other.scoreTaskDatas_);
		unlockWeaponHandBooks_.Add((IEnumerable<int>)other.unlockWeaponHandBooks_);
		unlockRoleHandBooks_.Add((IEnumerable<int>)other.unlockRoleHandBooks_);
		unlockItemHandBooks_.Add((IEnumerable<int>)other.unlockItemHandBooks_);
		talentSkillDict_.MergeFrom((IDictionary<int, int>)other.talentSkillDict_);
		survivorsChallengeInfos_.Add((IEnumerable<SurvivorsChallengeInfo>)other.survivorsChallengeInfos_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				if (normalTaskData_ == null)
				{
					NormalTaskData = new ActivityTaskData();
				}
				input.ReadMessage((IMessage)(object)NormalTaskData);
				break;
			case 16u:
			case 18u:
				scoreTaskDatas_.AddEntriesFrom(ref input, _repeated_scoreTaskDatas_codec);
				break;
			case 24u:
			case 26u:
				unlockWeaponHandBooks_.AddEntriesFrom(ref input, _repeated_unlockWeaponHandBooks_codec);
				break;
			case 32u:
			case 34u:
				unlockRoleHandBooks_.AddEntriesFrom(ref input, _repeated_unlockRoleHandBooks_codec);
				break;
			case 40u:
			case 42u:
				unlockItemHandBooks_.AddEntriesFrom(ref input, _repeated_unlockItemHandBooks_codec);
				break;
			case 50u:
				talentSkillDict_.AddEntriesFrom(ref input, _map_talentSkillDict_codec);
				break;
			case 58u:
				survivorsChallengeInfos_.AddEntriesFrom(ref input, _repeated_survivorsChallengeInfos_codec);
				break;
			}
		}
	}
}
