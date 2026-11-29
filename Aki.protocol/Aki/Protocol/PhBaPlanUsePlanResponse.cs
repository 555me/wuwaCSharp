using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhBaPlanUsePlanResponse)]
public sealed class PhBaPlanUsePlanResponse : IMessage<PhBaPlanUsePlanResponse>, IMessage, IEquatable<PhBaPlanUsePlanResponse>, IDeepCloneable<PhBaPlanUsePlanResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 12;

	private ErrorCode code_;

	public const int SelfPlanCodeFieldNumber = 10;

	private string selfPlanCode_ = "";

	public const int UsePlanFieldNumber = 11;

	private PhBaOneAllSuitPlan usePlan_;

	public const int FiveStarSwitchFieldNumber = 7;

	private bool fiveStarSwitch_;

	public const int TowPlanSameFieldNumber = 1;

	private bool towPlanSame_;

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
	public string SelfPlanCode
	{
		get
		{
			return selfPlanCode_;
		}
		set
		{
			selfPlanCode_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaOneAllSuitPlan UsePlan
	{
		get
		{
			return usePlan_;
		}
		set
		{
			usePlan_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FiveStarSwitch
	{
		get
		{
			return fiveStarSwitch_;
		}
		set
		{
			fiveStarSwitch_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool TowPlanSame
	{
		get
		{
			return towPlanSame_;
		}
		set
		{
			towPlanSame_ = value;
		}
	}

	public static PhBaPlanUsePlanResponse Create()
	{
		return new PhBaPlanUsePlanResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanUsePlanResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanUsePlanResponse(PhBaPlanUsePlanResponse other)
		: this()
	{
		code_ = other.code_;
		selfPlanCode_ = other.selfPlanCode_;
		usePlan_ = ((other.usePlan_ != null) ? other.usePlan_.Clone() : null);
		fiveStarSwitch_ = other.fiveStarSwitch_;
		towPlanSame_ = other.towPlanSame_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanUsePlanResponse Clone()
	{
		return new PhBaPlanUsePlanResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhBaPlanUsePlanResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhBaPlanUsePlanResponse other)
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
		if (SelfPlanCode != other.SelfPlanCode)
		{
			return false;
		}
		if (!object.Equals(UsePlan, other.UsePlan))
		{
			return false;
		}
		if (FiveStarSwitch != other.FiveStarSwitch)
		{
			return false;
		}
		if (TowPlanSame != other.TowPlanSame)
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
		if (SelfPlanCode.Length != 0)
		{
			num ^= SelfPlanCode.GetHashCode();
		}
		if (usePlan_ != null)
		{
			num ^= UsePlan.GetHashCode();
		}
		if (FiveStarSwitch)
		{
			num ^= FiveStarSwitch.GetHashCode();
		}
		if (TowPlanSame)
		{
			num ^= TowPlanSame.GetHashCode();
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
		if (TowPlanSame)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(TowPlanSame);
		}
		if (FiveStarSwitch)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(FiveStarSwitch);
		}
		if (SelfPlanCode.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(SelfPlanCode);
		}
		if (usePlan_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)UsePlan);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)96);
			output.WriteEnum((int)Code);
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
		if (SelfPlanCode.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SelfPlanCode);
		}
		if (usePlan_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)UsePlan);
		}
		if (FiveStarSwitch)
		{
			num += 2;
		}
		if (TowPlanSame)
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
	public void MergeFrom(PhBaPlanUsePlanResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Code != ErrorCode.Success)
		{
			Code = other.Code;
		}
		if (other.SelfPlanCode.Length != 0)
		{
			SelfPlanCode = other.SelfPlanCode;
		}
		if (other.usePlan_ != null)
		{
			if (usePlan_ == null)
			{
				UsePlan = new PhBaOneAllSuitPlan();
			}
			UsePlan.MergeFrom(other.UsePlan);
		}
		if (other.FiveStarSwitch)
		{
			FiveStarSwitch = other.FiveStarSwitch;
		}
		if (other.TowPlanSame)
		{
			TowPlanSame = other.TowPlanSame;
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
			case 8u:
				TowPlanSame = input.ReadBool();
				break;
			case 56u:
				FiveStarSwitch = input.ReadBool();
				break;
			case 82u:
				SelfPlanCode = input.ReadString();
				break;
			case 90u:
				if (usePlan_ == null)
				{
					UsePlan = new PhBaOneAllSuitPlan();
				}
				input.ReadMessage((IMessage)(object)UsePlan);
				break;
			case 96u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
