using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.AnimationStateChangedRequest)]
public sealed class AnimationStateChangedRequest : IMessage<AnimationStateChangedRequest>, IMessage, IEquatable<AnimationStateChangedRequest>, IDeepCloneable<AnimationStateChangedRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CombatCommonFieldNumber = 14;

	private CombatCommon combatCommon_;

	public const int IdFieldNumber = 10;

	private long id_;

	public const int StatesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_states_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> states_ = new RepeatedField<int>();

	public const int SpecialStatesFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_specialStates_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> specialStates_ = new RepeatedField<int>();

	public const int ModelIdFieldNumber = 1;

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

	public static AnimationStateChangedRequest Create()
	{
		return new AnimationStateChangedRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateChangedRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateChangedRequest(AnimationStateChangedRequest other)
		: this()
	{
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		id_ = other.id_;
		states_ = other.states_.Clone();
		specialStates_ = other.specialStates_.Clone();
		modelId_ = other.modelId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AnimationStateChangedRequest Clone()
	{
		return new AnimationStateChangedRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AnimationStateChangedRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AnimationStateChangedRequest other)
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
		if (ModelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ModelId);
		}
		states_.WriteTo(ref output, _repeated_states_codec);
		specialStates_.WriteTo(ref output, _repeated_specialStates_codec);
		if (Id != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(Id);
		}
		if (combatCommon_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)CombatCommon);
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
		if (combatCommon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatCommon);
		}
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		num += states_.CalculateSize(_repeated_states_codec);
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
	public void MergeFrom(AnimationStateChangedRequest other)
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
			case 8u:
				ModelId = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				states_.AddEntriesFrom(ref input, _repeated_states_codec);
				break;
			case 32u:
			case 34u:
				specialStates_.AddEntriesFrom(ref input, _repeated_specialStates_codec);
				break;
			case 80u:
				Id = input.ReadInt64();
				break;
			case 114u:
				if (combatCommon_ == null)
				{
					CombatCommon = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)CombatCommon);
				break;
			}
		}
	}
}
