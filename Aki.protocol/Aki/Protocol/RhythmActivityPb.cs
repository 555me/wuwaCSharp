using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RhythmActivityPb : IMessage<RhythmActivityPb>, IMessage, IEquatable<RhythmActivityPb>, IDeepCloneable<RhythmActivityPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RhythmShipPlanetPbFieldNumber = 2;

	private static readonly FieldCodec<RhythmShipPlanetPb> _repeated_rhythmShipPlanetPb_codec = FieldCodec.ForMessage<RhythmShipPlanetPb>(18u, Aki.Protocol.RhythmShipPlanetPb.Parser);

	private readonly RepeatedField<RhythmShipPlanetPb> rhythmShipPlanetPb_ = new RepeatedField<RhythmShipPlanetPb>();

	public const int RhythmRoleIdFieldNumber = 3;

	private int rhythmRoleId_;

	public const int RhythmTaskFieldNumber = 5;

	private static readonly FieldCodec<RhythmTaskPb> _repeated_rhythmTask_codec = FieldCodec.ForMessage<RhythmTaskPb>(42u, RhythmTaskPb.Parser);

	private readonly RepeatedField<RhythmTaskPb> rhythmTask_ = new RepeatedField<RhythmTaskPb>();

	public const int UnlockedRoleFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_unlockedRole_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> unlockedRole_ = new RepeatedField<int>();

	public const int RedDotFieldNumber = 7;

	private RhythmRedDotPb redDot_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RhythmShipPlanetPb> RhythmShipPlanetPb => rhythmShipPlanetPb_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RhythmRoleId
	{
		get
		{
			return rhythmRoleId_;
		}
		set
		{
			rhythmRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RhythmTaskPb> RhythmTask => rhythmTask_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedRole => unlockedRole_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmRedDotPb RedDot
	{
		get
		{
			return redDot_;
		}
		set
		{
			redDot_ = value;
		}
	}

	public static RhythmActivityPb Create()
	{
		return new RhythmActivityPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmActivityPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmActivityPb(RhythmActivityPb other)
		: this()
	{
		rhythmShipPlanetPb_ = other.rhythmShipPlanetPb_.Clone();
		rhythmRoleId_ = other.rhythmRoleId_;
		rhythmTask_ = other.rhythmTask_.Clone();
		unlockedRole_ = other.unlockedRole_.Clone();
		redDot_ = ((other.redDot_ != null) ? other.redDot_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RhythmActivityPb Clone()
	{
		return new RhythmActivityPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RhythmActivityPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RhythmActivityPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rhythmShipPlanetPb_.Equals(other.rhythmShipPlanetPb_))
		{
			return false;
		}
		if (RhythmRoleId != other.RhythmRoleId)
		{
			return false;
		}
		if (!rhythmTask_.Equals(other.rhythmTask_))
		{
			return false;
		}
		if (!unlockedRole_.Equals(other.unlockedRole_))
		{
			return false;
		}
		if (!object.Equals(RedDot, other.RedDot))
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
		num ^= ((object)rhythmShipPlanetPb_).GetHashCode();
		if (RhythmRoleId != 0)
		{
			num ^= RhythmRoleId.GetHashCode();
		}
		num ^= ((object)rhythmTask_).GetHashCode();
		num ^= ((object)unlockedRole_).GetHashCode();
		if (redDot_ != null)
		{
			num ^= RedDot.GetHashCode();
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
		rhythmShipPlanetPb_.WriteTo(ref output, _repeated_rhythmShipPlanetPb_codec);
		if (RhythmRoleId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RhythmRoleId);
		}
		rhythmTask_.WriteTo(ref output, _repeated_rhythmTask_codec);
		unlockedRole_.WriteTo(ref output, _repeated_unlockedRole_codec);
		if (redDot_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)RedDot);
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
		num += rhythmShipPlanetPb_.CalculateSize(_repeated_rhythmShipPlanetPb_codec);
		if (RhythmRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RhythmRoleId);
		}
		num += rhythmTask_.CalculateSize(_repeated_rhythmTask_codec);
		num += unlockedRole_.CalculateSize(_repeated_unlockedRole_codec);
		if (redDot_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RedDot);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RhythmActivityPb other)
	{
		if (other == null)
		{
			return;
		}
		rhythmShipPlanetPb_.Add((IEnumerable<RhythmShipPlanetPb>)other.rhythmShipPlanetPb_);
		if (other.RhythmRoleId != 0)
		{
			RhythmRoleId = other.RhythmRoleId;
		}
		rhythmTask_.Add((IEnumerable<RhythmTaskPb>)other.rhythmTask_);
		unlockedRole_.Add((IEnumerable<int>)other.unlockedRole_);
		if (other.redDot_ != null)
		{
			if (redDot_ == null)
			{
				RedDot = new RhythmRedDotPb();
			}
			RedDot.MergeFrom(other.RedDot);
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
			case 18u:
				rhythmShipPlanetPb_.AddEntriesFrom(ref input, _repeated_rhythmShipPlanetPb_codec);
				break;
			case 24u:
				RhythmRoleId = input.ReadInt32();
				break;
			case 42u:
				rhythmTask_.AddEntriesFrom(ref input, _repeated_rhythmTask_codec);
				break;
			case 48u:
			case 50u:
				unlockedRole_.AddEntriesFrom(ref input, _repeated_unlockedRole_codec);
				break;
			case 58u:
				if (redDot_ == null)
				{
					RedDot = new RhythmRedDotPb();
				}
				input.ReadMessage((IMessage)(object)RedDot);
				break;
			}
		}
	}
}
