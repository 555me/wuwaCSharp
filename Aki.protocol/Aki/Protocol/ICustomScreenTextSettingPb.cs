using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ICustomScreenTextSettingPb : IMessage<ICustomScreenTextSettingPb>, IMessage, IEquatable<ICustomScreenTextSettingPb>, IDeepCloneable<ICustomScreenTextSettingPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int IsShowTextInfoFieldNumber = 1;

	private static readonly bool IsShowTextInfoDefaultValue = false;

	private bool isShowTextInfo_;

	public const int TidTextContentFieldNumber = 2;

	private static readonly string TidTextContentDefaultValue = "";

	private string tidTextContent_;

	public const int EdTidTextContentFieldNumber = 3;

	private static readonly string EdTidTextContentDefaultValue = "";

	private string edTidTextContent_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsShowTextInfo
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return isShowTextInfo_;
			}
			return IsShowTextInfoDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			isShowTextInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsShowTextInfo => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TidTextContent
	{
		get
		{
			return tidTextContent_ ?? TidTextContentDefaultValue;
		}
		set
		{
			tidTextContent_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTidTextContent => tidTextContent_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string EdTidTextContent
	{
		get
		{
			return edTidTextContent_ ?? EdTidTextContentDefaultValue;
		}
		set
		{
			edTidTextContent_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEdTidTextContent => edTidTextContent_ != null;

	public static ICustomScreenTextSettingPb Create()
	{
		return new ICustomScreenTextSettingPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenTextSettingPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenTextSettingPb(ICustomScreenTextSettingPb other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		isShowTextInfo_ = other.isShowTextInfo_;
		tidTextContent_ = other.tidTextContent_;
		edTidTextContent_ = other.edTidTextContent_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenTextSettingPb Clone()
	{
		return new ICustomScreenTextSettingPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsShowTextInfo()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTidTextContent()
	{
		tidTextContent_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEdTidTextContent()
	{
		edTidTextContent_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ICustomScreenTextSettingPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ICustomScreenTextSettingPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsShowTextInfo != other.IsShowTextInfo)
		{
			return false;
		}
		if (TidTextContent != other.TidTextContent)
		{
			return false;
		}
		if (EdTidTextContent != other.EdTidTextContent)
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
		if (HasIsShowTextInfo)
		{
			num ^= IsShowTextInfo.GetHashCode();
		}
		if (HasTidTextContent)
		{
			num ^= TidTextContent.GetHashCode();
		}
		if (HasEdTidTextContent)
		{
			num ^= EdTidTextContent.GetHashCode();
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
		if (HasIsShowTextInfo)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsShowTextInfo);
		}
		if (HasTidTextContent)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(TidTextContent);
		}
		if (HasEdTidTextContent)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(EdTidTextContent);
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
		if (HasIsShowTextInfo)
		{
			num += 2;
		}
		if (HasTidTextContent)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TidTextContent);
		}
		if (HasEdTidTextContent)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EdTidTextContent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ICustomScreenTextSettingPb other)
	{
		if (other != null)
		{
			if (other.HasIsShowTextInfo)
			{
				IsShowTextInfo = other.IsShowTextInfo;
			}
			if (other.HasTidTextContent)
			{
				TidTextContent = other.TidTextContent;
			}
			if (other.HasEdTidTextContent)
			{
				EdTidTextContent = other.EdTidTextContent;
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
			case 8u:
				IsShowTextInfo = input.ReadBool();
				break;
			case 18u:
				TidTextContent = input.ReadString();
				break;
			case 26u:
				EdTidTextContent = input.ReadString();
				break;
			}
		}
	}
}
