using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FurnitureDiySaveRequest)]
public sealed class FurnitureDiySaveRequest : IMessage<FurnitureDiySaveRequest>, IMessage, IEquatable<FurnitureDiySaveRequest>, IDeepCloneable<FurnitureDiySaveRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 6;

	private int activityId_;

	public const int AreaIdFieldNumber = 12;

	private int areaId_;

	public const int FurnitureDiySlotInfosFieldNumber = 11;

	private static readonly FieldCodec<FurnitureDiySlotInfo> _repeated_furnitureDiySlotInfos_codec = FieldCodec.ForMessage<FurnitureDiySlotInfo>(90u, FurnitureDiySlotInfo.Parser);

	private readonly RepeatedField<FurnitureDiySlotInfo> furnitureDiySlotInfos_ = new RepeatedField<FurnitureDiySlotInfo>();

	public const int IsOneClickPresetFieldNumber = 5;

	private bool isOneClickPreset_;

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
	public int AreaId
	{
		get
		{
			return areaId_;
		}
		set
		{
			areaId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FurnitureDiySlotInfo> FurnitureDiySlotInfos => furnitureDiySlotInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsOneClickPreset
	{
		get
		{
			return isOneClickPreset_;
		}
		set
		{
			isOneClickPreset_ = value;
		}
	}

	public static FurnitureDiySaveRequest Create()
	{
		return new FurnitureDiySaveRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FurnitureDiySaveRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FurnitureDiySaveRequest(FurnitureDiySaveRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		areaId_ = other.areaId_;
		furnitureDiySlotInfos_ = other.furnitureDiySlotInfos_.Clone();
		isOneClickPreset_ = other.isOneClickPreset_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FurnitureDiySaveRequest Clone()
	{
		return new FurnitureDiySaveRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FurnitureDiySaveRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FurnitureDiySaveRequest other)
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
		if (AreaId != other.AreaId)
		{
			return false;
		}
		if (!furnitureDiySlotInfos_.Equals(other.furnitureDiySlotInfos_))
		{
			return false;
		}
		if (IsOneClickPreset != other.IsOneClickPreset)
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
		if (AreaId != 0)
		{
			num ^= AreaId.GetHashCode();
		}
		num ^= ((object)furnitureDiySlotInfos_).GetHashCode();
		if (IsOneClickPreset)
		{
			num ^= IsOneClickPreset.GetHashCode();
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
		if (IsOneClickPreset)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsOneClickPreset);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ActivityId);
		}
		furnitureDiySlotInfos_.WriteTo(ref output, _repeated_furnitureDiySlotInfos_codec);
		if (AreaId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(AreaId);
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
		if (AreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaId);
		}
		num += furnitureDiySlotInfos_.CalculateSize(_repeated_furnitureDiySlotInfos_codec);
		if (IsOneClickPreset)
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
	public void MergeFrom(FurnitureDiySaveRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.AreaId != 0)
			{
				AreaId = other.AreaId;
			}
			furnitureDiySlotInfos_.Add((IEnumerable<FurnitureDiySlotInfo>)other.furnitureDiySlotInfos_);
			if (other.IsOneClickPreset)
			{
				IsOneClickPreset = other.IsOneClickPreset;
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
			case 40u:
				IsOneClickPreset = input.ReadBool();
				break;
			case 48u:
				ActivityId = input.ReadInt32();
				break;
			case 90u:
				furnitureDiySlotInfos_.AddEntriesFrom(ref input, _repeated_furnitureDiySlotInfos_codec);
				break;
			case 96u:
				AreaId = input.ReadInt32();
				break;
			}
		}
	}
}
