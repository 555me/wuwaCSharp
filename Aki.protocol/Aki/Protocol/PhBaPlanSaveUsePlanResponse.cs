using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhBaPlanSaveUsePlanResponse)]
public sealed class PhBaPlanSaveUsePlanResponse : IMessage<PhBaPlanSaveUsePlanResponse>, IMessage, IEquatable<PhBaPlanSaveUsePlanResponse>, IDeepCloneable<PhBaPlanSaveUsePlanResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 11;

	private ErrorCode code_;

	public const int SelfPlanCodeFieldNumber = 3;

	private string selfPlanCode_ = "";

	public const int TowPlanSameFieldNumber = 2;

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

	public static PhBaPlanSaveUsePlanResponse Create()
	{
		return new PhBaPlanSaveUsePlanResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanSaveUsePlanResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanSaveUsePlanResponse(PhBaPlanSaveUsePlanResponse other)
		: this()
	{
		code_ = other.code_;
		selfPlanCode_ = other.selfPlanCode_;
		towPlanSame_ = other.towPlanSame_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhBaPlanSaveUsePlanResponse Clone()
	{
		return new PhBaPlanSaveUsePlanResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhBaPlanSaveUsePlanResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhBaPlanSaveUsePlanResponse other)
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
			output.WriteRawTag((byte)16);
			output.WriteBool(TowPlanSame);
		}
		if (SelfPlanCode.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(SelfPlanCode);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)88);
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
	public void MergeFrom(PhBaPlanSaveUsePlanResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.SelfPlanCode.Length != 0)
			{
				SelfPlanCode = other.SelfPlanCode;
			}
			if (other.TowPlanSame)
			{
				TowPlanSame = other.TowPlanSame;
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
			case 16u:
				TowPlanSame = input.ReadBool();
				break;
			case 26u:
				SelfPlanCode = input.ReadString();
				break;
			case 88u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
