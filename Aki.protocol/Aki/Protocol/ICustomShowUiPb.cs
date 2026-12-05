using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ICustomShowUiPb : IMessage<ICustomShowUiPb>, IMessage, IEquatable<ICustomShowUiPb>, IDeepCloneable<ICustomShowUiPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ICustomScreenTextSettingPbFieldNumber = 1;

	private ICustomScreenTextSettingPb iCustomScreenTextSettingPb_;

	public const int IsHideCircleFieldNumber = 2;

	private static readonly bool IsHideCircleDefaultValue;

	private bool isHideCircle_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenTextSettingPb ICustomScreenTextSettingPb
	{
		get
		{
			return iCustomScreenTextSettingPb_;
		}
		set
		{
			iCustomScreenTextSettingPb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsHideCircle
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return isHideCircle_;
			}
			return IsHideCircleDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			isHideCircle_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsHideCircle => (_hasBits0 & 1) != 0;

	public static ICustomShowUiPb Create()
	{
		return new ICustomShowUiPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomShowUiPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomShowUiPb(ICustomShowUiPb other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		iCustomScreenTextSettingPb_ = ((other.iCustomScreenTextSettingPb_ != null) ? other.iCustomScreenTextSettingPb_.Clone() : null);
		isHideCircle_ = other.isHideCircle_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomShowUiPb Clone()
	{
		return new ICustomShowUiPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsHideCircle()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ICustomShowUiPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ICustomShowUiPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ICustomScreenTextSettingPb, other.ICustomScreenTextSettingPb))
		{
			return false;
		}
		if (IsHideCircle != other.IsHideCircle)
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
		if (iCustomScreenTextSettingPb_ != null)
		{
			num ^= ICustomScreenTextSettingPb.GetHashCode();
		}
		if (HasIsHideCircle)
		{
			num ^= IsHideCircle.GetHashCode();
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
		if (iCustomScreenTextSettingPb_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)ICustomScreenTextSettingPb);
		}
		if (HasIsHideCircle)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsHideCircle);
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
		if (iCustomScreenTextSettingPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ICustomScreenTextSettingPb);
		}
		if (HasIsHideCircle)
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
	public void MergeFrom(ICustomShowUiPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.iCustomScreenTextSettingPb_ != null)
		{
			if (iCustomScreenTextSettingPb_ == null)
			{
				ICustomScreenTextSettingPb = new ICustomScreenTextSettingPb();
			}
			ICustomScreenTextSettingPb.MergeFrom(other.ICustomScreenTextSettingPb);
		}
		if (other.HasIsHideCircle)
		{
			IsHideCircle = other.IsHideCircle;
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
			case 10u:
				if (iCustomScreenTextSettingPb_ == null)
				{
					ICustomScreenTextSettingPb = new ICustomScreenTextSettingPb();
				}
				input.ReadMessage((IMessage)(object)ICustomScreenTextSettingPb);
				break;
			case 16u:
				IsHideCircle = input.ReadBool();
				break;
			}
		}
	}
}
