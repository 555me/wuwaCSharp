using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorFightGameOverNotify)]
public sealed class MotorFightGameOverNotify : IMessage<MotorFightGameOverNotify>, IMessage, IEquatable<MotorFightGameOverNotify>, IDeepCloneable<MotorFightGameOverNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int WinFieldNumber = 13;

	private bool win_;

	public const int ResultFieldNumber = 11;

	private MotorFightResult result_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Win
	{
		get
		{
			return win_;
		}
		set
		{
			win_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightResult Result
	{
		get
		{
			return result_;
		}
		set
		{
			result_ = value;
		}
	}

	public static MotorFightGameOverNotify Create()
	{
		return new MotorFightGameOverNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightGameOverNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightGameOverNotify(MotorFightGameOverNotify other)
		: this()
	{
		win_ = other.win_;
		result_ = ((other.result_ != null) ? other.result_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorFightGameOverNotify Clone()
	{
		return new MotorFightGameOverNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorFightGameOverNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorFightGameOverNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Win != other.Win)
		{
			return false;
		}
		if (!object.Equals(Result, other.Result))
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
		if (Win)
		{
			num ^= Win.GetHashCode();
		}
		if (result_ != null)
		{
			num ^= Result.GetHashCode();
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
		if (result_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)Result);
		}
		if (Win)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(Win);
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
		if (Win)
		{
			num += 2;
		}
		if (result_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Result);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorFightGameOverNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Win)
		{
			Win = other.Win;
		}
		if (other.result_ != null)
		{
			if (result_ == null)
			{
				Result = new MotorFightResult();
			}
			Result.MergeFrom(other.Result);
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
			case 90u:
				if (result_ == null)
				{
					Result = new MotorFightResult();
				}
				input.ReadMessage((IMessage)(object)Result);
				break;
			case 104u:
				Win = input.ReadBool();
				break;
			}
		}
	}
}
