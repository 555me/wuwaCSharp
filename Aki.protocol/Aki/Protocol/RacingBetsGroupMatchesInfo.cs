using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsGroupMatchesInfo : IMessage<RacingBetsGroupMatchesInfo>, IMessage, IEquatable<RacingBetsGroupMatchesInfo>, IDeepCloneable<RacingBetsGroupMatchesInfo>, IBufferMessage
{
	private static readonly MessageParser<RacingBetsGroupMatchesInfo> _parser = new MessageParser<RacingBetsGroupMatchesInfo>((Func<RacingBetsGroupMatchesInfo>)(() => new RacingBetsGroupMatchesInfo()));

	private UnknownFieldSet _unknownFields;

	public const int GroupMatchIdFieldNumber = 1;

	private int groupMatchId_;

	public const int GroupMatchTimeFieldNumber = 2;

	private RacingBetsTimeTuple groupMatchTime_;

	public const int LegMatchesInfoFieldNumber = 3;

	private static readonly FieldCodec<RacingBetsLegMatchesInfo> _repeated_legMatchesInfo_codec = FieldCodec.ForMessage<RacingBetsLegMatchesInfo>(26u, RacingBetsLegMatchesInfo.Parser);

	private readonly RepeatedField<RacingBetsLegMatchesInfo> legMatchesInfo_ = new RepeatedField<RacingBetsLegMatchesInfo>();

	public const int PromoteDangosFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_promoteDangos_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> promoteDangos_ = new RepeatedField<int>();

	public const int DangosFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_dangos_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> dangos_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RacingBetsGroupMatchesInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GroupMatchId
	{
		get
		{
			return groupMatchId_;
		}
		set
		{
			groupMatchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsTimeTuple GroupMatchTime
	{
		get
		{
			return groupMatchTime_;
		}
		set
		{
			groupMatchTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RacingBetsLegMatchesInfo> LegMatchesInfo => legMatchesInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PromoteDangos => promoteDangos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Dangos => dangos_;

	public static RacingBetsGroupMatchesInfo Create()
	{
		return new RacingBetsGroupMatchesInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsGroupMatchesInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsGroupMatchesInfo(RacingBetsGroupMatchesInfo other)
		: this()
	{
		groupMatchId_ = other.groupMatchId_;
		groupMatchTime_ = ((other.groupMatchTime_ != null) ? other.groupMatchTime_.Clone() : null);
		legMatchesInfo_ = other.legMatchesInfo_.Clone();
		promoteDangos_ = other.promoteDangos_.Clone();
		dangos_ = other.dangos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsGroupMatchesInfo Clone()
	{
		return new RacingBetsGroupMatchesInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsGroupMatchesInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsGroupMatchesInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GroupMatchId != other.GroupMatchId)
		{
			return false;
		}
		if (!object.Equals(GroupMatchTime, other.GroupMatchTime))
		{
			return false;
		}
		if (!legMatchesInfo_.Equals(other.legMatchesInfo_))
		{
			return false;
		}
		if (!promoteDangos_.Equals(other.promoteDangos_))
		{
			return false;
		}
		if (!dangos_.Equals(other.dangos_))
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
		if (GroupMatchId != 0)
		{
			num ^= GroupMatchId.GetHashCode();
		}
		if (groupMatchTime_ != null)
		{
			num ^= GroupMatchTime.GetHashCode();
		}
		num ^= ((object)legMatchesInfo_).GetHashCode();
		num ^= ((object)promoteDangos_).GetHashCode();
		num ^= ((object)dangos_).GetHashCode();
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
		if (GroupMatchId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(GroupMatchId);
		}
		if (groupMatchTime_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)GroupMatchTime);
		}
		legMatchesInfo_.WriteTo(ref output, _repeated_legMatchesInfo_codec);
		promoteDangos_.WriteTo(ref output, _repeated_promoteDangos_codec);
		dangos_.WriteTo(ref output, _repeated_dangos_codec);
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
		if (GroupMatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GroupMatchId);
		}
		if (groupMatchTime_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GroupMatchTime);
		}
		num += legMatchesInfo_.CalculateSize(_repeated_legMatchesInfo_codec);
		num += promoteDangos_.CalculateSize(_repeated_promoteDangos_codec);
		num += dangos_.CalculateSize(_repeated_dangos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsGroupMatchesInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.GroupMatchId != 0)
		{
			GroupMatchId = other.GroupMatchId;
		}
		if (other.groupMatchTime_ != null)
		{
			if (groupMatchTime_ == null)
			{
				GroupMatchTime = new RacingBetsTimeTuple();
			}
			GroupMatchTime.MergeFrom(other.GroupMatchTime);
		}
		legMatchesInfo_.Add((IEnumerable<RacingBetsLegMatchesInfo>)other.legMatchesInfo_);
		promoteDangos_.Add((IEnumerable<int>)other.promoteDangos_);
		dangos_.Add((IEnumerable<int>)other.dangos_);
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
				GroupMatchId = input.ReadInt32();
				break;
			case 18u:
				if (groupMatchTime_ == null)
				{
					GroupMatchTime = new RacingBetsTimeTuple();
				}
				input.ReadMessage((IMessage)(object)GroupMatchTime);
				break;
			case 26u:
				legMatchesInfo_.AddEntriesFrom(ref input, _repeated_legMatchesInfo_codec);
				break;
			case 32u:
			case 34u:
				promoteDangos_.AddEntriesFrom(ref input, _repeated_promoteDangos_codec);
				break;
			case 40u:
			case 42u:
				dangos_.AddEntriesFrom(ref input, _repeated_dangos_codec);
				break;
			}
		}
	}
}
