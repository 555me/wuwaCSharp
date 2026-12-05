using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CookingDataResponse)]
public sealed class CookingDataResponse : IMessage<CookingDataResponse>, IMessage, IEquatable<CookingDataResponse>, IDeepCloneable<CookingDataResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 9;

	private ErrorCode code_;

	public const int CookingInfoFieldNumber = 14;

	private CookingInfo cookingInfo_;

	public const int FoodFormulaInfosFieldNumber = 6;

	private static readonly FieldCodec<SingleFoodFormulaInfo> _repeated_foodFormulaInfos_codec = FieldCodec.ForMessage<SingleFoodFormulaInfo>(50u, SingleFoodFormulaInfo.Parser);

	private readonly RepeatedField<SingleFoodFormulaInfo> foodFormulaInfos_ = new RepeatedField<SingleFoodFormulaInfo>();

	public const int ProcessedFoodFormulaInfosFieldNumber = 1;

	private static readonly FieldCodec<SingleProcessedFoodFormulaInfo> _repeated_processedFoodFormulaInfos_codec = FieldCodec.ForMessage<SingleProcessedFoodFormulaInfo>(10u, SingleProcessedFoodFormulaInfo.Parser);

	private readonly RepeatedField<SingleProcessedFoodFormulaInfo> processedFoodFormulaInfos_ = new RepeatedField<SingleProcessedFoodFormulaInfo>();

	public const int FormulaConfigsFieldNumber = 4;

	private static readonly FieldCodec<OneFormulaConfig> _repeated_formulaConfigs_codec = FieldCodec.ForMessage<OneFormulaConfig>(34u, OneFormulaConfig.Parser);

	private readonly RepeatedField<OneFormulaConfig> formulaConfigs_ = new RepeatedField<OneFormulaConfig>();

	public const int LimitRefreshTimeFieldNumber = 12;

	private long limitRefreshTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookingInfo CookingInfo
	{
		get
		{
			return cookingInfo_;
		}
		set
		{
			cookingInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SingleFoodFormulaInfo> FoodFormulaInfos => foodFormulaInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SingleProcessedFoodFormulaInfo> ProcessedFoodFormulaInfos => processedFoodFormulaInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OneFormulaConfig> FormulaConfigs => formulaConfigs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitRefreshTime
	{
		get
		{
			return limitRefreshTime_;
		}
		set
		{
			limitRefreshTime_ = value;
		}
	}

	public static CookingDataResponse Create()
	{
		return new CookingDataResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookingDataResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookingDataResponse(CookingDataResponse other)
		: this()
	{
		code_ = other.code_;
		cookingInfo_ = ((other.cookingInfo_ != null) ? other.cookingInfo_.Clone() : null);
		foodFormulaInfos_ = other.foodFormulaInfos_.Clone();
		processedFoodFormulaInfos_ = other.processedFoodFormulaInfos_.Clone();
		formulaConfigs_ = other.formulaConfigs_.Clone();
		limitRefreshTime_ = other.limitRefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CookingDataResponse Clone()
	{
		return new CookingDataResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CookingDataResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CookingDataResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (!object.Equals(CookingInfo, other.CookingInfo))
		{
			return false;
		}
		if (!foodFormulaInfos_.Equals(other.foodFormulaInfos_))
		{
			return false;
		}
		if (!processedFoodFormulaInfos_.Equals(other.processedFoodFormulaInfos_))
		{
			return false;
		}
		if (!formulaConfigs_.Equals(other.formulaConfigs_))
		{
			return false;
		}
		if (LimitRefreshTime != other.LimitRefreshTime)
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		if (cookingInfo_ != null)
		{
			num ^= CookingInfo.GetHashCode();
		}
		num ^= ((object)foodFormulaInfos_).GetHashCode();
		num ^= ((object)processedFoodFormulaInfos_).GetHashCode();
		num ^= ((object)formulaConfigs_).GetHashCode();
		if (LimitRefreshTime != 0L)
		{
			num ^= LimitRefreshTime.GetHashCode();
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
		processedFoodFormulaInfos_.WriteTo(ref output, _repeated_processedFoodFormulaInfos_codec);
		formulaConfigs_.WriteTo(ref output, _repeated_formulaConfigs_codec);
		foodFormulaInfos_.WriteTo(ref output, _repeated_foodFormulaInfos_codec);
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)Code);
		}
		if (LimitRefreshTime != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(LimitRefreshTime);
		}
		if (cookingInfo_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)CookingInfo);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (cookingInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CookingInfo);
		}
		num += foodFormulaInfos_.CalculateSize(_repeated_foodFormulaInfos_codec);
		num += processedFoodFormulaInfos_.CalculateSize(_repeated_processedFoodFormulaInfos_codec);
		num += formulaConfigs_.CalculateSize(_repeated_formulaConfigs_codec);
		if (LimitRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitRefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CookingDataResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Code != ErrorCode.Success)
		{
			Code = other.Code;
		}
		if (other.cookingInfo_ != null)
		{
			if (cookingInfo_ == null)
			{
				CookingInfo = new CookingInfo();
			}
			CookingInfo.MergeFrom(other.CookingInfo);
		}
		foodFormulaInfos_.Add((IEnumerable<SingleFoodFormulaInfo>)other.foodFormulaInfos_);
		processedFoodFormulaInfos_.Add((IEnumerable<SingleProcessedFoodFormulaInfo>)other.processedFoodFormulaInfos_);
		formulaConfigs_.Add((IEnumerable<OneFormulaConfig>)other.formulaConfigs_);
		if (other.LimitRefreshTime != 0L)
		{
			LimitRefreshTime = other.LimitRefreshTime;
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
				processedFoodFormulaInfos_.AddEntriesFrom(ref input, _repeated_processedFoodFormulaInfos_codec);
				break;
			case 34u:
				formulaConfigs_.AddEntriesFrom(ref input, _repeated_formulaConfigs_codec);
				break;
			case 50u:
				foodFormulaInfos_.AddEntriesFrom(ref input, _repeated_foodFormulaInfos_codec);
				break;
			case 72u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 96u:
				LimitRefreshTime = input.ReadInt64();
				break;
			case 114u:
				if (cookingInfo_ == null)
				{
					CookingInfo = new CookingInfo();
				}
				input.ReadMessage((IMessage)(object)CookingInfo);
				break;
			}
		}
	}
}
