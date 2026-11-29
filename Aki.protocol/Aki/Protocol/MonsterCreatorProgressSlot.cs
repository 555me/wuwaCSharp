using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MonsterCreatorProgressSlot : IMessage<MonsterCreatorProgressSlot>, IMessage, IEquatable<MonsterCreatorProgressSlot>, IDeepCloneable<MonsterCreatorProgressSlot>, IBufferMessage
{
	private static readonly MessageParser<MonsterCreatorProgressSlot> _parser = new MessageParser<MonsterCreatorProgressSlot>((Func<MonsterCreatorProgressSlot>)(() => new MonsterCreatorProgressSlot()));

	private UnknownFieldSet _unknownFields;

	public const int WaveIdFieldNumber = 1;

	private int waveId_;

	public const int KillMonIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_killMonIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> killMonIds_ = new RepeatedField<int>();

	public const int CurrentWaveEndTimeFieldNumber = 3;

	private int currentWaveEndTime_;

	public const int SpawnStepTypeFieldNumber = 4;

	private int spawnStepType_;

	public const int CreatorEntityConfigIdFieldNumber = 5;

	private int creatorEntityConfigId_;

	public const int MonsterInfoFieldNumber = 6;

	private static readonly FieldCodec<SceneMonsterCreatedMonsterInfo> _repeated_monsterInfo_codec = FieldCodec.ForMessage<SceneMonsterCreatedMonsterInfo>(50u, SceneMonsterCreatedMonsterInfo.Parser);

	private readonly RepeatedField<SceneMonsterCreatedMonsterInfo> monsterInfo_ = new RepeatedField<SceneMonsterCreatedMonsterInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MonsterCreatorProgressSlot> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WaveId
	{
		get
		{
			return waveId_;
		}
		set
		{
			waveId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> KillMonIds => killMonIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrentWaveEndTime
	{
		get
		{
			return currentWaveEndTime_;
		}
		set
		{
			currentWaveEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpawnStepType
	{
		get
		{
			return spawnStepType_;
		}
		set
		{
			spawnStepType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CreatorEntityConfigId
	{
		get
		{
			return creatorEntityConfigId_;
		}
		set
		{
			creatorEntityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SceneMonsterCreatedMonsterInfo> MonsterInfo => monsterInfo_;

	public static MonsterCreatorProgressSlot Create()
	{
		return new MonsterCreatorProgressSlot();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterCreatorProgressSlot()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterCreatorProgressSlot(MonsterCreatorProgressSlot other)
		: this()
	{
		waveId_ = other.waveId_;
		killMonIds_ = other.killMonIds_.Clone();
		currentWaveEndTime_ = other.currentWaveEndTime_;
		spawnStepType_ = other.spawnStepType_;
		creatorEntityConfigId_ = other.creatorEntityConfigId_;
		monsterInfo_ = other.monsterInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterCreatorProgressSlot Clone()
	{
		return new MonsterCreatorProgressSlot(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MonsterCreatorProgressSlot);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MonsterCreatorProgressSlot other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (WaveId != other.WaveId)
		{
			return false;
		}
		if (!killMonIds_.Equals(other.killMonIds_))
		{
			return false;
		}
		if (CurrentWaveEndTime != other.CurrentWaveEndTime)
		{
			return false;
		}
		if (SpawnStepType != other.SpawnStepType)
		{
			return false;
		}
		if (CreatorEntityConfigId != other.CreatorEntityConfigId)
		{
			return false;
		}
		if (!monsterInfo_.Equals(other.monsterInfo_))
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
		if (WaveId != 0)
		{
			num ^= WaveId.GetHashCode();
		}
		num ^= ((object)killMonIds_).GetHashCode();
		if (CurrentWaveEndTime != 0)
		{
			num ^= CurrentWaveEndTime.GetHashCode();
		}
		if (SpawnStepType != 0)
		{
			num ^= SpawnStepType.GetHashCode();
		}
		if (CreatorEntityConfigId != 0)
		{
			num ^= CreatorEntityConfigId.GetHashCode();
		}
		num ^= ((object)monsterInfo_).GetHashCode();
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
		if (WaveId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WaveId);
		}
		killMonIds_.WriteTo(ref output, _repeated_killMonIds_codec);
		if (CurrentWaveEndTime != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurrentWaveEndTime);
		}
		if (SpawnStepType != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(SpawnStepType);
		}
		if (CreatorEntityConfigId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(CreatorEntityConfigId);
		}
		monsterInfo_.WriteTo(ref output, _repeated_monsterInfo_codec);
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
		if (WaveId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveId);
		}
		num += killMonIds_.CalculateSize(_repeated_killMonIds_codec);
		if (CurrentWaveEndTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentWaveEndTime);
		}
		if (SpawnStepType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpawnStepType);
		}
		if (CreatorEntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CreatorEntityConfigId);
		}
		num += monsterInfo_.CalculateSize(_repeated_monsterInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MonsterCreatorProgressSlot other)
	{
		if (other != null)
		{
			if (other.WaveId != 0)
			{
				WaveId = other.WaveId;
			}
			killMonIds_.Add((IEnumerable<int>)other.killMonIds_);
			if (other.CurrentWaveEndTime != 0)
			{
				CurrentWaveEndTime = other.CurrentWaveEndTime;
			}
			if (other.SpawnStepType != 0)
			{
				SpawnStepType = other.SpawnStepType;
			}
			if (other.CreatorEntityConfigId != 0)
			{
				CreatorEntityConfigId = other.CreatorEntityConfigId;
			}
			monsterInfo_.Add((IEnumerable<SceneMonsterCreatedMonsterInfo>)other.monsterInfo_);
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
				WaveId = input.ReadInt32();
				break;
			case 16u:
			case 18u:
				killMonIds_.AddEntriesFrom(ref input, _repeated_killMonIds_codec);
				break;
			case 24u:
				CurrentWaveEndTime = input.ReadInt32();
				break;
			case 32u:
				SpawnStepType = input.ReadInt32();
				break;
			case 40u:
				CreatorEntityConfigId = input.ReadInt32();
				break;
			case 50u:
				monsterInfo_.AddEntriesFrom(ref input, _repeated_monsterInfo_codec);
				break;
			}
		}
	}
}
