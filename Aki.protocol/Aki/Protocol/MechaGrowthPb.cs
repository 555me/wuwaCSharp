using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MechaGrowthPb : IMessage<MechaGrowthPb>, IMessage, IEquatable<MechaGrowthPb>, IDeepCloneable<MechaGrowthPb>, IBufferMessage
{
	private static readonly MessageParser<MechaGrowthPb> _parser = new MessageParser<MechaGrowthPb>((Func<MechaGrowthPb>)(() => new MechaGrowthPb()));

	private UnknownFieldSet _unknownFields;

	public const int ModelIdFieldNumber = 1;

	private int modelId_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int SkillLevelsFieldNumber = 3;

	private static readonly Codec<int, int> _map_skillLevels_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<int, int> skillLevels_ = new MapField<int, int>();

	public const int LevelsPropFieldNumber = 4;

	private static readonly FieldCodec<MechaLevelPropPb> _repeated_levelsProp_codec = FieldCodec.ForMessage<MechaLevelPropPb>(34u, MechaLevelPropPb.Parser);

	private readonly RepeatedField<MechaLevelPropPb> levelsProp_ = new RepeatedField<MechaLevelPropPb>();

	public const int AddPropFieldNumber = 5;

	private static readonly FieldCodec<ArrayIntInt> _repeated_addProp_codec = FieldCodec.ForMessage<ArrayIntInt>(42u, ArrayIntInt.Parser);

	private readonly RepeatedField<ArrayIntInt> addProp_ = new RepeatedField<ArrayIntInt>();

	public const int FreeStuntSlotsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_freeStuntSlots_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> freeStuntSlots_ = new RepeatedField<int>();

	public const int DynamicStuntsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_dynamicStunts_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> dynamicStunts_ = new RepeatedField<int>();

	public const int UnlockedFreeStuntsFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_unlockedFreeStunts_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> unlockedFreeStunts_ = new RepeatedField<int>();

	public const int UnlockedDynamicStuntsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_unlockedDynamicStunts_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> unlockedDynamicStunts_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MechaGrowthPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ModelId
	{
		get
		{
			return modelId_;
		}
		set
		{
			modelId_ = value;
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
	public MapField<int, int> SkillLevels => skillLevels_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MechaLevelPropPb> LevelsProp => levelsProp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ArrayIntInt> AddProp => addProp_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FreeStuntSlots => freeStuntSlots_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DynamicStunts => dynamicStunts_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedFreeStunts => unlockedFreeStunts_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedDynamicStunts => unlockedDynamicStunts_;

	public static MechaGrowthPb Create()
	{
		return new MechaGrowthPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaGrowthPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaGrowthPb(MechaGrowthPb other)
		: this()
	{
		modelId_ = other.modelId_;
		level_ = other.level_;
		skillLevels_ = other.skillLevels_.Clone();
		levelsProp_ = other.levelsProp_.Clone();
		addProp_ = other.addProp_.Clone();
		freeStuntSlots_ = other.freeStuntSlots_.Clone();
		dynamicStunts_ = other.dynamicStunts_.Clone();
		unlockedFreeStunts_ = other.unlockedFreeStunts_.Clone();
		unlockedDynamicStunts_ = other.unlockedDynamicStunts_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaGrowthPb Clone()
	{
		return new MechaGrowthPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaGrowthPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaGrowthPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModelId != other.ModelId)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (!SkillLevels.Equals(other.SkillLevels))
		{
			return false;
		}
		if (!levelsProp_.Equals(other.levelsProp_))
		{
			return false;
		}
		if (!addProp_.Equals(other.addProp_))
		{
			return false;
		}
		if (!freeStuntSlots_.Equals(other.freeStuntSlots_))
		{
			return false;
		}
		if (!dynamicStunts_.Equals(other.dynamicStunts_))
		{
			return false;
		}
		if (!unlockedFreeStunts_.Equals(other.unlockedFreeStunts_))
		{
			return false;
		}
		if (!unlockedDynamicStunts_.Equals(other.unlockedDynamicStunts_))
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
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		num ^= ((object)SkillLevels).GetHashCode();
		num ^= ((object)levelsProp_).GetHashCode();
		num ^= ((object)addProp_).GetHashCode();
		num ^= ((object)freeStuntSlots_).GetHashCode();
		num ^= ((object)dynamicStunts_).GetHashCode();
		num ^= ((object)unlockedFreeStunts_).GetHashCode();
		num ^= ((object)unlockedDynamicStunts_).GetHashCode();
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
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ModelId);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Level);
		}
		skillLevels_.WriteTo(ref output, _map_skillLevels_codec);
		levelsProp_.WriteTo(ref output, _repeated_levelsProp_codec);
		addProp_.WriteTo(ref output, _repeated_addProp_codec);
		freeStuntSlots_.WriteTo(ref output, _repeated_freeStuntSlots_codec);
		dynamicStunts_.WriteTo(ref output, _repeated_dynamicStunts_codec);
		unlockedFreeStunts_.WriteTo(ref output, _repeated_unlockedFreeStunts_codec);
		unlockedDynamicStunts_.WriteTo(ref output, _repeated_unlockedDynamicStunts_codec);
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
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		num += skillLevels_.CalculateSize(_map_skillLevels_codec);
		num += levelsProp_.CalculateSize(_repeated_levelsProp_codec);
		num += addProp_.CalculateSize(_repeated_addProp_codec);
		num += freeStuntSlots_.CalculateSize(_repeated_freeStuntSlots_codec);
		num += dynamicStunts_.CalculateSize(_repeated_dynamicStunts_codec);
		num += unlockedFreeStunts_.CalculateSize(_repeated_unlockedFreeStunts_codec);
		num += unlockedDynamicStunts_.CalculateSize(_repeated_unlockedDynamicStunts_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaGrowthPb other)
	{
		if (other != null)
		{
			if (other.ModelId != 0)
			{
				ModelId = other.ModelId;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			skillLevels_.MergeFrom((IDictionary<int, int>)other.skillLevels_);
			levelsProp_.Add((IEnumerable<MechaLevelPropPb>)other.levelsProp_);
			addProp_.Add((IEnumerable<ArrayIntInt>)other.addProp_);
			freeStuntSlots_.Add((IEnumerable<int>)other.freeStuntSlots_);
			dynamicStunts_.Add((IEnumerable<int>)other.dynamicStunts_);
			unlockedFreeStunts_.Add((IEnumerable<int>)other.unlockedFreeStunts_);
			unlockedDynamicStunts_.Add((IEnumerable<int>)other.unlockedDynamicStunts_);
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
				ModelId = input.ReadInt32();
				break;
			case 16u:
				Level = input.ReadInt32();
				break;
			case 26u:
				skillLevels_.AddEntriesFrom(ref input, _map_skillLevels_codec);
				break;
			case 34u:
				levelsProp_.AddEntriesFrom(ref input, _repeated_levelsProp_codec);
				break;
			case 42u:
				addProp_.AddEntriesFrom(ref input, _repeated_addProp_codec);
				break;
			case 48u:
			case 50u:
				freeStuntSlots_.AddEntriesFrom(ref input, _repeated_freeStuntSlots_codec);
				break;
			case 56u:
			case 58u:
				dynamicStunts_.AddEntriesFrom(ref input, _repeated_dynamicStunts_codec);
				break;
			case 64u:
			case 66u:
				unlockedFreeStunts_.AddEntriesFrom(ref input, _repeated_unlockedFreeStunts_codec);
				break;
			case 72u:
			case 74u:
				unlockedDynamicStunts_.AddEntriesFrom(ref input, _repeated_unlockedDynamicStunts_codec);
				break;
			}
		}
	}
}
