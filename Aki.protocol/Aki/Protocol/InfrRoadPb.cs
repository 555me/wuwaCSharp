using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class InfrRoadPb : IMessage<InfrRoadPb>, IMessage, IEquatable<InfrRoadPb>, IDeepCloneable<InfrRoadPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoadsFieldNumber = 1;

	private static readonly FieldCodec<InfrOneRoad> _repeated_roads_codec = FieldCodec.ForMessage<InfrOneRoad>(10u, InfrOneRoad.Parser);

	private readonly RepeatedField<InfrOneRoad> roads_ = new RepeatedField<InfrOneRoad>();

	public const int NoticesFieldNumber = 2;

	private static readonly FieldCodec<InfrNotice> _repeated_notices_codec = FieldCodec.ForMessage<InfrNotice>(18u, InfrNotice.Parser);

	private readonly RepeatedField<InfrNotice> notices_ = new RepeatedField<InfrNotice>();

	public const int ManualTraceRoadFieldNumber = 3;

	private int manualTraceRoad_;

	public const int RecommendRoadFieldNumber = 4;

	private int recommendRoad_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<InfrOneRoad> Roads => roads_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<InfrNotice> Notices => notices_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ManualTraceRoad
	{
		get
		{
			return manualTraceRoad_;
		}
		set
		{
			manualTraceRoad_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecommendRoad
	{
		get
		{
			return recommendRoad_;
		}
		set
		{
			recommendRoad_ = value;
		}
	}

	public static InfrRoadPb Create()
	{
		return new InfrRoadPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrRoadPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrRoadPb(InfrRoadPb other)
		: this()
	{
		roads_ = other.roads_.Clone();
		notices_ = other.notices_.Clone();
		manualTraceRoad_ = other.manualTraceRoad_;
		recommendRoad_ = other.recommendRoad_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InfrRoadPb Clone()
	{
		return new InfrRoadPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as InfrRoadPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(InfrRoadPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roads_.Equals(other.roads_))
		{
			return false;
		}
		if (!notices_.Equals(other.notices_))
		{
			return false;
		}
		if (ManualTraceRoad != other.ManualTraceRoad)
		{
			return false;
		}
		if (RecommendRoad != other.RecommendRoad)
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
		num ^= ((object)roads_).GetHashCode();
		num ^= ((object)notices_).GetHashCode();
		if (ManualTraceRoad != 0)
		{
			num ^= ManualTraceRoad.GetHashCode();
		}
		if (RecommendRoad != 0)
		{
			num ^= RecommendRoad.GetHashCode();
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
		roads_.WriteTo(ref output, _repeated_roads_codec);
		notices_.WriteTo(ref output, _repeated_notices_codec);
		if (ManualTraceRoad != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ManualTraceRoad);
		}
		if (RecommendRoad != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RecommendRoad);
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
		num += roads_.CalculateSize(_repeated_roads_codec);
		num += notices_.CalculateSize(_repeated_notices_codec);
		if (ManualTraceRoad != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ManualTraceRoad);
		}
		if (RecommendRoad != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecommendRoad);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(InfrRoadPb other)
	{
		if (other != null)
		{
			roads_.Add((IEnumerable<InfrOneRoad>)other.roads_);
			notices_.Add((IEnumerable<InfrNotice>)other.notices_);
			if (other.ManualTraceRoad != 0)
			{
				ManualTraceRoad = other.ManualTraceRoad;
			}
			if (other.RecommendRoad != 0)
			{
				RecommendRoad = other.RecommendRoad;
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
			case 10u:
				roads_.AddEntriesFrom(ref input, _repeated_roads_codec);
				break;
			case 18u:
				notices_.AddEntriesFrom(ref input, _repeated_notices_codec);
				break;
			case 24u:
				ManualTraceRoad = input.ReadInt32();
				break;
			case 32u:
				RecommendRoad = input.ReadInt32();
				break;
			}
		}
	}
}
