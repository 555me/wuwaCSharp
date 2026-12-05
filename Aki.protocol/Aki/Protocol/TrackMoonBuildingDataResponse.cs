using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TrackMoonBuildingDataResponse)]
public sealed class TrackMoonBuildingDataResponse : IMessage<TrackMoonBuildingDataResponse>, IMessage, IEquatable<TrackMoonBuildingDataResponse>, IDeepCloneable<TrackMoonBuildingDataResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BuildingInfosFieldNumber = 14;

	private static readonly FieldCodec<BuildingInfo> _repeated_buildingInfos_codec = FieldCodec.ForMessage<BuildingInfo>(114u, BuildingInfo.Parser);

	private readonly RepeatedField<BuildingInfo> buildingInfos_ = new RepeatedField<BuildingInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BuildingInfo> BuildingInfos => buildingInfos_;

	public static TrackMoonBuildingDataResponse Create()
	{
		return new TrackMoonBuildingDataResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonBuildingDataResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonBuildingDataResponse(TrackMoonBuildingDataResponse other)
		: this()
	{
		buildingInfos_ = other.buildingInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrackMoonBuildingDataResponse Clone()
	{
		return new TrackMoonBuildingDataResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrackMoonBuildingDataResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrackMoonBuildingDataResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!buildingInfos_.Equals(other.buildingInfos_))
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
		num ^= ((object)buildingInfos_).GetHashCode();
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
		buildingInfos_.WriteTo(ref output, _repeated_buildingInfos_codec);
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
		num += buildingInfos_.CalculateSize(_repeated_buildingInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrackMoonBuildingDataResponse other)
	{
		if (other != null)
		{
			buildingInfos_.Add((IEnumerable<BuildingInfo>)other.buildingInfos_);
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
			if (num != 114)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				buildingInfos_.AddEntriesFrom(ref input, _repeated_buildingInfos_codec);
			}
		}
	}
}
