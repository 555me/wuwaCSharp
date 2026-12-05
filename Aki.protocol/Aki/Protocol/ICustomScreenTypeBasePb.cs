using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ICustomScreenTypeBasePb : IMessage<ICustomScreenTypeBasePb>, IMessage, IEquatable<ICustomScreenTypeBasePb>, IDeepCloneable<ICustomScreenTypeBasePb>, IBufferMessage
{
	public enum ScreenPbOneofCase
	{
		None,
		ICustomScreenSpinePb,
		ICustomScreenBackgroundImagePb,
		ICustomScreenLoadingPb
	}

	private UnknownFieldSet _unknownFields;

	public const int ICustomScreenSpinePbFieldNumber = 1;

	public const int ICustomScreenBackgroundImagePbFieldNumber = 2;

	public const int ICustomScreenLoadingPbFieldNumber = 3;

	private object screenPb_;

	private ScreenPbOneofCase screenPbCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenSpinePb ICustomScreenSpinePb
	{
		get
		{
			if (screenPbCase_ != ScreenPbOneofCase.ICustomScreenSpinePb)
			{
				return null;
			}
			return (ICustomScreenSpinePb)screenPb_;
		}
		set
		{
			screenPb_ = value;
			screenPbCase_ = ((value != null) ? ScreenPbOneofCase.ICustomScreenSpinePb : ScreenPbOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenBackgroundImagePb ICustomScreenBackgroundImagePb
	{
		get
		{
			if (screenPbCase_ != ScreenPbOneofCase.ICustomScreenBackgroundImagePb)
			{
				return null;
			}
			return (ICustomScreenBackgroundImagePb)screenPb_;
		}
		set
		{
			screenPb_ = value;
			screenPbCase_ = ((value != null) ? ScreenPbOneofCase.ICustomScreenBackgroundImagePb : ScreenPbOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenLoadingPb ICustomScreenLoadingPb
	{
		get
		{
			if (screenPbCase_ != ScreenPbOneofCase.ICustomScreenLoadingPb)
			{
				return null;
			}
			return (ICustomScreenLoadingPb)screenPb_;
		}
		set
		{
			screenPb_ = value;
			screenPbCase_ = ((value != null) ? ScreenPbOneofCase.ICustomScreenLoadingPb : ScreenPbOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ScreenPbOneofCase ScreenPbCase => screenPbCase_;

	public static ICustomScreenTypeBasePb Create()
	{
		return new ICustomScreenTypeBasePb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenTypeBasePb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenTypeBasePb(ICustomScreenTypeBasePb other)
		: this()
	{
		switch (other.ScreenPbCase)
		{
		case ScreenPbOneofCase.ICustomScreenSpinePb:
			ICustomScreenSpinePb = other.ICustomScreenSpinePb.Clone();
			break;
		case ScreenPbOneofCase.ICustomScreenBackgroundImagePb:
			ICustomScreenBackgroundImagePb = other.ICustomScreenBackgroundImagePb.Clone();
			break;
		case ScreenPbOneofCase.ICustomScreenLoadingPb:
			ICustomScreenLoadingPb = other.ICustomScreenLoadingPb.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICustomScreenTypeBasePb Clone()
	{
		return new ICustomScreenTypeBasePb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearScreenPb()
	{
		screenPbCase_ = ScreenPbOneofCase.None;
		screenPb_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ICustomScreenTypeBasePb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ICustomScreenTypeBasePb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(ICustomScreenSpinePb, other.ICustomScreenSpinePb))
		{
			return false;
		}
		if (!object.Equals(ICustomScreenBackgroundImagePb, other.ICustomScreenBackgroundImagePb))
		{
			return false;
		}
		if (!object.Equals(ICustomScreenLoadingPb, other.ICustomScreenLoadingPb))
		{
			return false;
		}
		if (ScreenPbCase != other.ScreenPbCase)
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
		if (screenPbCase_ == ScreenPbOneofCase.ICustomScreenSpinePb)
		{
			num ^= ICustomScreenSpinePb.GetHashCode();
		}
		if (screenPbCase_ == ScreenPbOneofCase.ICustomScreenBackgroundImagePb)
		{
			num ^= ICustomScreenBackgroundImagePb.GetHashCode();
		}
		if (screenPbCase_ == ScreenPbOneofCase.ICustomScreenLoadingPb)
		{
			num ^= ICustomScreenLoadingPb.GetHashCode();
		}
		num ^= (int)screenPbCase_;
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
		if (screenPbCase_ == ScreenPbOneofCase.ICustomScreenSpinePb)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)ICustomScreenSpinePb);
		}
		if (screenPbCase_ == ScreenPbOneofCase.ICustomScreenBackgroundImagePb)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)ICustomScreenBackgroundImagePb);
		}
		if (screenPbCase_ == ScreenPbOneofCase.ICustomScreenLoadingPb)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)ICustomScreenLoadingPb);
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
		if (screenPbCase_ == ScreenPbOneofCase.ICustomScreenSpinePb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ICustomScreenSpinePb);
		}
		if (screenPbCase_ == ScreenPbOneofCase.ICustomScreenBackgroundImagePb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ICustomScreenBackgroundImagePb);
		}
		if (screenPbCase_ == ScreenPbOneofCase.ICustomScreenLoadingPb)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ICustomScreenLoadingPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ICustomScreenTypeBasePb other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.ScreenPbCase)
		{
		case ScreenPbOneofCase.ICustomScreenSpinePb:
			if (ICustomScreenSpinePb == null)
			{
				ICustomScreenSpinePb = new ICustomScreenSpinePb();
			}
			ICustomScreenSpinePb.MergeFrom(other.ICustomScreenSpinePb);
			break;
		case ScreenPbOneofCase.ICustomScreenBackgroundImagePb:
			if (ICustomScreenBackgroundImagePb == null)
			{
				ICustomScreenBackgroundImagePb = new ICustomScreenBackgroundImagePb();
			}
			ICustomScreenBackgroundImagePb.MergeFrom(other.ICustomScreenBackgroundImagePb);
			break;
		case ScreenPbOneofCase.ICustomScreenLoadingPb:
			if (ICustomScreenLoadingPb == null)
			{
				ICustomScreenLoadingPb = new ICustomScreenLoadingPb();
			}
			ICustomScreenLoadingPb.MergeFrom(other.ICustomScreenLoadingPb);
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
			case 10u:
			{
				ICustomScreenSpinePb customScreenSpinePb = new ICustomScreenSpinePb();
				if (screenPbCase_ == ScreenPbOneofCase.ICustomScreenSpinePb)
				{
					customScreenSpinePb.MergeFrom(ICustomScreenSpinePb);
				}
				input.ReadMessage((IMessage)(object)customScreenSpinePb);
				ICustomScreenSpinePb = customScreenSpinePb;
				break;
			}
			case 18u:
			{
				ICustomScreenBackgroundImagePb customScreenBackgroundImagePb = new ICustomScreenBackgroundImagePb();
				if (screenPbCase_ == ScreenPbOneofCase.ICustomScreenBackgroundImagePb)
				{
					customScreenBackgroundImagePb.MergeFrom(ICustomScreenBackgroundImagePb);
				}
				input.ReadMessage((IMessage)(object)customScreenBackgroundImagePb);
				ICustomScreenBackgroundImagePb = customScreenBackgroundImagePb;
				break;
			}
			case 26u:
			{
				ICustomScreenLoadingPb customScreenLoadingPb = new ICustomScreenLoadingPb();
				if (screenPbCase_ == ScreenPbOneofCase.ICustomScreenLoadingPb)
				{
					customScreenLoadingPb.MergeFrom(ICustomScreenLoadingPb);
				}
				input.ReadMessage((IMessage)(object)customScreenLoadingPb);
				ICustomScreenLoadingPb = customScreenLoadingPb;
				break;
			}
			}
		}
	}
}
