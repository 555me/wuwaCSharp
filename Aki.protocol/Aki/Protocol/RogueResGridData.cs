using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueResGridData : IMessage<RogueResGridData>, IMessage, IEquatable<RogueResGridData>, IDeepCloneable<RogueResGridData>, IBufferMessage
{
	private static readonly MessageParser<RogueResGridData> _parser = new MessageParser<RogueResGridData>((Func<RogueResGridData>)(() => new RogueResGridData()));

	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int IsExploreFieldNumber = 2;

	private bool isExplore_;

	public const int HasVisionFieldNumber = 3;

	private bool hasVision_;

	public const int IsBlockFieldNumber = 4;

	private bool isBlock_;

	public const int PassFieldNumber = 11;

	private bool pass_;

	public const int MapTypeFieldNumber = 5;

	private int mapType_;

	public const int CostFieldNumber = 6;

	private int cost_;

	public const int EventIdFieldNumber = 7;

	private int eventId_;

	public const int RecommondLevelFieldNumber = 8;

	private int recommondLevel_;

	public const int CaptureEffectsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_captureEffects_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> captureEffects_ = new RepeatedField<int>();

	public const int EventCostFieldNumber = 10;

	private int eventCost_;

	public const int PreAwardFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_preAward_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> preAward_ = new RepeatedField<int>();

	public const int CondInfoFieldNumber = 13;

	private CondInfo condInfo_;

	public const int RecommondLevelRangeFieldNumber = 14;

	private int recommondLevelRange_;

	public const int CanSkipBattleFieldNumber = 15;

	private bool canSkipBattle_;

	public const int SkipBattleLvFieldNumber = 16;

	private int skipBattleLv_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueResGridData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsExplore
	{
		get
		{
			return isExplore_;
		}
		set
		{
			isExplore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasVision
	{
		get
		{
			return hasVision_;
		}
		set
		{
			hasVision_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsBlock
	{
		get
		{
			return isBlock_;
		}
		set
		{
			isBlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Pass
	{
		get
		{
			return pass_;
		}
		set
		{
			pass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MapType
	{
		get
		{
			return mapType_;
		}
		set
		{
			mapType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Cost
	{
		get
		{
			return cost_;
		}
		set
		{
			cost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EventId
	{
		get
		{
			return eventId_;
		}
		set
		{
			eventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecommondLevel
	{
		get
		{
			return recommondLevel_;
		}
		set
		{
			recommondLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CaptureEffects => captureEffects_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EventCost
	{
		get
		{
			return eventCost_;
		}
		set
		{
			eventCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PreAward => preAward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CondInfo CondInfo
	{
		get
		{
			return condInfo_;
		}
		set
		{
			condInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecommondLevelRange
	{
		get
		{
			return recommondLevelRange_;
		}
		set
		{
			recommondLevelRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanSkipBattle
	{
		get
		{
			return canSkipBattle_;
		}
		set
		{
			canSkipBattle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkipBattleLv
	{
		get
		{
			return skipBattleLv_;
		}
		set
		{
			skipBattleLv_ = value;
		}
	}

	public static RogueResGridData Create()
	{
		return new RogueResGridData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGridData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGridData(RogueResGridData other)
		: this()
	{
		configId_ = other.configId_;
		isExplore_ = other.isExplore_;
		hasVision_ = other.hasVision_;
		isBlock_ = other.isBlock_;
		pass_ = other.pass_;
		mapType_ = other.mapType_;
		cost_ = other.cost_;
		eventId_ = other.eventId_;
		recommondLevel_ = other.recommondLevel_;
		captureEffects_ = other.captureEffects_.Clone();
		eventCost_ = other.eventCost_;
		preAward_ = other.preAward_.Clone();
		condInfo_ = ((other.condInfo_ != null) ? other.condInfo_.Clone() : null);
		recommondLevelRange_ = other.recommondLevelRange_;
		canSkipBattle_ = other.canSkipBattle_;
		skipBattleLv_ = other.skipBattleLv_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResGridData Clone()
	{
		return new RogueResGridData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResGridData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResGridData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (IsExplore != other.IsExplore)
		{
			return false;
		}
		if (HasVision != other.HasVision)
		{
			return false;
		}
		if (IsBlock != other.IsBlock)
		{
			return false;
		}
		if (Pass != other.Pass)
		{
			return false;
		}
		if (MapType != other.MapType)
		{
			return false;
		}
		if (Cost != other.Cost)
		{
			return false;
		}
		if (EventId != other.EventId)
		{
			return false;
		}
		if (RecommondLevel != other.RecommondLevel)
		{
			return false;
		}
		if (!captureEffects_.Equals(other.captureEffects_))
		{
			return false;
		}
		if (EventCost != other.EventCost)
		{
			return false;
		}
		if (!preAward_.Equals(other.preAward_))
		{
			return false;
		}
		if (!object.Equals(CondInfo, other.CondInfo))
		{
			return false;
		}
		if (RecommondLevelRange != other.RecommondLevelRange)
		{
			return false;
		}
		if (CanSkipBattle != other.CanSkipBattle)
		{
			return false;
		}
		if (SkipBattleLv != other.SkipBattleLv)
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
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (IsExplore)
		{
			num ^= IsExplore.GetHashCode();
		}
		if (HasVision)
		{
			num ^= HasVision.GetHashCode();
		}
		if (IsBlock)
		{
			num ^= IsBlock.GetHashCode();
		}
		if (Pass)
		{
			num ^= Pass.GetHashCode();
		}
		if (MapType != 0)
		{
			num ^= MapType.GetHashCode();
		}
		if (Cost != 0)
		{
			num ^= Cost.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		if (RecommondLevel != 0)
		{
			num ^= RecommondLevel.GetHashCode();
		}
		num ^= ((object)captureEffects_).GetHashCode();
		if (EventCost != 0)
		{
			num ^= EventCost.GetHashCode();
		}
		num ^= ((object)preAward_).GetHashCode();
		if (condInfo_ != null)
		{
			num ^= CondInfo.GetHashCode();
		}
		if (RecommondLevelRange != 0)
		{
			num ^= RecommondLevelRange.GetHashCode();
		}
		if (CanSkipBattle)
		{
			num ^= CanSkipBattle.GetHashCode();
		}
		if (SkipBattleLv != 0)
		{
			num ^= SkipBattleLv.GetHashCode();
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
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConfigId);
		}
		if (IsExplore)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsExplore);
		}
		if (HasVision)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(HasVision);
		}
		if (IsBlock)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsBlock);
		}
		if (MapType != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(MapType);
		}
		if (Cost != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Cost);
		}
		if (EventId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(EventId);
		}
		if (RecommondLevel != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(RecommondLevel);
		}
		captureEffects_.WriteTo(ref output, _repeated_captureEffects_codec);
		if (EventCost != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(EventCost);
		}
		if (Pass)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(Pass);
		}
		preAward_.WriteTo(ref output, _repeated_preAward_codec);
		if (condInfo_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)CondInfo);
		}
		if (RecommondLevelRange != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(RecommondLevelRange);
		}
		if (CanSkipBattle)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(CanSkipBattle);
		}
		if (SkipBattleLv != 0)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteInt32(SkipBattleLv);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (IsExplore)
		{
			num += 2;
		}
		if (HasVision)
		{
			num += 2;
		}
		if (IsBlock)
		{
			num += 2;
		}
		if (Pass)
		{
			num += 2;
		}
		if (MapType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MapType);
		}
		if (Cost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cost);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		if (RecommondLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecommondLevel);
		}
		num += captureEffects_.CalculateSize(_repeated_captureEffects_codec);
		if (EventCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventCost);
		}
		num += preAward_.CalculateSize(_repeated_preAward_codec);
		if (condInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CondInfo);
		}
		if (RecommondLevelRange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecommondLevelRange);
		}
		if (CanSkipBattle)
		{
			num += 2;
		}
		if (SkipBattleLv != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SkipBattleLv);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResGridData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ConfigId != 0)
		{
			ConfigId = other.ConfigId;
		}
		if (other.IsExplore)
		{
			IsExplore = other.IsExplore;
		}
		if (other.HasVision)
		{
			HasVision = other.HasVision;
		}
		if (other.IsBlock)
		{
			IsBlock = other.IsBlock;
		}
		if (other.Pass)
		{
			Pass = other.Pass;
		}
		if (other.MapType != 0)
		{
			MapType = other.MapType;
		}
		if (other.Cost != 0)
		{
			Cost = other.Cost;
		}
		if (other.EventId != 0)
		{
			EventId = other.EventId;
		}
		if (other.RecommondLevel != 0)
		{
			RecommondLevel = other.RecommondLevel;
		}
		captureEffects_.Add((IEnumerable<int>)other.captureEffects_);
		if (other.EventCost != 0)
		{
			EventCost = other.EventCost;
		}
		preAward_.Add((IEnumerable<int>)other.preAward_);
		if (other.condInfo_ != null)
		{
			if (condInfo_ == null)
			{
				CondInfo = new CondInfo();
			}
			CondInfo.MergeFrom(other.CondInfo);
		}
		if (other.RecommondLevelRange != 0)
		{
			RecommondLevelRange = other.RecommondLevelRange;
		}
		if (other.CanSkipBattle)
		{
			CanSkipBattle = other.CanSkipBattle;
		}
		if (other.SkipBattleLv != 0)
		{
			SkipBattleLv = other.SkipBattleLv;
		}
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
			case 8u:
				ConfigId = input.ReadInt32();
				break;
			case 16u:
				IsExplore = input.ReadBool();
				break;
			case 24u:
				HasVision = input.ReadBool();
				break;
			case 32u:
				IsBlock = input.ReadBool();
				break;
			case 40u:
				MapType = input.ReadInt32();
				break;
			case 48u:
				Cost = input.ReadInt32();
				break;
			case 56u:
				EventId = input.ReadInt32();
				break;
			case 64u:
				RecommondLevel = input.ReadInt32();
				break;
			case 72u:
			case 74u:
				captureEffects_.AddEntriesFrom(ref input, _repeated_captureEffects_codec);
				break;
			case 80u:
				EventCost = input.ReadInt32();
				break;
			case 88u:
				Pass = input.ReadBool();
				break;
			case 96u:
			case 98u:
				preAward_.AddEntriesFrom(ref input, _repeated_preAward_codec);
				break;
			case 106u:
				if (condInfo_ == null)
				{
					CondInfo = new CondInfo();
				}
				input.ReadMessage((IMessage)(object)CondInfo);
				break;
			case 112u:
				RecommondLevelRange = input.ReadInt32();
				break;
			case 120u:
				CanSkipBattle = input.ReadBool();
				break;
			case 128u:
				SkipBattleLv = input.ReadInt32();
				break;
			}
		}
	}
}
