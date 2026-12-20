using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.OperationRestrictionNotify)]
public sealed class OperationRestrictionNotify : IMessage<OperationRestrictionNotify>, IMessage, IEquatable<OperationRestrictionNotify>, IDeepCloneable<OperationRestrictionNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ParamsFieldNumber = 10;

	private string params_ = "";

	public const int IsNullFieldNumber = 3;

	private bool isNull_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Params
	{
		get
		{
			return params_;
		}
		set
		{
			params_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNull
	{
		get
		{
			return isNull_;
		}
		set
		{
			isNull_ = value;
		}
	}

	public static OperationRestrictionNotify Create()
	{
		return new OperationRestrictionNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OperationRestrictionNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OperationRestrictionNotify(OperationRestrictionNotify other)
		: this()
	{
		params_ = other.params_;
		isNull_ = other.isNull_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OperationRestrictionNotify Clone()
	{
		return new OperationRestrictionNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OperationRestrictionNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OperationRestrictionNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Params != other.Params)
		{
			return false;
		}
		if (IsNull != other.IsNull)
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
		if (Params.Length != 0)
		{
			num ^= Params.GetHashCode();
		}
		if (IsNull)
		{
			num ^= IsNull.GetHashCode();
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
		if (IsNull)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsNull);
		}
		if (Params.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(Params);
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
		if (Params.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Params);
		}
		if (IsNull)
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
	public void MergeFrom(OperationRestrictionNotify other)
	{
		if (other != null)
		{
			if (other.Params.Length != 0)
			{
				Params = other.Params;
			}
			if (other.IsNull)
			{
				IsNull = other.IsNull;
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
			case 24u:
				IsNull = input.ReadBool();
				break;
			case 82u:
				Params = input.ReadString();
				break;
			}
		}
	}
}
