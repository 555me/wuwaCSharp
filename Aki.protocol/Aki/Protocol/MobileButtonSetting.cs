using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MobileButtonSetting : IMessage<MobileButtonSetting>, IMessage, IEquatable<MobileButtonSetting>, IDeepCloneable<MobileButtonSetting>, IBufferMessage
{
	private static readonly MessageParser<MobileButtonSetting> _parser = new MessageParser<MobileButtonSetting>((Func<MobileButtonSetting>)(() => new MobileButtonSetting()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int SizeFieldNumber = 2;

	private float size_;

	public const int TransparencyFieldNumber = 3;

	private float transparency_;

	public const int ScreenXFieldNumber = 4;

	private float screenX_;

	public const int ScreenYFieldNumber = 5;

	private float screenY_;

	public const int ButtonLevelFieldNumber = 6;

	private int buttonLevel_;

	public const int PanelLevelFieldNumber = 7;

	private int panelLevel_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MobileButtonSetting> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Size
	{
		get
		{
			return size_;
		}
		set
		{
			size_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Transparency
	{
		get
		{
			return transparency_;
		}
		set
		{
			transparency_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ScreenX
	{
		get
		{
			return screenX_;
		}
		set
		{
			screenX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ScreenY
	{
		get
		{
			return screenY_;
		}
		set
		{
			screenY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ButtonLevel
	{
		get
		{
			return buttonLevel_;
		}
		set
		{
			buttonLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PanelLevel
	{
		get
		{
			return panelLevel_;
		}
		set
		{
			panelLevel_ = value;
		}
	}

	public static MobileButtonSetting Create()
	{
		return new MobileButtonSetting();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MobileButtonSetting()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MobileButtonSetting(MobileButtonSetting other)
		: this()
	{
		id_ = other.id_;
		size_ = other.size_;
		transparency_ = other.transparency_;
		screenX_ = other.screenX_;
		screenY_ = other.screenY_;
		buttonLevel_ = other.buttonLevel_;
		panelLevel_ = other.panelLevel_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MobileButtonSetting Clone()
	{
		return new MobileButtonSetting(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MobileButtonSetting);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MobileButtonSetting other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Size, other.Size))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Transparency, other.Transparency))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ScreenX, other.ScreenX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ScreenY, other.ScreenY))
		{
			return false;
		}
		if (ButtonLevel != other.ButtonLevel)
		{
			return false;
		}
		if (PanelLevel != other.PanelLevel)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Size != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Size);
		}
		if (Transparency != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Transparency);
		}
		if (ScreenX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ScreenX);
		}
		if (ScreenY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ScreenY);
		}
		if (ButtonLevel != 0)
		{
			num ^= ButtonLevel.GetHashCode();
		}
		if (PanelLevel != 0)
		{
			num ^= PanelLevel.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (Size != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(Size);
		}
		if (Transparency != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(Transparency);
		}
		if (ScreenX != 0f)
		{
			output.WriteRawTag((byte)37);
			output.WriteFloat(ScreenX);
		}
		if (ScreenY != 0f)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(ScreenY);
		}
		if (ButtonLevel != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ButtonLevel);
		}
		if (PanelLevel != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(PanelLevel);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Size != 0f)
		{
			num += 5;
		}
		if (Transparency != 0f)
		{
			num += 5;
		}
		if (ScreenX != 0f)
		{
			num += 5;
		}
		if (ScreenY != 0f)
		{
			num += 5;
		}
		if (ButtonLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ButtonLevel);
		}
		if (PanelLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PanelLevel);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MobileButtonSetting other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.Size != 0f)
			{
				Size = other.Size;
			}
			if (other.Transparency != 0f)
			{
				Transparency = other.Transparency;
			}
			if (other.ScreenX != 0f)
			{
				ScreenX = other.ScreenX;
			}
			if (other.ScreenY != 0f)
			{
				ScreenY = other.ScreenY;
			}
			if (other.ButtonLevel != 0)
			{
				ButtonLevel = other.ButtonLevel;
			}
			if (other.PanelLevel != 0)
			{
				PanelLevel = other.PanelLevel;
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
				Id = input.ReadInt32();
				break;
			case 21u:
				Size = input.ReadFloat();
				break;
			case 29u:
				Transparency = input.ReadFloat();
				break;
			case 37u:
				ScreenX = input.ReadFloat();
				break;
			case 45u:
				ScreenY = input.ReadFloat();
				break;
			case 48u:
				ButtonLevel = input.ReadInt32();
				break;
			case 56u:
				PanelLevel = input.ReadInt32();
				break;
			}
		}
	}
}
