using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MechaDiyPb : IMessage<MechaDiyPb>, IMessage, IEquatable<MechaDiyPb>, IDeepCloneable<MechaDiyPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ModelEquippedFieldNumber = 1;

	private int modelEquipped_;

	public const int SuitsFieldNumber = 2;

	private static readonly FieldCodec<MechaSuitPb> _repeated_suits_codec = FieldCodec.ForMessage<MechaSuitPb>(18u, MechaSuitPb.Parser);

	private readonly RepeatedField<MechaSuitPb> suits_ = new RepeatedField<MechaSuitPb>();

	public const int PresetPlansFieldNumber = 3;

	private static readonly FieldCodec<MechaPresetPlanPb> _repeated_presetPlans_codec = FieldCodec.ForMessage<MechaPresetPlanPb>(26u, MechaPresetPlanPb.Parser);

	private readonly RepeatedField<MechaPresetPlanPb> presetPlans_ = new RepeatedField<MechaPresetPlanPb>();

	public const int OwnedFieldNumber = 4;

	private MechaOwnedPb owned_;

	public const int SceneUnlockedFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_sceneUnlocked_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> sceneUnlocked_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ModelEquipped
	{
		get
		{
			return modelEquipped_;
		}
		set
		{
			modelEquipped_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MechaSuitPb> Suits => suits_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MechaPresetPlanPb> PresetPlans => presetPlans_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaOwnedPb Owned
	{
		get
		{
			return owned_;
		}
		set
		{
			owned_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SceneUnlocked => sceneUnlocked_;

	public static MechaDiyPb Create()
	{
		return new MechaDiyPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaDiyPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaDiyPb(MechaDiyPb other)
		: this()
	{
		modelEquipped_ = other.modelEquipped_;
		suits_ = other.suits_.Clone();
		presetPlans_ = other.presetPlans_.Clone();
		owned_ = ((other.owned_ != null) ? other.owned_.Clone() : null);
		sceneUnlocked_ = other.sceneUnlocked_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaDiyPb Clone()
	{
		return new MechaDiyPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaDiyPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaDiyPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ModelEquipped != other.ModelEquipped)
		{
			return false;
		}
		if (!suits_.Equals(other.suits_))
		{
			return false;
		}
		if (!presetPlans_.Equals(other.presetPlans_))
		{
			return false;
		}
		if (!object.Equals(Owned, other.Owned))
		{
			return false;
		}
		if (!sceneUnlocked_.Equals(other.sceneUnlocked_))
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
		if (ModelEquipped != 0)
		{
			num ^= ModelEquipped.GetHashCode();
		}
		num ^= ((object)suits_).GetHashCode();
		num ^= ((object)presetPlans_).GetHashCode();
		if (owned_ != null)
		{
			num ^= Owned.GetHashCode();
		}
		num ^= ((object)sceneUnlocked_).GetHashCode();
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
		if (ModelEquipped != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ModelEquipped);
		}
		suits_.WriteTo(ref output, _repeated_suits_codec);
		presetPlans_.WriteTo(ref output, _repeated_presetPlans_codec);
		if (owned_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Owned);
		}
		sceneUnlocked_.WriteTo(ref output, _repeated_sceneUnlocked_codec);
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
		if (ModelEquipped != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ModelEquipped);
		}
		num += suits_.CalculateSize(_repeated_suits_codec);
		num += presetPlans_.CalculateSize(_repeated_presetPlans_codec);
		if (owned_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Owned);
		}
		num += sceneUnlocked_.CalculateSize(_repeated_sceneUnlocked_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaDiyPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ModelEquipped != 0)
		{
			ModelEquipped = other.ModelEquipped;
		}
		suits_.Add((IEnumerable<MechaSuitPb>)other.suits_);
		presetPlans_.Add((IEnumerable<MechaPresetPlanPb>)other.presetPlans_);
		if (other.owned_ != null)
		{
			if (owned_ == null)
			{
				Owned = new MechaOwnedPb();
			}
			Owned.MergeFrom(other.Owned);
		}
		sceneUnlocked_.Add((IEnumerable<int>)other.sceneUnlocked_);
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
				ModelEquipped = input.ReadInt32();
				break;
			case 18u:
				suits_.AddEntriesFrom(ref input, _repeated_suits_codec);
				break;
			case 26u:
				presetPlans_.AddEntriesFrom(ref input, _repeated_presetPlans_codec);
				break;
			case 34u:
				if (owned_ == null)
				{
					Owned = new MechaOwnedPb();
				}
				input.ReadMessage((IMessage)(object)Owned);
				break;
			case 40u:
			case 42u:
				sceneUnlocked_.AddEntriesFrom(ref input, _repeated_sceneUnlocked_codec);
				break;
			}
		}
	}
}
