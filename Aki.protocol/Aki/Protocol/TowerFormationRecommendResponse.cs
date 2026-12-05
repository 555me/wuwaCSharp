using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TowerFormationRecommendResponse)]
public sealed class TowerFormationRecommendResponse : IMessage<TowerFormationRecommendResponse>, IMessage, IEquatable<TowerFormationRecommendResponse>, IDeepCloneable<TowerFormationRecommendResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 3;

	private ErrorCode errorCode_;

	public const int NeedUpdateSeasonFieldNumber = 15;

	private bool needUpdateSeason_;

	public const int TowerConfigIdFieldNumber = 12;

	private int towerConfigId_;

	public const int FormationsFieldNumber = 13;

	private static readonly FieldCodec<TowerRecommendFormation> _repeated_formations_codec = FieldCodec.ForMessage<TowerRecommendFormation>(106u, TowerRecommendFormation.Parser);

	private readonly RepeatedField<TowerRecommendFormation> formations_ = new RepeatedField<TowerRecommendFormation>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool NeedUpdateSeason
	{
		get
		{
			return needUpdateSeason_;
		}
		set
		{
			needUpdateSeason_ = value;
		}
	}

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
	public RepeatedField<TowerRecommendFormation> Formations => formations_;

	public static TowerFormationRecommendResponse Create()
	{
		return new TowerFormationRecommendResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerFormationRecommendResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerFormationRecommendResponse(TowerFormationRecommendResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		needUpdateSeason_ = other.needUpdateSeason_;
		towerConfigId_ = other.towerConfigId_;
		formations_ = other.formations_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerFormationRecommendResponse Clone()
	{
		return new TowerFormationRecommendResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerFormationRecommendResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerFormationRecommendResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (NeedUpdateSeason != other.NeedUpdateSeason)
		{
			return false;
		}
		if (TowerConfigId != other.TowerConfigId)
		{
			return false;
		}
		if (!formations_.Equals(other.formations_))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (NeedUpdateSeason)
		{
			num ^= NeedUpdateSeason.GetHashCode();
		}
		if (TowerConfigId != 0)
		{
			num ^= TowerConfigId.GetHashCode();
		}
		num ^= ((object)formations_).GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ErrorCode);
		}
		if (TowerConfigId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(TowerConfigId);
		}
		formations_.WriteTo(ref output, _repeated_formations_codec);
		if (NeedUpdateSeason)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(NeedUpdateSeason);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (NeedUpdateSeason)
		{
			num += 2;
		}
		if (TowerConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerConfigId);
		}
		num += formations_.CalculateSize(_repeated_formations_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerFormationRecommendResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.NeedUpdateSeason)
			{
				NeedUpdateSeason = other.NeedUpdateSeason;
			}
			if (other.TowerConfigId != 0)
			{
				TowerConfigId = other.TowerConfigId;
			}
			formations_.Add((IEnumerable<TowerRecommendFormation>)other.formations_);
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
			case 24u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 96u:
				TowerConfigId = input.ReadInt32();
				break;
			case 106u:
				formations_.AddEntriesFrom(ref input, _repeated_formations_codec);
				break;
			case 120u:
				NeedUpdateSeason = input.ReadBool();
				break;
			}
		}
	}
}
