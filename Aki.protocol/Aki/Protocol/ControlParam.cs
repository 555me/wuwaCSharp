using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ControlParam : IMessage<ControlParam>, IMessage, IEquatable<ControlParam>, IDeepCloneable<ControlParam>, IBufferMessage
{
	public enum ParamOneofCase
	{
		None = 0,
		TemporaryTeleportParam = 2
	}

	private static readonly MessageParser<ControlParam> _parser = new MessageParser<ControlParam>((Func<ControlParam>)(() => new ControlParam()));

	private UnknownFieldSet _unknownFields;

	public const int ControlTypeFieldNumber = 1;

	private ControlType controlType_;

	public const int TemporaryTeleportParamFieldNumber = 2;

	private object param_;

	private ParamOneofCase paramCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ControlParam> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ControlType ControlType
	{
		get
		{
			return controlType_;
		}
		set
		{
			controlType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ControlTemporaryTeleportParam TemporaryTeleportParam
	{
		get
		{
			if (paramCase_ != ParamOneofCase.TemporaryTeleportParam)
			{
				return null;
			}
			return (ControlTemporaryTeleportParam)param_;
		}
		set
		{
			param_ = value;
			paramCase_ = ((value != null) ? ParamOneofCase.TemporaryTeleportParam : ParamOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParamOneofCase ParamCase => paramCase_;

	public static ControlParam Create()
	{
		return new ControlParam();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ControlParam()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ControlParam(ControlParam other)
		: this()
	{
		controlType_ = other.controlType_;
		if (other.ParamCase == ParamOneofCase.TemporaryTeleportParam)
		{
			TemporaryTeleportParam = other.TemporaryTeleportParam.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ControlParam Clone()
	{
		return new ControlParam(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearParam()
	{
		paramCase_ = ParamOneofCase.None;
		param_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ControlParam);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ControlParam other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ControlType != other.ControlType)
		{
			return false;
		}
		if (!object.Equals(TemporaryTeleportParam, other.TemporaryTeleportParam))
		{
			return false;
		}
		if (ParamCase != other.ParamCase)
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
		if (ControlType != ControlType.Unknown)
		{
			num ^= ControlType.GetHashCode();
		}
		if (paramCase_ == ParamOneofCase.TemporaryTeleportParam)
		{
			num ^= TemporaryTeleportParam.GetHashCode();
		}
		num ^= (int)paramCase_;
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
		if (ControlType != ControlType.Unknown)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)ControlType);
		}
		if (paramCase_ == ParamOneofCase.TemporaryTeleportParam)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)TemporaryTeleportParam);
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
		if (ControlType != ControlType.Unknown)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ControlType);
		}
		if (paramCase_ == ParamOneofCase.TemporaryTeleportParam)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TemporaryTeleportParam);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ControlParam other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ControlType != ControlType.Unknown)
		{
			ControlType = other.ControlType;
		}
		if (other.ParamCase == ParamOneofCase.TemporaryTeleportParam)
		{
			if (TemporaryTeleportParam == null)
			{
				TemporaryTeleportParam = new ControlTemporaryTeleportParam();
			}
			TemporaryTeleportParam.MergeFrom(other.TemporaryTeleportParam);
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
				ControlType = (ControlType)input.ReadEnum();
				break;
			case 18u:
			{
				ControlTemporaryTeleportParam controlTemporaryTeleportParam = new ControlTemporaryTeleportParam();
				if (paramCase_ == ParamOneofCase.TemporaryTeleportParam)
				{
					controlTemporaryTeleportParam.MergeFrom(TemporaryTeleportParam);
				}
				input.ReadMessage((IMessage)(object)controlTemporaryTeleportParam);
				TemporaryTeleportParam = controlTemporaryTeleportParam;
				break;
			}
			}
		}
	}
}
