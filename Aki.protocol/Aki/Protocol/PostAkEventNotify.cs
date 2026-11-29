using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PostAkEventNotify)]
public sealed class PostAkEventNotify : IMessage<PostAkEventNotify>, IMessage, IEquatable<PostAkEventNotify>, IDeepCloneable<PostAkEventNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TreeOwnerIdFieldNumber = 11;

	private int treeOwnerId_;

	public const int TreeIncIdFieldNumber = 12;

	private long treeIncId_;

	public const int AkEventFieldNumber = 8;

	private string akEvent_ = "";

	public const int PersistWhenExitDungeonFieldNumber = 2;

	private static readonly bool PersistWhenExitDungeonDefaultValue = false;

	private bool persistWhenExitDungeon_;

	public const int MusicEventTypeFieldNumber = 5;

	private static readonly string MusicEventTypeDefaultValue = "";

	private string musicEventType_;

	public const int IsBanVehicleRadioFieldNumber = 13;

	private static readonly bool IsBanVehicleRadioDefaultValue = false;

	private bool isBanVehicleRadio_;

	public const int FadeOutTimeWhenFlowEndFieldNumber = 15;

	private static readonly float FadeOutTimeWhenFlowEndDefaultValue = 0f;

	private float fadeOutTimeWhenFlowEnd_;

	public const int DelayTimeFieldNumber = 10;

	private static readonly float DelayTimeDefaultValue = 0f;

	private float delayTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TreeOwnerId
	{
		get
		{
			return treeOwnerId_;
		}
		set
		{
			treeOwnerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TreeIncId
	{
		get
		{
			return treeIncId_;
		}
		set
		{
			treeIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string AkEvent
	{
		get
		{
			return akEvent_;
		}
		set
		{
			akEvent_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PersistWhenExitDungeon
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return persistWhenExitDungeon_;
			}
			return PersistWhenExitDungeonDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			persistWhenExitDungeon_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasPersistWhenExitDungeon => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MusicEventType
	{
		get
		{
			return musicEventType_ ?? MusicEventTypeDefaultValue;
		}
		set
		{
			musicEventType_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasMusicEventType => musicEventType_ != null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsBanVehicleRadio
	{
		get
		{
			if ((_hasBits0 & 4) != 0)
			{
				return isBanVehicleRadio_;
			}
			return IsBanVehicleRadioDefaultValue;
		}
		set
		{
			_hasBits0 |= 4;
			isBanVehicleRadio_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsBanVehicleRadio => (_hasBits0 & 4) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float FadeOutTimeWhenFlowEnd
	{
		get
		{
			if ((_hasBits0 & 8) != 0)
			{
				return fadeOutTimeWhenFlowEnd_;
			}
			return FadeOutTimeWhenFlowEndDefaultValue;
		}
		set
		{
			_hasBits0 |= 8;
			fadeOutTimeWhenFlowEnd_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasFadeOutTimeWhenFlowEnd => (_hasBits0 & 8) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float DelayTime
	{
		get
		{
			if ((_hasBits0 & 2) != 0)
			{
				return delayTime_;
			}
			return DelayTimeDefaultValue;
		}
		set
		{
			_hasBits0 |= 2;
			delayTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDelayTime => (_hasBits0 & 2) != 0;

	public static PostAkEventNotify Create()
	{
		return new PostAkEventNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PostAkEventNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PostAkEventNotify(PostAkEventNotify other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		treeOwnerId_ = other.treeOwnerId_;
		treeIncId_ = other.treeIncId_;
		akEvent_ = other.akEvent_;
		persistWhenExitDungeon_ = other.persistWhenExitDungeon_;
		musicEventType_ = other.musicEventType_;
		isBanVehicleRadio_ = other.isBanVehicleRadio_;
		fadeOutTimeWhenFlowEnd_ = other.fadeOutTimeWhenFlowEnd_;
		delayTime_ = other.delayTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PostAkEventNotify Clone()
	{
		return new PostAkEventNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPersistWhenExitDungeon()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearMusicEventType()
	{
		musicEventType_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsBanVehicleRadio()
	{
		_hasBits0 &= -5;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearFadeOutTimeWhenFlowEnd()
	{
		_hasBits0 &= -9;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDelayTime()
	{
		_hasBits0 &= -3;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PostAkEventNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PostAkEventNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TreeOwnerId != other.TreeOwnerId)
		{
			return false;
		}
		if (TreeIncId != other.TreeIncId)
		{
			return false;
		}
		if (AkEvent != other.AkEvent)
		{
			return false;
		}
		if (PersistWhenExitDungeon != other.PersistWhenExitDungeon)
		{
			return false;
		}
		if (MusicEventType != other.MusicEventType)
		{
			return false;
		}
		if (IsBanVehicleRadio != other.IsBanVehicleRadio)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(FadeOutTimeWhenFlowEnd, other.FadeOutTimeWhenFlowEnd))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DelayTime, other.DelayTime))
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
		if (TreeOwnerId != 0)
		{
			num ^= TreeOwnerId.GetHashCode();
		}
		if (TreeIncId != 0L)
		{
			num ^= TreeIncId.GetHashCode();
		}
		if (AkEvent.Length != 0)
		{
			num ^= AkEvent.GetHashCode();
		}
		if (HasPersistWhenExitDungeon)
		{
			num ^= PersistWhenExitDungeon.GetHashCode();
		}
		if (HasMusicEventType)
		{
			num ^= MusicEventType.GetHashCode();
		}
		if (HasIsBanVehicleRadio)
		{
			num ^= IsBanVehicleRadio.GetHashCode();
		}
		if (HasFadeOutTimeWhenFlowEnd)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(FadeOutTimeWhenFlowEnd);
		}
		if (HasDelayTime)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DelayTime);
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
		if (HasPersistWhenExitDungeon)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(PersistWhenExitDungeon);
		}
		if (HasMusicEventType)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(MusicEventType);
		}
		if (AkEvent.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(AkEvent);
		}
		if (HasDelayTime)
		{
			output.WriteRawTag((byte)85);
			output.WriteFloat(DelayTime);
		}
		if (TreeOwnerId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(TreeOwnerId);
		}
		if (TreeIncId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(TreeIncId);
		}
		if (HasIsBanVehicleRadio)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(IsBanVehicleRadio);
		}
		if (HasFadeOutTimeWhenFlowEnd)
		{
			output.WriteRawTag((byte)125);
			output.WriteFloat(FadeOutTimeWhenFlowEnd);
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
		if (TreeOwnerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TreeOwnerId);
		}
		if (TreeIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TreeIncId);
		}
		if (AkEvent.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AkEvent);
		}
		if (HasPersistWhenExitDungeon)
		{
			num += 2;
		}
		if (HasMusicEventType)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MusicEventType);
		}
		if (HasIsBanVehicleRadio)
		{
			num += 2;
		}
		if (HasFadeOutTimeWhenFlowEnd)
		{
			num += 5;
		}
		if (HasDelayTime)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PostAkEventNotify other)
	{
		if (other != null)
		{
			if (other.TreeOwnerId != 0)
			{
				TreeOwnerId = other.TreeOwnerId;
			}
			if (other.TreeIncId != 0L)
			{
				TreeIncId = other.TreeIncId;
			}
			if (other.AkEvent.Length != 0)
			{
				AkEvent = other.AkEvent;
			}
			if (other.HasPersistWhenExitDungeon)
			{
				PersistWhenExitDungeon = other.PersistWhenExitDungeon;
			}
			if (other.HasMusicEventType)
			{
				MusicEventType = other.MusicEventType;
			}
			if (other.HasIsBanVehicleRadio)
			{
				IsBanVehicleRadio = other.IsBanVehicleRadio;
			}
			if (other.HasFadeOutTimeWhenFlowEnd)
			{
				FadeOutTimeWhenFlowEnd = other.FadeOutTimeWhenFlowEnd;
			}
			if (other.HasDelayTime)
			{
				DelayTime = other.DelayTime;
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
			case 16u:
				PersistWhenExitDungeon = input.ReadBool();
				break;
			case 42u:
				MusicEventType = input.ReadString();
				break;
			case 66u:
				AkEvent = input.ReadString();
				break;
			case 85u:
				DelayTime = input.ReadFloat();
				break;
			case 88u:
				TreeOwnerId = input.ReadInt32();
				break;
			case 96u:
				TreeIncId = input.ReadInt64();
				break;
			case 104u:
				IsBanVehicleRadio = input.ReadBool();
				break;
			case 125u:
				FadeOutTimeWhenFlowEnd = input.ReadFloat();
				break;
			}
		}
	}
}
