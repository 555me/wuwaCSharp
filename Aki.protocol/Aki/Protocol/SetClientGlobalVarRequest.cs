using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SetClientGlobalVarRequest)]
public sealed class SetClientGlobalVarRequest : IMessage<SetClientGlobalVarRequest>, IMessage, IEquatable<SetClientGlobalVarRequest>, IDeepCloneable<SetClientGlobalVarRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int VarNameFieldNumber = 6;

	private string varName_ = "";

	public const int VarDefinePbFieldNumber = 2;

	private VarDefinePb varDefinePb_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string VarName
	{
		get
		{
			return varName_;
		}
		set
		{
			varName_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VarDefinePb VarDefinePb
	{
		get
		{
			return varDefinePb_;
		}
		set
		{
			varDefinePb_ = value;
		}
	}

	public static SetClientGlobalVarRequest Create()
	{
		return new SetClientGlobalVarRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SetClientGlobalVarRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SetClientGlobalVarRequest(SetClientGlobalVarRequest other)
		: this()
	{
		varName_ = other.varName_;
		varDefinePb_ = ((other.varDefinePb_ != null) ? other.varDefinePb_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SetClientGlobalVarRequest Clone()
	{
		return new SetClientGlobalVarRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SetClientGlobalVarRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SetClientGlobalVarRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (VarName != other.VarName)
		{
			return false;
		}
		if (!object.Equals(VarDefinePb, other.VarDefinePb))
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
		if (VarName.Length != 0)
		{
			num ^= VarName.GetHashCode();
		}
		if (varDefinePb_ != null)
		{
			num ^= VarDefinePb.GetHashCode();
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
		if (varDefinePb_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)VarDefinePb);
		}
		if (VarName.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(VarName);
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
		if (VarName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(VarName);
		}
		if (varDefinePb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VarDefinePb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SetClientGlobalVarRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.VarName.Length != 0)
		{
			VarName = other.VarName;
		}
		if (other.varDefinePb_ != null)
		{
			if (varDefinePb_ == null)
			{
				VarDefinePb = new VarDefinePb();
			}
			VarDefinePb.MergeFrom(other.VarDefinePb);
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
			case 18u:
				if (varDefinePb_ == null)
				{
					VarDefinePb = new VarDefinePb();
				}
				input.ReadMessage((IMessage)(object)VarDefinePb);
				break;
			case 50u:
				VarName = input.ReadString();
				break;
			}
		}
	}
}
