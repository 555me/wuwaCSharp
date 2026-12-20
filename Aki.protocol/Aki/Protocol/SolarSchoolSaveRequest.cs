using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SolarSchoolSaveRequest)]
public sealed class SolarSchoolSaveRequest : IMessage<SolarSchoolSaveRequest>, IMessage, IEquatable<SolarSchoolSaveRequest>, IDeepCloneable<SolarSchoolSaveRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 15;

	private int activityId_;

	public const int SavePbFieldNumber = 2;

	private SolarSchoolSavePb savePb_;

	public const int ReasonFieldNumber = 14;

	private SolarSchoolSaveReason reason_;

	public const int LoadSourceSlotIdFieldNumber = 9;

	private int loadSourceSlotId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSavePb SavePb
	{
		get
		{
			return savePb_;
		}
		set
		{
			savePb_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSaveReason Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LoadSourceSlotId
	{
		get
		{
			return loadSourceSlotId_;
		}
		set
		{
			loadSourceSlotId_ = value;
		}
	}

	public static SolarSchoolSaveRequest Create()
	{
		return new SolarSchoolSaveRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSaveRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSaveRequest(SolarSchoolSaveRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		savePb_ = ((other.savePb_ != null) ? other.savePb_.Clone() : null);
		reason_ = other.reason_;
		loadSourceSlotId_ = other.loadSourceSlotId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SolarSchoolSaveRequest Clone()
	{
		return new SolarSchoolSaveRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SolarSchoolSaveRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SolarSchoolSaveRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!object.Equals(SavePb, other.SavePb))
		{
			return false;
		}
		if (Reason != other.Reason)
		{
			return false;
		}
		if (LoadSourceSlotId != other.LoadSourceSlotId)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (savePb_ != null)
		{
			num ^= SavePb.GetHashCode();
		}
		if (Reason != SolarSchoolSaveReason.SolarSchoolReasonManual)
		{
			num ^= Reason.GetHashCode();
		}
		if (LoadSourceSlotId != 0)
		{
			num ^= LoadSourceSlotId.GetHashCode();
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
		if (savePb_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)SavePb);
		}
		if (LoadSourceSlotId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(LoadSourceSlotId);
		}
		if (Reason != SolarSchoolSaveReason.SolarSchoolReasonManual)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)Reason);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ActivityId);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (savePb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SavePb);
		}
		if (Reason != SolarSchoolSaveReason.SolarSchoolReasonManual)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reason);
		}
		if (LoadSourceSlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LoadSourceSlotId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SolarSchoolSaveRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		if (other.savePb_ != null)
		{
			if (savePb_ == null)
			{
				SavePb = new SolarSchoolSavePb();
			}
			SavePb.MergeFrom(other.SavePb);
		}
		if (other.Reason != SolarSchoolSaveReason.SolarSchoolReasonManual)
		{
			Reason = other.Reason;
		}
		if (other.LoadSourceSlotId != 0)
		{
			LoadSourceSlotId = other.LoadSourceSlotId;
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
				if (savePb_ == null)
				{
					SavePb = new SolarSchoolSavePb();
				}
				input.ReadMessage((IMessage)(object)SavePb);
				break;
			case 72u:
				LoadSourceSlotId = input.ReadInt32();
				break;
			case 112u:
				Reason = (SolarSchoolSaveReason)input.ReadEnum();
				break;
			case 120u:
				ActivityId = input.ReadInt32();
				break;
			}
		}
	}
}
