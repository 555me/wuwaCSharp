using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrackMoonConditionNotify)]
public sealed class TrackMoonConditionNotify : IMessage<TrackMoonConditionNotify>, IMessage, IEquatable<TrackMoonConditionNotify>, IDeepCloneable<TrackMoonConditionNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TrackMoonConditionTypeFieldNumber = 14;

	private TrackMoonConditionType trackMoonConditionType_;

	public const int TrackMoonUpdateInfoFieldNumber = 11;

	private TrackMoonUpdateInfo trackMoonUpdateInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonConditionType TrackMoonConditionType
	{
		get
		{
			return trackMoonConditionType_;
		}
		set
		{
			trackMoonConditionType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonUpdateInfo TrackMoonUpdateInfo
	{
		get
		{
			return trackMoonUpdateInfo_;
		}
		set
		{
			trackMoonUpdateInfo_ = value;
		}
	}

	public static TrackMoonConditionNotify Create()
	{
		return new TrackMoonConditionNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonConditionNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonConditionNotify(TrackMoonConditionNotify other)
		: this()
	{
		trackMoonConditionType_ = other.trackMoonConditionType_;
		trackMoonUpdateInfo_ = ((other.trackMoonUpdateInfo_ != null) ? other.trackMoonUpdateInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonConditionNotify Clone()
	{
		return new TrackMoonConditionNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackMoonConditionNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackMoonConditionNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TrackMoonConditionType != other.TrackMoonConditionType)
		{
			return false;
		}
		if (!object.Equals(TrackMoonUpdateInfo, other.TrackMoonUpdateInfo))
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
		if (TrackMoonConditionType != TrackMoonConditionType.TrackMoonEntrust)
		{
			num ^= TrackMoonConditionType.GetHashCode();
		}
		if (trackMoonUpdateInfo_ != null)
		{
			num ^= TrackMoonUpdateInfo.GetHashCode();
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
		if (trackMoonUpdateInfo_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)TrackMoonUpdateInfo);
		}
		if (TrackMoonConditionType != TrackMoonConditionType.TrackMoonEntrust)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)TrackMoonConditionType);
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
		if (TrackMoonConditionType != TrackMoonConditionType.TrackMoonEntrust)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TrackMoonConditionType);
		}
		if (trackMoonUpdateInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TrackMoonUpdateInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackMoonConditionNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TrackMoonConditionType != TrackMoonConditionType.TrackMoonEntrust)
		{
			TrackMoonConditionType = other.TrackMoonConditionType;
		}
		if (other.trackMoonUpdateInfo_ != null)
		{
			if (trackMoonUpdateInfo_ == null)
			{
				TrackMoonUpdateInfo = new TrackMoonUpdateInfo();
			}
			TrackMoonUpdateInfo.MergeFrom(other.TrackMoonUpdateInfo);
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
			case 90u:
				if (trackMoonUpdateInfo_ == null)
				{
					TrackMoonUpdateInfo = new TrackMoonUpdateInfo();
				}
				input.ReadMessage((IMessage)(object)TrackMoonUpdateInfo);
				break;
			case 112u:
				TrackMoonConditionType = (TrackMoonConditionType)input.ReadEnum();
				break;
			}
		}
	}
}
