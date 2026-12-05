using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EnableFunctionInfo : IMessage<EnableFunctionInfo>, IMessage, IEquatable<EnableFunctionInfo>, IDeepCloneable<EnableFunctionInfo>, IBufferMessage
{
	public enum ParamOneofCase
	{
		None = 0,
		FBParamList = 3
	}

	private static readonly MessageParser<EnableFunctionInfo> _parser = new MessageParser<EnableFunctionInfo>((Func<EnableFunctionInfo>)(() => new EnableFunctionInfo()));

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private EnableFunctionType type_;

	public const int IsEnableFieldNumber = 2;

	private bool isEnable_;

	public const int FBParamListFieldNumber = 3;

	private object param_;

	private ParamOneofCase paramCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EnableFunctionInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableFunctionType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsEnable
	{
		get
		{
			return isEnable_;
		}
		set
		{
			isEnable_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableFBParam FBParamList
	{
		get
		{
			if (paramCase_ != ParamOneofCase.FBParamList)
			{
				return null;
			}
			return (EnableFBParam)param_;
		}
		set
		{
			param_ = value;
			paramCase_ = ((value != null) ? ParamOneofCase.FBParamList : ParamOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ParamOneofCase ParamCase => paramCase_;

	public static EnableFunctionInfo Create()
	{
		return new EnableFunctionInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableFunctionInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableFunctionInfo(EnableFunctionInfo other)
		: this()
	{
		type_ = other.type_;
		isEnable_ = other.isEnable_;
		if (other.ParamCase == ParamOneofCase.FBParamList)
		{
			FBParamList = other.FBParamList.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnableFunctionInfo Clone()
	{
		return new EnableFunctionInfo(this);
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
		return Equals(other as EnableFunctionInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnableFunctionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (IsEnable != other.IsEnable)
		{
			return false;
		}
		if (!object.Equals(FBParamList, other.FBParamList))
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
		if (Type != EnableFunctionType.Invalid)
		{
			num ^= Type.GetHashCode();
		}
		if (IsEnable)
		{
			num ^= IsEnable.GetHashCode();
		}
		if (paramCase_ == ParamOneofCase.FBParamList)
		{
			num ^= FBParamList.GetHashCode();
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
		if (Type != EnableFunctionType.Invalid)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Type);
		}
		if (IsEnable)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsEnable);
		}
		if (paramCase_ == ParamOneofCase.FBParamList)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)FBParamList);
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
		if (Type != EnableFunctionType.Invalid)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (IsEnable)
		{
			num += 2;
		}
		if (paramCase_ == ParamOneofCase.FBParamList)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FBParamList);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EnableFunctionInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Type != EnableFunctionType.Invalid)
		{
			Type = other.Type;
		}
		if (other.IsEnable)
		{
			IsEnable = other.IsEnable;
		}
		if (other.ParamCase == ParamOneofCase.FBParamList)
		{
			if (FBParamList == null)
			{
				FBParamList = new EnableFBParam();
			}
			FBParamList.MergeFrom(other.FBParamList);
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
				Type = (EnableFunctionType)input.ReadEnum();
				break;
			case 16u:
				IsEnable = input.ReadBool();
				break;
			case 26u:
			{
				EnableFBParam enableFBParam = new EnableFBParam();
				if (paramCase_ == ParamOneofCase.FBParamList)
				{
					enableFBParam.MergeFrom(FBParamList);
				}
				input.ReadMessage((IMessage)(object)enableFBParam);
				FBParamList = enableFBParam;
				break;
			}
			}
		}
	}
}
