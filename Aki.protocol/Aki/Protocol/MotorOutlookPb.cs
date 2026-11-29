using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MotorOutlookPb : IMessage<MotorOutlookPb>, IMessage, IEquatable<MotorOutlookPb>, IDeepCloneable<MotorOutlookPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MotorOutlookOwnedFieldNumber = 1;

	private MotorOutlookOwnedPb motorOutlookOwned_;

	public const int MotorOutlookEquippedFieldNumber = 2;

	private MotorOutlookEquippedPb motorOutlookEquipped_;

	public const int MotorOutlookPresetFieldNumber = 3;

	private MotorOutlookPlayerPresetPb motorOutlookPreset_;

	public const int LatestMotorSkinSuitFieldNumber = 4;

	private static readonly FieldCodec<MotorOutlookEquippedPb> _repeated_latestMotorSkinSuit_codec = FieldCodec.ForMessage<MotorOutlookEquippedPb>(34u, MotorOutlookEquippedPb.Parser);

	private readonly RepeatedField<MotorOutlookEquippedPb> latestMotorSkinSuit_ = new RepeatedField<MotorOutlookEquippedPb>();

	public const int SceneInUseFieldNumber = 5;

	private int sceneInUse_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookOwnedPb MotorOutlookOwned
	{
		get
		{
			return motorOutlookOwned_;
		}
		set
		{
			motorOutlookOwned_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookEquippedPb MotorOutlookEquipped
	{
		get
		{
			return motorOutlookEquipped_;
		}
		set
		{
			motorOutlookEquipped_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookPlayerPresetPb MotorOutlookPreset
	{
		get
		{
			return motorOutlookPreset_;
		}
		set
		{
			motorOutlookPreset_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MotorOutlookEquippedPb> LatestMotorSkinSuit => latestMotorSkinSuit_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SceneInUse
	{
		get
		{
			return sceneInUse_;
		}
		set
		{
			sceneInUse_ = value;
		}
	}

	public static MotorOutlookPb Create()
	{
		return new MotorOutlookPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookPb(MotorOutlookPb other)
		: this()
	{
		motorOutlookOwned_ = ((other.motorOutlookOwned_ != null) ? other.motorOutlookOwned_.Clone() : null);
		motorOutlookEquipped_ = ((other.motorOutlookEquipped_ != null) ? other.motorOutlookEquipped_.Clone() : null);
		motorOutlookPreset_ = ((other.motorOutlookPreset_ != null) ? other.motorOutlookPreset_.Clone() : null);
		latestMotorSkinSuit_ = other.latestMotorSkinSuit_.Clone();
		sceneInUse_ = other.sceneInUse_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorOutlookPb Clone()
	{
		return new MotorOutlookPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorOutlookPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorOutlookPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MotorOutlookOwned, other.MotorOutlookOwned))
		{
			return false;
		}
		if (!object.Equals(MotorOutlookEquipped, other.MotorOutlookEquipped))
		{
			return false;
		}
		if (!object.Equals(MotorOutlookPreset, other.MotorOutlookPreset))
		{
			return false;
		}
		if (!latestMotorSkinSuit_.Equals(other.latestMotorSkinSuit_))
		{
			return false;
		}
		if (SceneInUse != other.SceneInUse)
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
		if (motorOutlookOwned_ != null)
		{
			num ^= MotorOutlookOwned.GetHashCode();
		}
		if (motorOutlookEquipped_ != null)
		{
			num ^= MotorOutlookEquipped.GetHashCode();
		}
		if (motorOutlookPreset_ != null)
		{
			num ^= MotorOutlookPreset.GetHashCode();
		}
		num ^= ((object)latestMotorSkinSuit_).GetHashCode();
		if (SceneInUse != 0)
		{
			num ^= SceneInUse.GetHashCode();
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
		if (motorOutlookOwned_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)MotorOutlookOwned);
		}
		if (motorOutlookEquipped_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)MotorOutlookEquipped);
		}
		if (motorOutlookPreset_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)MotorOutlookPreset);
		}
		latestMotorSkinSuit_.WriteTo(ref output, _repeated_latestMotorSkinSuit_codec);
		if (SceneInUse != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(SceneInUse);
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
		if (motorOutlookOwned_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorOutlookOwned);
		}
		if (motorOutlookEquipped_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorOutlookEquipped);
		}
		if (motorOutlookPreset_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorOutlookPreset);
		}
		num += latestMotorSkinSuit_.CalculateSize(_repeated_latestMotorSkinSuit_codec);
		if (SceneInUse != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SceneInUse);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorOutlookPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.motorOutlookOwned_ != null)
		{
			if (motorOutlookOwned_ == null)
			{
				MotorOutlookOwned = new MotorOutlookOwnedPb();
			}
			MotorOutlookOwned.MergeFrom(other.MotorOutlookOwned);
		}
		if (other.motorOutlookEquipped_ != null)
		{
			if (motorOutlookEquipped_ == null)
			{
				MotorOutlookEquipped = new MotorOutlookEquippedPb();
			}
			MotorOutlookEquipped.MergeFrom(other.MotorOutlookEquipped);
		}
		if (other.motorOutlookPreset_ != null)
		{
			if (motorOutlookPreset_ == null)
			{
				MotorOutlookPreset = new MotorOutlookPlayerPresetPb();
			}
			MotorOutlookPreset.MergeFrom(other.MotorOutlookPreset);
		}
		latestMotorSkinSuit_.Add((IEnumerable<MotorOutlookEquippedPb>)other.latestMotorSkinSuit_);
		if (other.SceneInUse != 0)
		{
			SceneInUse = other.SceneInUse;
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
			case 10u:
				if (motorOutlookOwned_ == null)
				{
					MotorOutlookOwned = new MotorOutlookOwnedPb();
				}
				input.ReadMessage((IMessage)(object)MotorOutlookOwned);
				break;
			case 18u:
				if (motorOutlookEquipped_ == null)
				{
					MotorOutlookEquipped = new MotorOutlookEquippedPb();
				}
				input.ReadMessage((IMessage)(object)MotorOutlookEquipped);
				break;
			case 26u:
				if (motorOutlookPreset_ == null)
				{
					MotorOutlookPreset = new MotorOutlookPlayerPresetPb();
				}
				input.ReadMessage((IMessage)(object)MotorOutlookPreset);
				break;
			case 34u:
				latestMotorSkinSuit_.AddEntriesFrom(ref input, _repeated_latestMotorSkinSuit_codec);
				break;
			case 40u:
				SceneInUse = input.ReadInt32();
				break;
			}
		}
	}
}
