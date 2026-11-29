using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CreatureDetailResponse)]
public sealed class CreatureDetailResponse : IMessage<CreatureDetailResponse>, IMessage, IEquatable<CreatureDetailResponse>, IDeepCloneable<CreatureDetailResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 8;

	private ErrorCode errorCode_;

	public const int IdFieldNumber = 11;

	private long id_;

	public const int CurCountFieldNumber = 2;

	private int curCount_;

	public const int NextRefreshTimeFieldNumber = 12;

	private long nextRefreshTime_;

	public const int ConfigIndexFieldNumber = 14;

	private int configIndex_;

	public const int AreaIndexFieldNumber = 6;

	private int areaIndex_;

	public const int ExistCountFieldNumber = 10;

	private int existCount_;

	public const int ConditionSatisfyFieldNumber = 5;

	private bool conditionSatisfy_;

	public const int AliveEntitiesFieldNumber = 3;

	private static readonly FieldCodec<DynamicEntityInformation> _repeated_aliveEntities_codec = FieldCodec.ForMessage<DynamicEntityInformation>(26u, DynamicEntityInformation.Parser);

	private readonly RepeatedField<DynamicEntityInformation> aliveEntities_ = new RepeatedField<DynamicEntityInformation>();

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
	public int CurCount
	{
		get
		{
			return curCount_;
		}
		set
		{
			curCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NextRefreshTime
	{
		get
		{
			return nextRefreshTime_;
		}
		set
		{
			nextRefreshTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigIndex
	{
		get
		{
			return configIndex_;
		}
		set
		{
			configIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AreaIndex
	{
		get
		{
			return areaIndex_;
		}
		set
		{
			areaIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ExistCount
	{
		get
		{
			return existCount_;
		}
		set
		{
			existCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ConditionSatisfy
	{
		get
		{
			return conditionSatisfy_;
		}
		set
		{
			conditionSatisfy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DynamicEntityInformation> AliveEntities => aliveEntities_;

	public static CreatureDetailResponse Create()
	{
		return new CreatureDetailResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreatureDetailResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreatureDetailResponse(CreatureDetailResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		id_ = other.id_;
		curCount_ = other.curCount_;
		nextRefreshTime_ = other.nextRefreshTime_;
		configIndex_ = other.configIndex_;
		areaIndex_ = other.areaIndex_;
		existCount_ = other.existCount_;
		conditionSatisfy_ = other.conditionSatisfy_;
		aliveEntities_ = other.aliveEntities_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CreatureDetailResponse Clone()
	{
		return new CreatureDetailResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CreatureDetailResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CreatureDetailResponse other)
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
		if (Id != other.Id)
		{
			return false;
		}
		if (CurCount != other.CurCount)
		{
			return false;
		}
		if (NextRefreshTime != other.NextRefreshTime)
		{
			return false;
		}
		if (ConfigIndex != other.ConfigIndex)
		{
			return false;
		}
		if (AreaIndex != other.AreaIndex)
		{
			return false;
		}
		if (ExistCount != other.ExistCount)
		{
			return false;
		}
		if (ConditionSatisfy != other.ConditionSatisfy)
		{
			return false;
		}
		if (!aliveEntities_.Equals(other.aliveEntities_))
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
		if (Id != 0L)
		{
			num ^= Id.GetHashCode();
		}
		if (CurCount != 0)
		{
			num ^= CurCount.GetHashCode();
		}
		if (NextRefreshTime != 0L)
		{
			num ^= NextRefreshTime.GetHashCode();
		}
		if (ConfigIndex != 0)
		{
			num ^= ConfigIndex.GetHashCode();
		}
		if (AreaIndex != 0)
		{
			num ^= AreaIndex.GetHashCode();
		}
		if (ExistCount != 0)
		{
			num ^= ExistCount.GetHashCode();
		}
		if (ConditionSatisfy)
		{
			num ^= ConditionSatisfy.GetHashCode();
		}
		num ^= ((object)aliveEntities_).GetHashCode();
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
		if (CurCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurCount);
		}
		aliveEntities_.WriteTo(ref output, _repeated_aliveEntities_codec);
		if (ConditionSatisfy)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(ConditionSatisfy);
		}
		if (AreaIndex != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(AreaIndex);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)64);
			output.WriteEnum((int)ErrorCode);
		}
		if (ExistCount != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(ExistCount);
		}
		if (Id != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(Id);
		}
		if (NextRefreshTime != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(NextRefreshTime);
		}
		if (ConfigIndex != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ConfigIndex);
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
		if (Id != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Id);
		}
		if (CurCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurCount);
		}
		if (NextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextRefreshTime);
		}
		if (ConfigIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigIndex);
		}
		if (AreaIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaIndex);
		}
		if (ExistCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ExistCount);
		}
		if (ConditionSatisfy)
		{
			num += 2;
		}
		num += aliveEntities_.CalculateSize(_repeated_aliveEntities_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CreatureDetailResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.Id != 0L)
			{
				Id = other.Id;
			}
			if (other.CurCount != 0)
			{
				CurCount = other.CurCount;
			}
			if (other.NextRefreshTime != 0L)
			{
				NextRefreshTime = other.NextRefreshTime;
			}
			if (other.ConfigIndex != 0)
			{
				ConfigIndex = other.ConfigIndex;
			}
			if (other.AreaIndex != 0)
			{
				AreaIndex = other.AreaIndex;
			}
			if (other.ExistCount != 0)
			{
				ExistCount = other.ExistCount;
			}
			if (other.ConditionSatisfy)
			{
				ConditionSatisfy = other.ConditionSatisfy;
			}
			aliveEntities_.Add((IEnumerable<DynamicEntityInformation>)other.aliveEntities_);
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
			case 16u:
				CurCount = input.ReadInt32();
				break;
			case 26u:
				aliveEntities_.AddEntriesFrom(ref input, _repeated_aliveEntities_codec);
				break;
			case 40u:
				ConditionSatisfy = input.ReadBool();
				break;
			case 48u:
				AreaIndex = input.ReadInt32();
				break;
			case 64u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 80u:
				ExistCount = input.ReadInt32();
				break;
			case 88u:
				Id = input.ReadInt64();
				break;
			case 96u:
				NextRefreshTime = input.ReadInt64();
				break;
			case 112u:
				ConfigIndex = input.ReadInt32();
				break;
			}
		}
	}
}
