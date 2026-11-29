using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingEntrustUpdateNotify)]
public sealed class FishingEntrustUpdateNotify : IMessage<FishingEntrustUpdateNotify>, IMessage, IEquatable<FishingEntrustUpdateNotify>, IDeepCloneable<FishingEntrustUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntrustsFieldNumber = 9;

	private static readonly Codec<int, FishingEntrustStatus> _map_entrusts_codec = new Codec<int, FishingEntrustStatus>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForEnum<FishingEntrustStatus>(16u, (Func<FishingEntrustStatus, int>)((FishingEntrustStatus x) => (int)x), (Func<int, FishingEntrustStatus>)((int x) => (FishingEntrustStatus)x), FishingEntrustStatus.Created), 74u);

	private readonly MapField<int, FishingEntrustStatus> entrusts_ = new MapField<int, FishingEntrustStatus>();

	public const int TraceEntrustsFieldNumber = 12;

	private int traceEntrusts_;

	public const int EntrustRefreshRatioFieldNumber = 2;

	private int entrustRefreshRatio_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, FishingEntrustStatus> Entrusts => entrusts_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TraceEntrusts
	{
		get
		{
			return traceEntrusts_;
		}
		set
		{
			traceEntrusts_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntrustRefreshRatio
	{
		get
		{
			return entrustRefreshRatio_;
		}
		set
		{
			entrustRefreshRatio_ = value;
		}
	}

	public static FishingEntrustUpdateNotify Create()
	{
		return new FishingEntrustUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingEntrustUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingEntrustUpdateNotify(FishingEntrustUpdateNotify other)
		: this()
	{
		entrusts_ = other.entrusts_.Clone();
		traceEntrusts_ = other.traceEntrusts_;
		entrustRefreshRatio_ = other.entrustRefreshRatio_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingEntrustUpdateNotify Clone()
	{
		return new FishingEntrustUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingEntrustUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingEntrustUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!Entrusts.Equals(other.Entrusts))
		{
			return false;
		}
		if (TraceEntrusts != other.TraceEntrusts)
		{
			return false;
		}
		if (EntrustRefreshRatio != other.EntrustRefreshRatio)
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
		num ^= ((object)Entrusts).GetHashCode();
		if (TraceEntrusts != 0)
		{
			num ^= TraceEntrusts.GetHashCode();
		}
		if (EntrustRefreshRatio != 0)
		{
			num ^= EntrustRefreshRatio.GetHashCode();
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
		if (EntrustRefreshRatio != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(EntrustRefreshRatio);
		}
		entrusts_.WriteTo(ref output, _map_entrusts_codec);
		if (TraceEntrusts != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(TraceEntrusts);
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
		num += entrusts_.CalculateSize(_map_entrusts_codec);
		if (TraceEntrusts != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TraceEntrusts);
		}
		if (EntrustRefreshRatio != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntrustRefreshRatio);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingEntrustUpdateNotify other)
	{
		if (other != null)
		{
			entrusts_.MergeFrom((IDictionary<int, FishingEntrustStatus>)other.entrusts_);
			if (other.TraceEntrusts != 0)
			{
				TraceEntrusts = other.TraceEntrusts;
			}
			if (other.EntrustRefreshRatio != 0)
			{
				EntrustRefreshRatio = other.EntrustRefreshRatio;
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
				EntrustRefreshRatio = input.ReadInt32();
				break;
			case 74u:
				entrusts_.AddEntriesFrom(ref input, _map_entrusts_codec);
				break;
			case 96u:
				TraceEntrusts = input.ReadInt32();
				break;
			}
		}
	}
}
