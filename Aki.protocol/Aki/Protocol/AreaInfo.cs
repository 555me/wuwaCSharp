using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AreaInfo : IMessage<AreaInfo>, IMessage, IEquatable<AreaInfo>, IDeepCloneable<AreaInfo>, IBufferMessage
{
	private static readonly MessageParser<AreaInfo> _parser = new MessageParser<AreaInfo>((Func<AreaInfo>)(() => new AreaInfo()));

	private UnknownFieldSet _unknownFields;

	public const int AreaIdFieldNumber = 1;

	private int areaId_;

	public const int AtmosphereFieldNumber = 2;

	private int atmosphere_;

	public const int FurnitureDiySlotInfosFieldNumber = 3;

	private static readonly FieldCodec<FurnitureDiySlotInfo> _repeated_furnitureDiySlotInfos_codec = FieldCodec.ForMessage<FurnitureDiySlotInfo>(26u, FurnitureDiySlotInfo.Parser);

	private readonly RepeatedField<FurnitureDiySlotInfo> furnitureDiySlotInfos_ = new RepeatedField<FurnitureDiySlotInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AreaInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int Atmosphere
	{
		get
		{
			return atmosphere_;
		}
		set
		{
			atmosphere_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FurnitureDiySlotInfo> FurnitureDiySlotInfos => furnitureDiySlotInfos_;

	public static AreaInfo Create()
	{
		return new AreaInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaInfo(AreaInfo other)
		: this()
	{
		areaId_ = other.areaId_;
		atmosphere_ = other.atmosphere_;
		furnitureDiySlotInfos_ = other.furnitureDiySlotInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AreaInfo Clone()
	{
		return new AreaInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AreaInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AreaInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (AreaId != other.AreaId)
		{
			return false;
		}
		if (Atmosphere != other.Atmosphere)
		{
			return false;
		}
		if (!furnitureDiySlotInfos_.Equals(other.furnitureDiySlotInfos_))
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
		if (AreaId != 0)
		{
			num ^= AreaId.GetHashCode();
		}
		if (Atmosphere != 0)
		{
			num ^= Atmosphere.GetHashCode();
		}
		num ^= ((object)furnitureDiySlotInfos_).GetHashCode();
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
		if (AreaId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(AreaId);
		}
		if (Atmosphere != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Atmosphere);
		}
		furnitureDiySlotInfos_.WriteTo(ref output, _repeated_furnitureDiySlotInfos_codec);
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
		if (AreaId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AreaId);
		}
		if (Atmosphere != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Atmosphere);
		}
		num += furnitureDiySlotInfos_.CalculateSize(_repeated_furnitureDiySlotInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AreaInfo other)
	{
		if (other != null)
		{
			if (other.AreaId != 0)
			{
				AreaId = other.AreaId;
			}
			if (other.Atmosphere != 0)
			{
				Atmosphere = other.Atmosphere;
			}
			furnitureDiySlotInfos_.Add((IEnumerable<FurnitureDiySlotInfo>)other.furnitureDiySlotInfos_);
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
				AreaId = input.ReadInt32();
				break;
			case 16u:
				Atmosphere = input.ReadInt32();
				break;
			case 26u:
				furnitureDiySlotInfos_.AddEntriesFrom(ref input, _repeated_furnitureDiySlotInfos_codec);
				break;
			}
		}
	}
}
