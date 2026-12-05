using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.InvestResponse)]
public sealed class InvestResponse : IMessage<InvestResponse>, IMessage, IEquatable<InvestResponse>, IDeepCloneable<InvestResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 11;

	private ErrorCode errorCode_;

	public const int GoldFieldNumber = 10;

	private int gold_;

	public const int SuccessFieldNumber = 14;

	private bool success_;

	public const int EvaluationLevelFieldNumber = 8;

	private int evaluationLevel_;

	public const int RoleProperSettleFieldNumber = 2;

	private static readonly FieldCodec<RoleProperSettle> _repeated_roleProperSettle_codec = FieldCodec.ForMessage<RoleProperSettle>(18u, Aki.Protocol.RoleProperSettle.Parser);

	private readonly RepeatedField<RoleProperSettle> roleProperSettle_ = new RepeatedField<RoleProperSettle>();

	public const int HeatFieldNumber = 1;

	private int heat_;

	public const int BaseGoldFieldNumber = 9;

	private int baseGold_;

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
	public int Gold
	{
		get
		{
			return gold_;
		}
		set
		{
			gold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Success
	{
		get
		{
			return success_;
		}
		set
		{
			success_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EvaluationLevel
	{
		get
		{
			return evaluationLevel_;
		}
		set
		{
			evaluationLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleProperSettle> RoleProperSettle => roleProperSettle_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Heat
	{
		get
		{
			return heat_;
		}
		set
		{
			heat_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BaseGold
	{
		get
		{
			return baseGold_;
		}
		set
		{
			baseGold_ = value;
		}
	}

	public static InvestResponse Create()
	{
		return new InvestResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InvestResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InvestResponse(InvestResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		gold_ = other.gold_;
		success_ = other.success_;
		evaluationLevel_ = other.evaluationLevel_;
		roleProperSettle_ = other.roleProperSettle_.Clone();
		heat_ = other.heat_;
		baseGold_ = other.baseGold_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InvestResponse Clone()
	{
		return new InvestResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InvestResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InvestResponse other)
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
		if (Gold != other.Gold)
		{
			return false;
		}
		if (Success != other.Success)
		{
			return false;
		}
		if (EvaluationLevel != other.EvaluationLevel)
		{
			return false;
		}
		if (!roleProperSettle_.Equals(other.roleProperSettle_))
		{
			return false;
		}
		if (Heat != other.Heat)
		{
			return false;
		}
		if (BaseGold != other.BaseGold)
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
		if (Gold != 0)
		{
			num ^= Gold.GetHashCode();
		}
		if (Success)
		{
			num ^= Success.GetHashCode();
		}
		if (EvaluationLevel != 0)
		{
			num ^= EvaluationLevel.GetHashCode();
		}
		num ^= ((object)roleProperSettle_).GetHashCode();
		if (Heat != 0)
		{
			num ^= Heat.GetHashCode();
		}
		if (BaseGold != 0)
		{
			num ^= BaseGold.GetHashCode();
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
		if (Heat != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Heat);
		}
		roleProperSettle_.WriteTo(ref output, _repeated_roleProperSettle_codec);
		if (EvaluationLevel != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(EvaluationLevel);
		}
		if (BaseGold != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(BaseGold);
		}
		if (Gold != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(Gold);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)ErrorCode);
		}
		if (Success)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(Success);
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
		if (Gold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Gold);
		}
		if (Success)
		{
			num += 2;
		}
		if (EvaluationLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EvaluationLevel);
		}
		num += roleProperSettle_.CalculateSize(_repeated_roleProperSettle_codec);
		if (Heat != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Heat);
		}
		if (BaseGold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BaseGold);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InvestResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.Gold != 0)
			{
				Gold = other.Gold;
			}
			if (other.Success)
			{
				Success = other.Success;
			}
			if (other.EvaluationLevel != 0)
			{
				EvaluationLevel = other.EvaluationLevel;
			}
			roleProperSettle_.Add((IEnumerable<RoleProperSettle>)other.roleProperSettle_);
			if (other.Heat != 0)
			{
				Heat = other.Heat;
			}
			if (other.BaseGold != 0)
			{
				BaseGold = other.BaseGold;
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
				Heat = input.ReadInt32();
				break;
			case 18u:
				roleProperSettle_.AddEntriesFrom(ref input, _repeated_roleProperSettle_codec);
				break;
			case 64u:
				EvaluationLevel = input.ReadInt32();
				break;
			case 72u:
				BaseGold = input.ReadInt32();
				break;
			case 80u:
				Gold = input.ReadInt32();
				break;
			case 88u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 112u:
				Success = input.ReadBool();
				break;
			}
		}
	}
}
