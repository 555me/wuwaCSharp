using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhBaPlanFindPlanResponse)]
public sealed class PhBaPlanFindPlanResponse : IMessage<PhBaPlanFindPlanResponse>, IMessage, IEquatable<PhBaPlanFindPlanResponse>, IDeepCloneable<PhBaPlanFindPlanResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 4;

	private ErrorCode code_;

	public const int PlanFieldNumber = 14;

	private PhBaOneAllSuitPlan plan_;

	public const int TowPlanSameFieldNumber = 9;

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
	public PhBaOneAllSuitPlan Plan
	{
		get
		{
			return plan_;
		}
		set
		{
			plan_ = value;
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

	public static PhBaPlanFindPlanResponse Create()
	{
		return new PhBaPlanFindPlanResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanFindPlanResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanFindPlanResponse(PhBaPlanFindPlanResponse other)
		: this()
	{
		code_ = other.code_;
		plan_ = ((other.plan_ != null) ? other.plan_.Clone() : null);
		towPlanSame_ = other.towPlanSame_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanFindPlanResponse Clone()
	{
		return new PhBaPlanFindPlanResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhBaPlanFindPlanResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhBaPlanFindPlanResponse other)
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
		if (!object.Equals(Plan, other.Plan))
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
		if (plan_ != null)
		{
			num ^= Plan.GetHashCode();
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
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)Code);
		}
		if (TowPlanSame)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(TowPlanSame);
		}
		if (plan_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)Plan);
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
		if (plan_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Plan);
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
	public void MergeFrom(PhBaPlanFindPlanResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Code != ErrorCode.Success)
		{
			Code = other.Code;
		}
		if (other.plan_ != null)
		{
			if (plan_ == null)
			{
				Plan = new PhBaOneAllSuitPlan();
			}
			Plan.MergeFrom(other.Plan);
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
			case 32u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 72u:
				TowPlanSame = input.ReadBool();
				break;
			case 114u:
				if (plan_ == null)
				{
					Plan = new PhBaOneAllSuitPlan();
				}
				input.ReadMessage((IMessage)(object)Plan);
				break;
			}
		}
	}
}
