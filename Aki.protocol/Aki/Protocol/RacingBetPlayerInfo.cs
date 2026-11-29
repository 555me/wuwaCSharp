using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetPlayerInfo : IMessage<RacingBetPlayerInfo>, IMessage, IEquatable<RacingBetPlayerInfo>, IDeepCloneable<RacingBetPlayerInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurCashFieldNumber = 1;

	private int curCash_;

	public const int TotalCashFieldNumber = 2;

	private int totalCash_;

	public const int GearInfoFieldNumber = 3;

	private static readonly FieldCodec<RacingBetsGearInfo> _repeated_gearInfo_codec = FieldCodec.ForMessage<RacingBetsGearInfo>(26u, RacingBetsGearInfo.Parser);

	private readonly RepeatedField<RacingBetsGearInfo> gearInfo_ = new RepeatedField<RacingBetsGearInfo>();

	public const int HitNumFieldNumber = 4;

	private int hitNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurCash
	{
		get
		{
			return curCash_;
		}
		set
		{
			curCash_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalCash
	{
		get
		{
			return totalCash_;
		}
		set
		{
			totalCash_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RacingBetsGearInfo> GearInfo => gearInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HitNum
	{
		get
		{
			return hitNum_;
		}
		set
		{
			hitNum_ = value;
		}
	}

	public static RacingBetPlayerInfo Create()
	{
		return new RacingBetPlayerInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetPlayerInfo(RacingBetPlayerInfo other)
		: this()
	{
		curCash_ = other.curCash_;
		totalCash_ = other.totalCash_;
		gearInfo_ = other.gearInfo_.Clone();
		hitNum_ = other.hitNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetPlayerInfo Clone()
	{
		return new RacingBetPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetPlayerInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetPlayerInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurCash != other.CurCash)
		{
			return false;
		}
		if (TotalCash != other.TotalCash)
		{
			return false;
		}
		if (!gearInfo_.Equals(other.gearInfo_))
		{
			return false;
		}
		if (HitNum != other.HitNum)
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
		if (CurCash != 0)
		{
			num ^= CurCash.GetHashCode();
		}
		if (TotalCash != 0)
		{
			num ^= TotalCash.GetHashCode();
		}
		num ^= ((object)gearInfo_).GetHashCode();
		if (HitNum != 0)
		{
			num ^= HitNum.GetHashCode();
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
		if (CurCash != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CurCash);
		}
		if (TotalCash != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TotalCash);
		}
		gearInfo_.WriteTo(ref output, _repeated_gearInfo_codec);
		if (HitNum != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(HitNum);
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
		if (CurCash != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurCash);
		}
		if (TotalCash != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCash);
		}
		num += gearInfo_.CalculateSize(_repeated_gearInfo_codec);
		if (HitNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HitNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetPlayerInfo other)
	{
		if (other != null)
		{
			if (other.CurCash != 0)
			{
				CurCash = other.CurCash;
			}
			if (other.TotalCash != 0)
			{
				TotalCash = other.TotalCash;
			}
			gearInfo_.Add((IEnumerable<RacingBetsGearInfo>)other.gearInfo_);
			if (other.HitNum != 0)
			{
				HitNum = other.HitNum;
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
				CurCash = input.ReadInt32();
				break;
			case 16u:
				TotalCash = input.ReadInt32();
				break;
			case 26u:
				gearInfo_.AddEntriesFrom(ref input, _repeated_gearInfo_codec);
				break;
			case 32u:
				HitNum = input.ReadInt32();
				break;
			}
		}
	}
}
