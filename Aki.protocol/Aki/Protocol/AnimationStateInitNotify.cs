using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AnimationStateInitNotify)]
public sealed class AnimationStateInitNotify : IMessage<AnimationStateInitNotify>, IMessage, IEquatable<AnimationStateInitNotify>, IDeepCloneable<AnimationStateInitNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 7;

	private CombatCommon combatCommon_;

	public const int IdFieldNumber = 4;

	private long id_;

	public const int StatesFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_states_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> states_ = new RepeatedField<int>();

	public const int TimeStampFieldNumber = 5;

	private float timeStamp_;

	public const int SpecialStatesFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_specialStates_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> specialStates_ = new RepeatedField<int>();

	public const int ModelIdFieldNumber = 6;

	private int modelId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatCommon CombatCommon
	{
		get
		{
			return combatCommon_;
		}
		set
		{
			combatCommon_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> States => states_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float TimeStamp
	{
		get
		{
			return timeStamp_;
		}
		set
		{
			timeStamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SpecialStates => specialStates_;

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

	public static AnimationStateInitNotify Create()
	{
		return new AnimationStateInitNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateInitNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateInitNotify(AnimationStateInitNotify other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		id_ = other.id_;
		states_ = other.states_.Clone();
		timeStamp_ = other.timeStamp_;
		specialStates_ = other.specialStates_.Clone();
		modelId_ = other.modelId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateInitNotify Clone()
	{
		return new AnimationStateInitNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AnimationStateInitNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AnimationStateInitNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(CombatCommon, other.CombatCommon))
		{
			return false;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (!states_.Equals(other.states_))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(TimeStamp, other.TimeStamp))
		{
			return false;
		}
		if (!specialStates_.Equals(other.specialStates_))
		{
			return false;
		}
		if (ModelId != other.ModelId)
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
		if (combatCommon_ != null)
		{
			num ^= CombatCommon.GetHashCode();
		}
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		num ^= ((object)states_).GetHashCode();
		if (TimeStamp != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(TimeStamp);
		}
		num ^= ((object)specialStates_).GetHashCode();
		if (ModelId != 0)
		{
			num ^= ModelId.GetHashCode();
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
		if (Id != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(Id);
		}
		if (TimeStamp != 0f)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(TimeStamp);
		}
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ModelId);
		}
		if (combatCommon_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)CombatCommon);
		}
		specialStates_.WriteTo(ref output, _repeated_specialStates_codec);
		states_.WriteTo(ref output, _repeated_states_codec);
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
		if (combatCommon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatCommon);
		}
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		num += states_.CalculateSize(_repeated_states_codec);
		if (TimeStamp != 0f)
		{
			num += 5;
		}
		num += specialStates_.CalculateSize(_repeated_specialStates_codec);
		if (ModelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AnimationStateInitNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.combatCommon_ != null)
		{
			if (combatCommon_ == null)
			{
				CombatCommon = new CombatCommon();
			}
			CombatCommon.MergeFrom(other.CombatCommon);
		}
		if (other.Id != 0L)
		{
			Id = other.Id;
		}
		states_.Add((IEnumerable<int>)other.states_);
		if (other.TimeStamp != 0f)
		{
			TimeStamp = other.TimeStamp;
		}
		specialStates_.Add((IEnumerable<int>)other.specialStates_);
		if (other.ModelId != 0)
		{
			ModelId = other.ModelId;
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
			case 32u:
				Id = input.ReadInt64();
				break;
			case 45u:
				TimeStamp = input.ReadFloat();
				break;
			case 48u:
				ModelId = input.ReadInt32();
				break;
			case 58u:
				if (combatCommon_ == null)
				{
					CombatCommon = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)CombatCommon);
				break;
			case 72u:
			case 74u:
				specialStates_.AddEntriesFrom(ref input, _repeated_specialStates_codec);
				break;
			case 96u:
			case 98u:
				states_.AddEntriesFrom(ref input, _repeated_states_codec);
				break;
			}
		}
	}
}
