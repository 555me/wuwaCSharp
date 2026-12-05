using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class VarRefPb : IMessage<VarRefPb>, IMessage, IEquatable<VarRefPb>, IDeepCloneable<VarRefPb>, IBufferMessage
{
	public enum VarRefOneofCase
	{
		None = 0,
		ConstVarRef = 2,
		SelfVarRef = 3,
		GlobalVarRef = 4
	}

	private UnknownFieldSet _unknownFields;

	public const int SourceTypeFieldNumber = 1;

	private int sourceType_;

	public const int ConstVarRefFieldNumber = 2;

	public const int SelfVarRefFieldNumber = 3;

	public const int GlobalVarRefFieldNumber = 4;

	private object varRef_;

	private VarRefOneofCase varRefCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SourceType
	{
		get
		{
			return sourceType_;
		}
		set
		{
			sourceType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConstVarRefPb ConstVarRef
	{
		get
		{
			if (varRefCase_ != VarRefOneofCase.ConstVarRef)
			{
				return null;
			}
			return (ConstVarRefPb)varRef_;
		}
		set
		{
			varRef_ = value;
			varRefCase_ = ((value != null) ? VarRefOneofCase.ConstVarRef : VarRefOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SelfVarRefPb SelfVarRef
	{
		get
		{
			if (varRefCase_ != VarRefOneofCase.SelfVarRef)
			{
				return null;
			}
			return (SelfVarRefPb)varRef_;
		}
		set
		{
			varRef_ = value;
			varRefCase_ = ((value != null) ? VarRefOneofCase.SelfVarRef : VarRefOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GlobalVarRefPb GlobalVarRef
	{
		get
		{
			if (varRefCase_ != VarRefOneofCase.GlobalVarRef)
			{
				return null;
			}
			return (GlobalVarRefPb)varRef_;
		}
		set
		{
			varRef_ = value;
			varRefCase_ = ((value != null) ? VarRefOneofCase.GlobalVarRef : VarRefOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VarRefOneofCase VarRefCase => varRefCase_;

	public static VarRefPb Create()
	{
		return new VarRefPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VarRefPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VarRefPb(VarRefPb other)
		: this()
	{
		sourceType_ = other.sourceType_;
		switch (other.VarRefCase)
		{
		case VarRefOneofCase.ConstVarRef:
			ConstVarRef = other.ConstVarRef.Clone();
			break;
		case VarRefOneofCase.SelfVarRef:
			SelfVarRef = other.SelfVarRef.Clone();
			break;
		case VarRefOneofCase.GlobalVarRef:
			GlobalVarRef = other.GlobalVarRef.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VarRefPb Clone()
	{
		return new VarRefPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearVarRef()
	{
		varRefCase_ = VarRefOneofCase.None;
		varRef_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VarRefPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VarRefPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SourceType != other.SourceType)
		{
			return false;
		}
		if (!object.Equals(ConstVarRef, other.ConstVarRef))
		{
			return false;
		}
		if (!object.Equals(SelfVarRef, other.SelfVarRef))
		{
			return false;
		}
		if (!object.Equals(GlobalVarRef, other.GlobalVarRef))
		{
			return false;
		}
		if (VarRefCase != other.VarRefCase)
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
		if (SourceType != 0)
		{
			num ^= SourceType.GetHashCode();
		}
		if (varRefCase_ == VarRefOneofCase.ConstVarRef)
		{
			num ^= ConstVarRef.GetHashCode();
		}
		if (varRefCase_ == VarRefOneofCase.SelfVarRef)
		{
			num ^= SelfVarRef.GetHashCode();
		}
		if (varRefCase_ == VarRefOneofCase.GlobalVarRef)
		{
			num ^= GlobalVarRef.GetHashCode();
		}
		num ^= (int)varRefCase_;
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
		if (SourceType != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SourceType);
		}
		if (varRefCase_ == VarRefOneofCase.ConstVarRef)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)ConstVarRef);
		}
		if (varRefCase_ == VarRefOneofCase.SelfVarRef)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)SelfVarRef);
		}
		if (varRefCase_ == VarRefOneofCase.GlobalVarRef)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)GlobalVarRef);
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
		if (SourceType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceType);
		}
		if (varRefCase_ == VarRefOneofCase.ConstVarRef)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ConstVarRef);
		}
		if (varRefCase_ == VarRefOneofCase.SelfVarRef)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SelfVarRef);
		}
		if (varRefCase_ == VarRefOneofCase.GlobalVarRef)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GlobalVarRef);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VarRefPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SourceType != 0)
		{
			SourceType = other.SourceType;
		}
		switch (other.VarRefCase)
		{
		case VarRefOneofCase.ConstVarRef:
			if (ConstVarRef == null)
			{
				ConstVarRef = new ConstVarRefPb();
			}
			ConstVarRef.MergeFrom(other.ConstVarRef);
			break;
		case VarRefOneofCase.SelfVarRef:
			if (SelfVarRef == null)
			{
				SelfVarRef = new SelfVarRefPb();
			}
			SelfVarRef.MergeFrom(other.SelfVarRef);
			break;
		case VarRefOneofCase.GlobalVarRef:
			if (GlobalVarRef == null)
			{
				GlobalVarRef = new GlobalVarRefPb();
			}
			GlobalVarRef.MergeFrom(other.GlobalVarRef);
			break;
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
				SourceType = input.ReadInt32();
				break;
			case 18u:
			{
				ConstVarRefPb constVarRefPb = new ConstVarRefPb();
				if (varRefCase_ == VarRefOneofCase.ConstVarRef)
				{
					constVarRefPb.MergeFrom(ConstVarRef);
				}
				input.ReadMessage((IMessage)(object)constVarRefPb);
				ConstVarRef = constVarRefPb;
				break;
			}
			case 26u:
			{
				SelfVarRefPb selfVarRefPb = new SelfVarRefPb();
				if (varRefCase_ == VarRefOneofCase.SelfVarRef)
				{
					selfVarRefPb.MergeFrom(SelfVarRef);
				}
				input.ReadMessage((IMessage)(object)selfVarRefPb);
				SelfVarRef = selfVarRefPb;
				break;
			}
			case 34u:
			{
				GlobalVarRefPb globalVarRefPb = new GlobalVarRefPb();
				if (varRefCase_ == VarRefOneofCase.GlobalVarRef)
				{
					globalVarRefPb.MergeFrom(GlobalVarRef);
				}
				input.ReadMessage((IMessage)(object)globalVarRefPb);
				GlobalVarRef = globalVarRefPb;
				break;
			}
			}
		}
	}
}
