using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TowerFloorPb : IMessage<TowerFloorPb>, IMessage, IEquatable<TowerFloorPb>, IDeepCloneable<TowerFloorPb>, IBufferMessage
{
	private static readonly MessageParser<TowerFloorPb> _parser = new MessageParser<TowerFloorPb>((Func<TowerFloorPb>)(() => new TowerFloorPb()));

	private UnknownFieldSet _unknownFields;

	public const int TowerConfigIdFieldNumber = 1;

	private int towerConfigId_;

	public const int StarFieldNumber = 2;

	private int star_;

	public const int FormationFieldNumber = 4;

	private static readonly FieldCodec<TowerRolePb> _repeated_formation_codec = FieldCodec.ForMessage<TowerRolePb>(34u, TowerRolePb.Parser);

	private readonly RepeatedField<TowerRolePb> formation_ = new RepeatedField<TowerRolePb>();

	public const int StarIndexFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_starIndex_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> starIndex_ = new RepeatedField<int>();

	public const int IsQuickPassFieldNumber = 6;

	private bool isQuickPass_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TowerFloorPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TowerConfigId
	{
		get
		{
			return towerConfigId_;
		}
		set
		{
			towerConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Star
	{
		get
		{
			return star_;
		}
		set
		{
			star_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TowerRolePb> Formation => formation_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> StarIndex => starIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsQuickPass
	{
		get
		{
			return isQuickPass_;
		}
		set
		{
			isQuickPass_ = value;
		}
	}

	public static TowerFloorPb Create()
	{
		return new TowerFloorPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerFloorPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerFloorPb(TowerFloorPb other)
		: this()
	{
		towerConfigId_ = other.towerConfigId_;
		star_ = other.star_;
		formation_ = other.formation_.Clone();
		starIndex_ = other.starIndex_.Clone();
		isQuickPass_ = other.isQuickPass_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerFloorPb Clone()
	{
		return new TowerFloorPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerFloorPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerFloorPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TowerConfigId != other.TowerConfigId)
		{
			return false;
		}
		if (Star != other.Star)
		{
			return false;
		}
		if (!formation_.Equals(other.formation_))
		{
			return false;
		}
		if (!starIndex_.Equals(other.starIndex_))
		{
			return false;
		}
		if (IsQuickPass != other.IsQuickPass)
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
		if (TowerConfigId != 0)
		{
			num ^= TowerConfigId.GetHashCode();
		}
		if (Star != 0)
		{
			num ^= Star.GetHashCode();
		}
		num ^= ((object)formation_).GetHashCode();
		num ^= ((object)starIndex_).GetHashCode();
		if (IsQuickPass)
		{
			num ^= IsQuickPass.GetHashCode();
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
		if (TowerConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TowerConfigId);
		}
		if (Star != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Star);
		}
		formation_.WriteTo(ref output, _repeated_formation_codec);
		starIndex_.WriteTo(ref output, _repeated_starIndex_codec);
		if (IsQuickPass)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsQuickPass);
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
		if (TowerConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerConfigId);
		}
		if (Star != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Star);
		}
		num += formation_.CalculateSize(_repeated_formation_codec);
		num += starIndex_.CalculateSize(_repeated_starIndex_codec);
		if (IsQuickPass)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerFloorPb other)
	{
		if (other != null)
		{
			if (other.TowerConfigId != 0)
			{
				TowerConfigId = other.TowerConfigId;
			}
			if (other.Star != 0)
			{
				Star = other.Star;
			}
			formation_.Add((IEnumerable<TowerRolePb>)other.formation_);
			starIndex_.Add((IEnumerable<int>)other.starIndex_);
			if (other.IsQuickPass)
			{
				IsQuickPass = other.IsQuickPass;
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
				TowerConfigId = input.ReadInt32();
				break;
			case 16u:
				Star = input.ReadInt32();
				break;
			case 34u:
				formation_.AddEntriesFrom(ref input, _repeated_formation_codec);
				break;
			case 40u:
			case 42u:
				starIndex_.AddEntriesFrom(ref input, _repeated_starIndex_codec);
				break;
			case 48u:
				IsQuickPass = input.ReadBool();
				break;
			}
		}
	}
}
