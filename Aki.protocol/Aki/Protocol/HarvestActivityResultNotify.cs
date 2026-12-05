using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HarvestActivityResultNotify)]
public sealed class HarvestActivityResultNotify : IMessage<HarvestActivityResultNotify>, IMessage, IEquatable<HarvestActivityResultNotify>, IDeepCloneable<HarvestActivityResultNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SuccFieldNumber = 7;

	private bool succ_;

	public const int CurPointFieldNumber = 12;

	private int curPoint_;

	public const int HisPointFieldNumber = 5;

	private int hisPoint_;

	public const int ErrorCodeFieldNumber = 14;

	private ErrorCode errorCode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Succ
	{
		get
		{
			return succ_;
		}
		set
		{
			succ_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurPoint
	{
		get
		{
			return curPoint_;
		}
		set
		{
			curPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HisPoint
	{
		get
		{
			return hisPoint_;
		}
		set
		{
			hisPoint_ = value;
		}
	}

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

	public static HarvestActivityResultNotify Create()
	{
		return new HarvestActivityResultNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestActivityResultNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestActivityResultNotify(HarvestActivityResultNotify other)
		: this()
	{
		succ_ = other.succ_;
		curPoint_ = other.curPoint_;
		hisPoint_ = other.hisPoint_;
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HarvestActivityResultNotify Clone()
	{
		return new HarvestActivityResultNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HarvestActivityResultNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HarvestActivityResultNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Succ != other.Succ)
		{
			return false;
		}
		if (CurPoint != other.CurPoint)
		{
			return false;
		}
		if (HisPoint != other.HisPoint)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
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
		if (Succ)
		{
			num ^= Succ.GetHashCode();
		}
		if (CurPoint != 0)
		{
			num ^= CurPoint.GetHashCode();
		}
		if (HisPoint != 0)
		{
			num ^= HisPoint.GetHashCode();
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (HisPoint != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(HisPoint);
		}
		if (Succ)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(Succ);
		}
		if (CurPoint != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(CurPoint);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)ErrorCode);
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
		if (Succ)
		{
			num += 2;
		}
		if (CurPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurPoint);
		}
		if (HisPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HisPoint);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HarvestActivityResultNotify other)
	{
		if (other != null)
		{
			if (other.Succ)
			{
				Succ = other.Succ;
			}
			if (other.CurPoint != 0)
			{
				CurPoint = other.CurPoint;
			}
			if (other.HisPoint != 0)
			{
				HisPoint = other.HisPoint;
			}
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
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
			case 40u:
				HisPoint = input.ReadInt32();
				break;
			case 56u:
				Succ = input.ReadBool();
				break;
			case 96u:
				CurPoint = input.ReadInt32();
				break;
			case 112u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
