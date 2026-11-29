using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TransitionMp4Pb : IMessage<TransitionMp4Pb>, IMessage, IEquatable<TransitionMp4Pb>, IDeepCloneable<TransitionMp4Pb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int ResourePathFieldNumber = 1;

	private string resourePath_ = "";

	public const int ReplayWhenReLoginFieldNumber = 2;

	private bool replayWhenReLogin_;

	public const int IsFadeInScreenAfterTeleportFieldNumber = 3;

	private bool isFadeInScreenAfterTeleport_;

	public const int Mp4BackgroundColorFieldNumber = 4;

	private Mp4BackgroundColorPb mp4BackgroundColor_;

	public const int AfterTeleportScreenColorFieldNumber = 5;

	private static readonly AfterTeleportScreenColor AfterTeleportScreenColorDefaultValue;

	private AfterTeleportScreenColor afterTeleportScreenColor_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ResourePath
	{
		get
		{
			return resourePath_;
		}
		set
		{
			resourePath_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ReplayWhenReLogin
	{
		get
		{
			return replayWhenReLogin_;
		}
		set
		{
			replayWhenReLogin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFadeInScreenAfterTeleport
	{
		get
		{
			return isFadeInScreenAfterTeleport_;
		}
		set
		{
			isFadeInScreenAfterTeleport_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Mp4BackgroundColorPb Mp4BackgroundColor
	{
		get
		{
			return mp4BackgroundColor_;
		}
		set
		{
			mp4BackgroundColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AfterTeleportScreenColor AfterTeleportScreenColor
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return afterTeleportScreenColor_;
			}
			return AfterTeleportScreenColorDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			afterTeleportScreenColor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasAfterTeleportScreenColor => (_hasBits0 & 1) != 0;

	public static TransitionMp4Pb Create()
	{
		return new TransitionMp4Pb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionMp4Pb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionMp4Pb(TransitionMp4Pb other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		resourePath_ = other.resourePath_;
		replayWhenReLogin_ = other.replayWhenReLogin_;
		isFadeInScreenAfterTeleport_ = other.isFadeInScreenAfterTeleport_;
		mp4BackgroundColor_ = ((other.mp4BackgroundColor_ != null) ? other.mp4BackgroundColor_.Clone() : null);
		afterTeleportScreenColor_ = other.afterTeleportScreenColor_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TransitionMp4Pb Clone()
	{
		return new TransitionMp4Pb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearAfterTeleportScreenColor()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TransitionMp4Pb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TransitionMp4Pb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ResourePath != other.ResourePath)
		{
			return false;
		}
		if (ReplayWhenReLogin != other.ReplayWhenReLogin)
		{
			return false;
		}
		if (IsFadeInScreenAfterTeleport != other.IsFadeInScreenAfterTeleport)
		{
			return false;
		}
		if (!object.Equals(Mp4BackgroundColor, other.Mp4BackgroundColor))
		{
			return false;
		}
		if (AfterTeleportScreenColor != other.AfterTeleportScreenColor)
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
		if (ResourePath.Length != 0)
		{
			num ^= ResourePath.GetHashCode();
		}
		if (ReplayWhenReLogin)
		{
			num ^= ReplayWhenReLogin.GetHashCode();
		}
		if (IsFadeInScreenAfterTeleport)
		{
			num ^= IsFadeInScreenAfterTeleport.GetHashCode();
		}
		if (mp4BackgroundColor_ != null)
		{
			num ^= Mp4BackgroundColor.GetHashCode();
		}
		if (HasAfterTeleportScreenColor)
		{
			num ^= AfterTeleportScreenColor.GetHashCode();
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
		if (ResourePath.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(ResourePath);
		}
		if (ReplayWhenReLogin)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(ReplayWhenReLogin);
		}
		if (IsFadeInScreenAfterTeleport)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsFadeInScreenAfterTeleport);
		}
		if (mp4BackgroundColor_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)Mp4BackgroundColor);
		}
		if (HasAfterTeleportScreenColor)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)AfterTeleportScreenColor);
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
		if (ResourePath.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ResourePath);
		}
		if (ReplayWhenReLogin)
		{
			num += 2;
		}
		if (IsFadeInScreenAfterTeleport)
		{
			num += 2;
		}
		if (mp4BackgroundColor_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Mp4BackgroundColor);
		}
		if (HasAfterTeleportScreenColor)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)AfterTeleportScreenColor);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TransitionMp4Pb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ResourePath.Length != 0)
		{
			ResourePath = other.ResourePath;
		}
		if (other.ReplayWhenReLogin)
		{
			ReplayWhenReLogin = other.ReplayWhenReLogin;
		}
		if (other.IsFadeInScreenAfterTeleport)
		{
			IsFadeInScreenAfterTeleport = other.IsFadeInScreenAfterTeleport;
		}
		if (other.mp4BackgroundColor_ != null)
		{
			if (mp4BackgroundColor_ == null)
			{
				Mp4BackgroundColor = new Mp4BackgroundColorPb();
			}
			Mp4BackgroundColor.MergeFrom(other.Mp4BackgroundColor);
		}
		if (other.HasAfterTeleportScreenColor)
		{
			AfterTeleportScreenColor = other.AfterTeleportScreenColor;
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
				ResourePath = input.ReadString();
				break;
			case 16u:
				ReplayWhenReLogin = input.ReadBool();
				break;
			case 24u:
				IsFadeInScreenAfterTeleport = input.ReadBool();
				break;
			case 34u:
				if (mp4BackgroundColor_ == null)
				{
					Mp4BackgroundColor = new Mp4BackgroundColorPb();
				}
				input.ReadMessage((IMessage)(object)Mp4BackgroundColor);
				break;
			case 40u:
				AfterTeleportScreenColor = (AfterTeleportScreenColor)input.ReadEnum();
				break;
			}
		}
	}
}
